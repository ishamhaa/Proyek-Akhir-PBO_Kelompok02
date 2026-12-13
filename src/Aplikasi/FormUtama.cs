using Logika;

namespace Aplikasi;

public class FormUtama : Form
{
    private readonly Panel _wadah;
    private readonly BankKartu _bank;
    private readonly PengelolaPengulangan _pengulangan;
    private readonly ProgresPemain _progres;
    private readonly PapanPeringkat _papan;
    private readonly TantanganHarian _tantangan;
    private RekorBaruEventArgs? _rekorBaru;

    public FormUtama(BankKartu bank, PengelolaPengulangan pengulangan, ProgresPemain progres, PapanPeringkat papan, TantanganHarian tantangan)
    {
        _bank = bank;
        _pengulangan = pengulangan;
        _progres = progres;

        _papan = papan;
        _tantangan = tantangan;

        // K6: berlangganan RekorBaru. Dilempar saat sesi apa pun selesai dan hari beruntun melampaui rekor.
        _papan.RekorBaru += (_, e) => _rekorBaru = e;

        Text = "Mathflash";
        ClientSize = new Size(1100, 640);
        MinimumSize = new Size(1024, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = Tema.FontIsi;
        BackColor = Tema.Latar;
        ForeColor = Tema.Teks;

        _wadah = new Panel { Dock = DockStyle.Fill };
        Controls.Add(_wadah);

        TampilkanBeranda(_bank.DaftarDek[0]);
    }

    private void Tampilkan(UserControl layar)
    {
        var lama = _wadah.Controls.Count > 0 ? _wadah.Controls[0] : null;

        layar.Dock = DockStyle.Fill;
        _wadah.Controls.Add(layar);

        if (lama != null)
        {
            _wadah.Controls.Remove(lama);
            lama.Dispose();
        }
    }

    private void TampilkanBeranda(Dek dek)
    {
        var dekAktif = dek;
        var beranda = new BerandaView(
        _bank.DaftarDek, dek.Kelas, _pengulangan.JumlahJatuhTempo(),
        _progres.HariBeruntun, _papan.PeringkatPemain());

        void IsiTopik()
        {
            beranda.KosongkanTopik();
            foreach (var topik in dekAktif.DaftarTopik)
            {
                var kartuPertama = topik.DaftarLevel.SelectMany(level => level.DaftarButir).FirstOrDefault();
                if (kartuPertama is null)
                {
                    continue;
                }

                int bintang = topik.DaftarLevel.Sum(level => BintangLevel(topik, level));
                string rumusUtama = kartuPertama.Rumus.Split(" atau ", 2, StringSplitOptions.TrimEntries)[0];
                beranda.TambahKartuTopik(
                    topik.Kode, topik.Nama, rumusUtama, bintang, topik.DaftarLevel.Count * 3);
            }
        }

        beranda.KelasDipilih += (_, pilihan) =>
        {
            dekAktif = pilihan;
            IsiTopik();
        };
        beranda.TopikDipilih += (_, kodeTopik) =>
        {
            var topik = dekAktif.DaftarTopik.First(t => t.Kode == kodeTopik);
            TampilkanLevel(dekAktif, topik);
        };
        beranda.CaraPakaiDiminta += (_, _) => TampilkanBantuan();
        beranda.UlangSekarangDiminta += (_, _) => UlangSekarang(dekAktif);
        beranda.LihatPapanDiminta += (_, _) => TampilkanPeringkat(dekAktif);

        IsiTopik();
        Tampilkan(beranda);
    }

    private void TampilkanLevel(Dek dek, Topik topik, string? hasilTerakhir = null)
    {
        var layar = new LevelView(topik, level => BintangLevel(topik, level), hasilTerakhir);
        layar.BerandaDiminta += (_, _) => TampilkanBeranda(dek);
        layar.CaraPakaiDiminta += (_, _) => TampilkanBantuan();
        layar.LevelDipilih += (_, level) => MulaiLevel(dek, topik, level);
        Tampilkan(layar);
    }

    private void MulaiLevel(Dek dek, Topik topik, Level level)
    {
        string kunci = KunciLevel(topik, level);
        // Dibaca sebelum sesi dimulai: ProgresPemain.Pantau menimpa persen terbaik saat sesi selesai.
        int persenSebelumnya = _progres.PersenTerbaik(kunci);

        var sesi = new SesiKartu(kunci, level.DaftarButir);
        TampilkanSesi(sesi, topik.Nama, level.Nomor,
            () => TampilkanLevel(dek, topik),
            hasil => TampilkanHasil(dek, topik, level, hasil, persenSebelumnya));
    }

    private void TampilkanHasil(Dek dek, Topik topik, Level level, SesiSelesaiEventArgs hasil, int persenSebelumnya)
    {
        var kartuLupa = level.DaftarButir.Where(k => k.PenilaianTerakhir == TingkatIngat.Lupa).ToList();
        bool adaBerikutnya = topik.DaftarLevel.Any(l => l.Nomor == level.Nomor + 1);
        bool terbuka = adaBerikutnya && BintangLevel(topik, level) >= 2;

        var layar = new HasilView(
            topik.Nama, level.Nomor, hasil, level.Bintang(hasil.PersenIngat),
            persenSebelumnya, adaBerikutnya, terbuka, kartuLupa);
        layar.BerandaDiminta += (_, _) => TampilkanBeranda(dek);
        layar.CaraPakaiDiminta += (_, _) => TampilkanBantuan();
        layar.UlangiLupaDiminta += (_, _) => UlangiKartuLupa(dek, topik, level, kartuLupa);
        layar.LanjutDiminta += (_, _) => TampilkanLevel(dek, topik);
        Tampilkan(layar);
    }

    private void UlangiKartuLupa(Dek dek, Topik topik, Level level, IReadOnlyList<Butir> kartuLupa)
    {
        var sesi = new SesiKartu($"{KunciLevel(topik, level)}.ulang-lupa", kartuLupa);
        TampilkanSesi(sesi, topik.Nama, level.Nomor,
            () => TampilkanLevel(dek, topik),
            hasil => TampilkanLevel(dek, topik, $"Ulang kartu yang lupa selesai. {RingkasHasil(hasil)}"));
    }

    private void UlangSekarang(Dek dek)
    {
        var kartu = _pengulangan.KartuHariIni();
        if (kartu.Count == 0)
        {
            return;
        }

        var sesi = new SesiKartu("ulang-hari-ini", kartu);
        TampilkanSesi(sesi, "Ulang kartu", nomorLevel: null,
            () => TampilkanBeranda(dek),
            hasil =>
            {
                MessageBox.Show(RingkasHasil(hasil), "Hasil pengulangan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TampilkanBeranda(dek);
            });
    }

        private void TampilkanPeringkat(Dek dek)
    {
        var layar = new PeringkatView(
            _papan.HariIni, _progres.NamaSamaran, _progres.HariBeruntun, _tantangan.BisaDimulai,
            _papan.Susun(), PapanPeringkat.DaftarNamaSamaran);
        layar.BerandaDiminta += (_, _) => TampilkanBeranda(dek);
        layar.CaraPakaiDiminta += (_, _) => TampilkanBantuan();
        layar.MulaiTantanganDiminta += (_, _) => MulaiTantangan(dek);
        // Ditunda sampai daftar nama menutup, karena layar ini diganti baru setelah nama berubah.
        layar.NamaSamaranDipilih += (_, nama) => BeginInvoke(() => GantiNamaSamaran(dek, nama));
        Tampilkan(layar);
    }

    private void MulaiTantangan(Dek dek)
    {
        SesiKartu sesi;
        try
        {
            sesi = _tantangan.BuatSesi();
        }
        catch (InvalidOperationException e)
        {
            MessageBox.Show(e.Message, "Mathflash", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        TampilkanSesi(sesi, "Tantangan harian", nomorLevel: null,
            () => TampilkanPeringkat(dek),
            hasil =>
            {
                string pesan = RingkasHasil(hasil);
                if (_rekorBaru is not null)
                {
                    pesan += $" Rekor baru: {_rekorBaru.HariBeruntun} hari beruntun!";
                }

                MessageBox.Show(pesan, "Hasil tantangan harian", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TampilkanPeringkat(dek);
            });
    }

    private void GantiNamaSamaran(Dek dek, string nama)
    {
        try
        {
            _papan.UbahNamaSamaran(nama);
        }
        catch (ArgumentException)
        {
            MessageBox.Show("Nama samaran harus dipilih dari daftar.", "Mathflash", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            TampilkanPeringkat(dek);
        }
    }

    private void TampilkanSesi(
        SesiKartu sesi, string nama, int? nomorLevel, Action kembali, Action<SesiSelesaiEventArgs> selesai)
    {
        _rekorBaru = null;
        _progres.Pantau(sesi);
        // Urutan wajib: PapanPeringkat memeriksa rekor dari hari beruntun yang baru diperbarui ProgresPemain.
        _papan.Pantau(sesi);
        var layar = new KartuView(sesi, nama, nomorLevel);
        layar.KeluarDiminta += (_, _) => kembali();
        layar.CaraPakaiDiminta += (_, _) => TampilkanBantuan();
        layar.SesiSelesai += (_, hasil) => selesai(hasil);
        Tampilkan(layar);
    }

    private int BintangLevel(Topik topik, Level level) =>
        level.Bintang(_progres.PersenTerbaik(KunciLevel(topik, level)));

    private static string KunciLevel(Topik topik, Level level) => $"{topik.Kode}.level{level.Nomor}";

    private static string RingkasHasil(SesiSelesaiEventArgs hasil) =>
        $"{hasil.JumlahIngat} dari {hasil.JumlahKartu} kartu diingat ({hasil.PersenIngat}%).";

        private void TampilkanBantuan()
    {
        using var bantuan = new BantuanView();
        bantuan.ShowDialog(this);
    }
}

using Logika;

namespace Aplikasi;

public class FormUtama : Form
{
    private readonly Panel _wadah;
    private readonly BankKartu _bank;
    private readonly PengelolaPengulangan _pengulangan;
    private readonly ProgresPemain _progres;

    public FormUtama(BankKartu bank, PengelolaPengulangan pengulangan, ProgresPemain progres)
    {
        _bank = bank;
        _pengulangan = pengulangan;
        _progres = progres;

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
        var beranda = new BerandaView(_bank.DaftarDek, dek.Kelas, _pengulangan.JumlahJatuhTempo());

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

        IsiTopik();
        Tampilkan(beranda);
    }

    private void TampilkanLevel(Dek dek, Topik topik, string? hasilTerakhir = null)
    {
        var layar = new LevelView(topik, level => BintangLevel(topik, level), hasilTerakhir);
        layar.BerandaDiminta += (_, _) => TampilkanBeranda(dek);
        layar.LevelDipilih += (_, level) => MulaiLevel(dek, topik, level);
        Tampilkan(layar);
    }

    private void MulaiLevel(Dek dek, Topik topik, Level level)
    {
        var sesi = new SesiKartu(KunciLevel(topik, level), level.DaftarButir);
        TampilkanSesi(sesi, topik.Nama, level.Nomor,
            () => TampilkanLevel(dek, topik),
            hasil => TampilkanLevel(dek, topik,
                $"Level {level.Nomor} selesai. {RingkasHasil(hasil)}  ·  {level.Bintang(hasil.PersenIngat)} dari 3 bintang"));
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

    private void TampilkanSesi(
        SesiKartu sesi, string nama, int? nomorLevel, Action kembali, Action<SesiSelesaiEventArgs> selesai)
    {
        _progres.Pantau(sesi);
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

    private void TampilkanBantuan() =>
        MessageBox.Show(this,
            "Pilih kelas, topik, dan level. Coba jawab dari ingatan, lalu balik kartu dan pilih Lupa, Ragu, atau Ingat."
            + Environment.NewLine + Environment.NewLine
            + "Dapatkan minimal 2 bintang untuk membuka level berikutnya.",
            "Cara pakai", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

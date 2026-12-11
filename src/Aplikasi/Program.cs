using Aplikasi.Services;
using Logika;

namespace Aplikasi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Perakitan dependensi (DI): Logika hanya mengenal interface; implementasinya dipilih di sini.
        var penyimpanan = new PenyimpananBerkas("Mathflash");
        var bank = BuatBankKartu();
        var semuaKartu = bank.DaftarDek.SelectMany(dek => dek.DaftarTopik)
            .SelectMany(topik => topik.DaftarLevel)
            .SelectMany(level => level.DaftarButir);
        var jam = new JamSistem();
        var pengelola = new PengelolaPengulangan(jam, semuaKartu);
        var progres = new ProgresPemain(penyimpanan, pengelola);
        var papan = new PapanPeringkat(jam, penyimpanan, progres);
        var tantangan = new TantanganHarian(bank, pengelola, jam);

        try
        {
            progres.Muat();
        }
        catch (DataProgresRusakException)
        {
            BeriTahu("Data progres rusak. Belajar dimulai dari awal.");
        }

        var pesan = new List<string>();
        if (penyimpanan.BerkasRusak)
        {
            pesan.Add("Berkas progres rusak. Belajar dimulai dari awal.");
        }

        if (penyimpanan.GagalMenyimpan)
        {
            pesan.Add("Progres tidak bisa dibaca atau disimpan ke disk. Belajar tetap bisa, tetapi progres hilang saat aplikasi ditutup.");
        }

        if (pesan.Count > 0)
        {
            BeriTahu(string.Join(Environment.NewLine + Environment.NewLine, pesan));
        }

        Application.Run(new FormUtama(bank, pengelola, progres, papan, tantangan));
    }

    internal static BankKartu BuatBankKartu()
    {
        var bank = IsiBankKartu.Buat();
        var kelas9 = bank.CariDek(9) ?? throw new InvalidOperationException("Dek Kelas 9 tidak tersedia.");
        kelas9.TambahTopik(IsiBankKartu.BuatTopik("lingkaran", "Lingkaran", IsiKartu.Topik("lingkaran")));
        return bank;
    }

    private static void BeriTahu(string pesan) =>
        MessageBox.Show(pesan, "Mathflash", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

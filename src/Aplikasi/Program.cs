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
        // xeeftail: daftar kartu masih kosong sampai BankKartu ada; ganti dengan kartu dari BankKartu,
        // lalu berikan pengelola dan progres ke FormUtama.
        var pengelola = new PengelolaPengulangan(new JamSistem(), Array.Empty<Butir>());
        var progres = new ProgresPemain(penyimpanan, pengelola);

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

        Application.Run(new FormUtama());
    }

    private static void BeriTahu(string pesan) =>
        MessageBox.Show(pesan, "Mathflash", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

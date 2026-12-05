namespace Aplikasi;

public class FormUtama : Form
{
    private readonly Panel _wadah;

    public FormUtama()
    {
        Text = "Mathflash";
        ClientSize = new Size(1100, 640);
        MinimumSize = new Size(1024, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = Tema.FontIsi;
        BackColor = Tema.Latar;
        ForeColor = Tema.Teks;

        _wadah = new Panel { Dock = DockStyle.Fill };
        Controls.Add(_wadah);

        TampilkanBeranda();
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

    private void TampilkanBeranda()
    {
        var beranda = new BerandaView();

        beranda.TopikDipilih += (_, kodeTopik) => TampilkanLevel(kodeTopik);
        beranda.CaraPakaiDiminta += (_, _) => TampilkanBantuan();

        // Data sementara. Nanti diganti isi dari BankKartu milik Rizqi.
        beranda.TambahKartuTopik("lingkaran", "Lingkaran", "K = 2 × π × r", 0);
        beranda.TambahKartuTopik("brsl", "Bangun Ruang Sisi Lengkung", "V = π × r² × t", 0);
        beranda.TambahKartuTopik("brsd", "Bangun Ruang Sisi Datar", "V = p × l × t", 0);

        Tampilkan(beranda);
    }

    private void TampilkanLevel(string kodeTopik)
        => MessageBox.Show($"LevelView belum dibuat. Topik: {kodeTopik}");

    private void TampilkanBantuan()
        => MessageBox.Show("BantuanView belum dibuat.");
}
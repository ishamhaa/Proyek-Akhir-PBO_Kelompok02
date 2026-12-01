namespace Aplikasi;

public class BerandaView : UserControl
{
    private readonly FlowLayoutPanel _daftarTopik;

    public event EventHandler<string>? TopikDipilih;
    public event EventHandler? CaraPakaiDiminta;
    public event EventHandler? UlangSekarangDiminta;

    public BerandaView()
    {
        var judul = new Label
        {
            Text = "Mathflash",
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 20),
        };

        var ringkasan = new Label
        {
            Text = "0 kartu siap diulang  ·  0 hari beruntun",
            AutoSize = true,
            Location = new Point(24, 68),
        };

        var tombolUlang = new Button
        {
            Text = "Ulang sekarang",
            Size = new Size(220, 52),
            Location = new Point(24, 104),
        };
        tombolUlang.Click += (_, _) => UlangSekarangDiminta?.Invoke(this, EventArgs.Empty);

        var tombolBantuan = new Button
        {
            Text = "?  Cara Pakai",
            Size = new Size(180, 52),
            Location = new Point(260, 104),
        };
        tombolBantuan.Click += (_, _) => CaraPakaiDiminta?.Invoke(this, EventArgs.Empty);

        _daftarTopik = new FlowLayoutPanel
        {
            Location = new Point(24, 180),
            Size = new Size(1040, 420),
            AutoScroll = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Left
                   | AnchorStyles.Right | AnchorStyles.Bottom,
        };

        Controls.Add(judul);
        Controls.Add(ringkasan);
        Controls.Add(tombolUlang);
        Controls.Add(tombolBantuan);
        Controls.Add(_daftarTopik);
    }

    public void TambahKartuTopik(string kode, string nama, string rumusUtama, int bintang)
    {
        var kartu = new Panel
        {
            Size = new Size(320, 170),
            Margin = new Padding(0, 0, 16, 16),
            BorderStyle = BorderStyle.FixedSingle,
            Cursor = Cursors.Hand,
        };

        var namaTopik = new Label
        {
            Text = nama,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true,
            MaximumSize = new Size(288, 0),
            Location = new Point(16, 16),
        };

        var rumus = new Label
        {
            Text = rumusUtama,
            AutoSize = true,
            Location = new Point(16, 76),
        };

        var skor = new Label
        {
            Text = $"{bintang}/9 bintang",
            AutoSize = true,
            Location = new Point(16, 118),
        };

        kartu.Controls.Add(namaTopik);
        kartu.Controls.Add(rumus);
        kartu.Controls.Add(skor);

        void Pilih(object? pengirim, EventArgs e)
            => TopikDipilih?.Invoke(this, kode);

        kartu.Click += Pilih;
        namaTopik.Click += Pilih;
        rumus.Click += Pilih;
        skor.Click += Pilih;

        _daftarTopik.Controls.Add(kartu);
    }
}
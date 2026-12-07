namespace Aplikasi;

/// <summary>
/// Layar Cara Pakai. Dibuat sebagai Form modal, bukan UserControl, supaya bisa dibuka dari tengah
/// sesi tanpa membuang KartuView dan SesiKartu yang sedang berjalan.
/// </summary>
public sealed class BantuanView : Form
{
    private readonly List<Label> _teks = new();

    public BantuanView()
    {
        Text = "Cara pakai Mathflash";
        ClientSize = new Size(760, 560);
        MinimumSize = new Size(560, 420);
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = Tema.FontIsi;
        BackColor = Tema.Latar;
        ForeColor = Tema.Teks;

        var isi = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Padding = new Padding(32, 24, 32, 24),
        };
        isi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        isi.Controls.Add(Judul("Cara pakai Mathflash"));

        isi.Controls.Add(Bagian("1. Pilih yang mau dipelajari",
            "Di Beranda, pilih tab Kelas 5 atau Kelas 9, lalu klik satu topik. Setelah itu pilih levelnya."));

        isi.Controls.Add(Bagian("2. Tiga level tiap topik",
            "Level 1 Kenali Rumus, Level 2 Arti dan Alasan, Level 3 Contoh Pakai. "
            + "Level berikutnya terbuka kalau kamu dapat minimal 2 bintang di level sebelumnya."));

        isi.Controls.Add(Bagian("3. Belajar dengan kartu",
            "Baca sisi depan kartu dan coba jawab dari ingatan dulu. Tekan Balik kartu untuk melihat "
            + "jawabannya, lalu nilai ingatanmu sendiri."));

        isi.Controls.Add(Bagian("4. Arti Lupa, Ragu, dan Ingat",
            "Lupa: kartu muncul lagi hari ini." + Environment.NewLine
            + "Ragu: kartu muncul lagi besok." + Environment.NewLine
            + "Ingat: kartu muncul lagi 3 hari lagi." + Environment.NewLine + Environment.NewLine
            + "Menilai dengan jujur membuat rumus yang belum kamu kuasai lebih sering muncul."));

        isi.Controls.Add(Bagian("5. Bintang",
            "Tiap level memberi 0 sampai 3 bintang, dihitung dari berapa persen kartu yang kamu tandai Ingat."
            + Environment.NewLine
            + "60% ke atas: 1 bintang.   80% ke atas: 2 bintang.   100%: 3 bintang."));

        isi.Controls.Add(Bagian("6. Ulang sekarang",
            "Tombol Ulang sekarang di Beranda mengumpulkan kartu dari semua topik yang waktunya diulang "
            + "hari ini. Tombolnya mati kalau belum ada kartu yang jatuh tempo."));

        isi.Controls.Add(Bagian("7. Progresmu aman",
            "Bintang, rekor, dan jadwal kartu tersimpan otomatis di komputer ini. Mathflash tidak memakai "
            + "internet, tidak meminta akun, dan tidak menyimpan nama aslimu."));

        var tutup = new Button
        {
            Text = "Tutup",
            AutoSize = true,
            MinimumSize = new Size(160, 44),
            Margin = new Padding(0, 8, 0, 0),
            BackColor = Tema.Aksen,
            ForeColor = Tema.TeksAksen,
            FlatStyle = FlatStyle.Flat,
        };
        tutup.FlatAppearance.BorderSize = 0;
        tutup.Click += (_, _) => Close();
        isi.Controls.Add(tutup);

        var wadah = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        wadah.Controls.Add(isi);
        Controls.Add(wadah);

        CancelButton = tutup; // tombol Esc ikut menutup layar
        wadah.SizeChanged += (_, _) => AturLebarTeks(wadah.ClientSize.Width);
        AturLebarTeks(ClientSize.Width);
    }

    private Label Judul(string teks)
    {
        var label = new Label
        {
            Text = teks,
            Font = Tema.FontJudul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 16),
        };
        _teks.Add(label);
        return label;
    }

    private Control Bagian(string judul, string isi)
    {
        var kotak = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            BackColor = Tema.PermukaanKartu,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 0, 12),
        };
        kotak.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var labelJudul = new Label
        {
            Text = judul,
            Font = Tema.FontSubjudul,
            ForeColor = Tema.Aksen,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        var labelIsi = new Label
        {
            Text = isi,
            AutoSize = true,
            Margin = Padding.Empty,
        };

        _teks.Add(labelJudul);
        _teks.Add(labelIsi);
        kotak.Controls.Add(labelJudul);
        kotak.Controls.Add(labelIsi);
        return kotak;
    }

    // Label WinForms tidak melipat teks sendiri; lebar maksimumnya diatur mengikuti lebar jendela.
    private void AturLebarTeks(int lebarWadah)
    {
        int lebar = Math.Max(1, lebarWadah - 64 - 32 - SystemInformation.VerticalScrollBarWidth);
        foreach (var label in _teks)
        {
            label.MaximumSize = new Size(lebar, 0);
        }
    }
}
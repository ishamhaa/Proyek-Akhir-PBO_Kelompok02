using Logika;

namespace Aplikasi;

public sealed class LevelView : UserControl
{
    private const int LebarMinimumKartu = 280;

    public event EventHandler? BerandaDiminta;
    public event EventHandler<Level>? LevelDipilih;

    public LevelView(Topik topik, Func<Level, int> bintangLevel, string? hasilTerakhir)
    {
        AutoScroll = true;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Padding = new Padding(32, 24, 32, 24),
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        panel.Controls.Add(BuatKepala(topik.Nama));

        var judul = BuatRincian("Pilih level", Tema.Teks);
        judul.Font = Tema.FontJudul;
        judul.Margin = new Padding(0, 0, 0, 16);
        panel.Controls.Add(judul);

        var panduan = BuatRincian(
            "Cara dapat bintang · 60% kartu Ingat = 1 bintang · 80% = 2 · 100% = 3",
            Tema.TeksSekunder);
        if (!string.IsNullOrWhiteSpace(hasilTerakhir))
        {
            var ringkasan = BuatRincian(hasilTerakhir, Tema.Aksen);
            ringkasan.Margin = new Padding(0, 0, 0, 16);
            panel.Controls.Add(ringkasan);
            AturLebarTeks(panel, ringkasan);
        }

        var daftar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Margin = Padding.Empty,
        };
        daftar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var kartuLevel = new List<TableLayoutPanel>();
        bool terbuka = true;
        foreach (var level in topik.DaftarLevel.OrderBy(level => level.Nomor))
        {
            int bintang = bintangLevel(level);
            bool lulus = bintang >= 2;
            var kartu = BuatKartu(level, bintang, terbuka, lulus);
            daftar.Controls.Add(kartu, 0, kartuLevel.Count);
            kartuLevel.Add(kartu);
            terbuka = terbuka && lulus;
        }

        daftar.SizeChanged += (_, _) => SusunKartu(daftar, kartuLevel);
        panel.Controls.Add(daftar);
        panel.Controls.Add(panduan);
        panel.RowCount = panel.Controls.Count;
        for (int i = 0; i < panel.RowCount; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        AturLebarTeks(panel, panduan);
        Controls.Add(panel);
        SusunKartu(daftar, kartuLevel);
    }

    private TableLayoutPanel BuatKepala(string namaTopik)
    {
        var kepala = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 20),
        };
        kepala.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kepala.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var kembali = new Button
        {
            Text = "← Beranda",
            AutoSize = true,
            MinimumSize = new Size(0, 44),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            BackColor = Tema.PermukaanKartu,
            ForeColor = Tema.Teks,
            Padding = new Padding(10, 0, 10, 0),
            Margin = new Padding(0, 0, 12, 0),
        };
        kembali.FlatAppearance.BorderColor = Tema.Garis;
        kembali.Click += (_, _) => BerandaDiminta?.Invoke(this, EventArgs.Empty);

        var judulTopik = BuatRincian(namaTopik, Tema.Teks);
        judulTopik.Font = Tema.FontSubjudul;
        judulTopik.Margin = Padding.Empty;
        kepala.Controls.Add(kembali, 0, 0);
        kepala.Controls.Add(judulTopik, 1, 0);
        return kepala;
    }

    private TableLayoutPanel BuatKartu(Level level, int bintang, bool terbuka, bool lulus)
    {
        var (nama, deskripsi) = IsiLevel(level.Nomor);
        string judulLevel = $"Level {level.Nomor} · {nama}";
        string kemajuan = $"{level.DaftarButir.Count} kartu · {bintang} dari 3 bintang";
        string status = lulus ? "Selesai" : "Terbuka";
        string aksi = lulus ? "Ulangi kartu" : "Mulai";
        string syarat = string.Empty;
        if (!terbuka)
        {
            status = "Terkunci";
            syarat = $"Perlu 2 bintang di Level {level.Nomor - 1}.";
            aksi = "Belum terbuka";
        }

        var kartu = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Tema.PermukaanKartu,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 12, 12),
        };
        kartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 5; i++)
        {
            kartu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        kartu.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        kartu.Paint += (_, e) => ControlPaint.DrawBorder(
            e.Graphics, kartu.ClientRectangle, Tema.Garis, ButtonBorderStyle.Solid);

        var labelStatus = BuatRincian(status, Tema.TeksSekunder);
        var judul = BuatRincian(judulLevel, Tema.Teks);
        judul.Font = Tema.FontSubjudul;
        var isi = BuatRincian(deskripsi, Tema.Teks);
        var progres = BuatRincian(kemajuan, Tema.TeksSekunder);

        var pilih = new Button
        {
            Name = $"level{level.Nomor}",
            Text = aksi,
            AutoSize = true,
            MinimumSize = new Size(0, 44),
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            BackColor = Tema.Latar,
            ForeColor = Tema.TeksSekunder,
            Enabled = terbuka,
            AccessibleName = $"{aksi} · {judulLevel}",
            AccessibleDescription = $"{status}. {deskripsi} {kemajuan}. {syarat}".TrimEnd(),
            Margin = new Padding(0, 12, 0, 0),
        };
        pilih.FlatAppearance.BorderColor = Tema.Garis;

        if (terbuka)
        {
            pilih.BackColor = lulus ? Tema.PermukaanKartu : Tema.Aksen;
            pilih.ForeColor = lulus ? Tema.Aksen : Tema.TeksAksen;
            pilih.FlatAppearance.BorderColor = Tema.Aksen;
        }
        pilih.Click += (_, _) => LevelDipilih?.Invoke(this, level);

        kartu.Controls.Add(labelStatus, 0, 0);
        kartu.Controls.Add(judul, 0, 1);
        kartu.Controls.Add(isi, 0, 2);
        kartu.Controls.Add(progres, 0, 3);
        if (!terbuka)
        {
            kartu.Controls.Add(BuatRincian(syarat, Tema.TeksSekunder), 0, 4);
        }
        kartu.Controls.Add(pilih, 0, 5);
        AturLebarTeks(kartu, kartu.Controls.OfType<Label>().ToArray());
        return kartu;
    }

    private static void SusunKartu(TableLayoutPanel daftar, IReadOnlyList<TableLayoutPanel> kartu)
    {
        int lebarKartu = Math.Max(LebarMinimumKartu, Tema.FontSubjudul.Height * 10);
        int kolom = Math.Clamp(daftar.ClientSize.Width / lebarKartu, 1, 3);
        if (kolom == daftar.ColumnCount)
        {
            return;
        }

        daftar.SuspendLayout();
        daftar.ColumnCount = kolom;
        daftar.ColumnStyles.Clear();
        for (int i = 0; i < kolom; i++)
        {
            daftar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / kolom));
        }

        for (int i = 0; i < kartu.Count; i++)
        {
            daftar.SetCellPosition(kartu[i], new TableLayoutPanelCellPosition(i % kolom, i / kolom));
        }
        daftar.RowCount = (kartu.Count + kolom - 1) / kolom;
        daftar.ResumeLayout();
    }

    private static void AturLebarTeks(Control wadah, params Label[] label)
    {
        void SesuaikanLebar()
        {
            int lebar = wadah.ClientSize.Width - wadah.Padding.Horizontal;
            foreach (var teks in label)
            {
                teks.MaximumSize = new Size(Math.Max(1, lebar - teks.Margin.Horizontal), 0);
            }
        }

        wadah.SizeChanged += (_, _) => SesuaikanLebar();
        SesuaikanLebar();
    }

    private static Label BuatRincian(string teks, Color warna) => new()
    {
        Text = teks,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        ForeColor = warna,
        Margin = new Padding(0, 0, 0, 4),
    };

    private static (string Nama, string Deskripsi) IsiLevel(int nomor) => nomor switch
    {
        1 => ("Kenali Rumus", "Ingat rumus sebelum membalik kartu."),
        2 => ("Arti dan Alasan", "Jelaskan arti simbol dan alasan rumus."),
        3 => ("Contoh Pakai", "Pakai rumus untuk menyelesaikan soal."),
        _ => ("Latihan", "Pelajari kartu di level ini."),
    };
}

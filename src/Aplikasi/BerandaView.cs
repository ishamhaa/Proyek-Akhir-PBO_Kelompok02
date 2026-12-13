using Logika;

namespace Aplikasi;

public class BerandaView : UserControl
{
    private const int JarakKartu = 16;
    private const int LebarMinimumKartu = 272;
    private readonly FlowLayoutPanel _daftarTopik;
    private readonly TabControl _tabKelas;

    public event EventHandler<Dek>? KelasDipilih;
    public event EventHandler<string>? TopikDipilih;
    public event EventHandler? CaraPakaiDiminta;
    public event EventHandler? UlangSekarangDiminta;
    public event EventHandler? LihatPapanDiminta;

    public BerandaView(IReadOnlyList<Dek> daftarDek, int kelasAktif, int jumlahUlang, int hariBeruntun, int peringkat)
    {
        // ---------- panel header (WF1): Mathflash · ? Cara Pakai ----------
        var judul = new Label
        {
            Text = "Mathflash",
            Font = Tema.FontSubjudul,
            Anchor = AnchorStyles.Left,
            AutoSize = true,
            Margin = Padding.Empty,
        };

        var tombolBantuan = BuatTombol("?  Cara Pakai", Tema.PermukaanKartu, Tema.Teks, Tema.Garis);
        tombolBantuan.Anchor = AnchorStyles.Right;
        tombolBantuan.Click += (_, _) => CaraPakaiDiminta?.Invoke(this, EventArgs.Empty);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 16),
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(judul, 0, 0);
        header.Controls.Add(tombolBantuan, 1, 0);

        var sapaan = new Label
        {
            Text = "Mau belajar rumus apa hari ini?",
            Font = Tema.FontJudul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 16),
        };

        // ---------- dua panel berdampingan ----------
        bool bisaUlang = jumlahUlang > 0;
        var tombolUlang = bisaUlang
            ? BuatTombol("Ulang sekarang", Tema.Aksen, Tema.TeksAksen, Tema.Aksen)
            : BuatTombol("Ulang sekarang", Tema.PermukaanKartu, Tema.TeksSekunder, Tema.Garis);
        tombolUlang.Enabled = bisaUlang;
        tombolUlang.Click += (_, _) => UlangSekarangDiminta?.Invoke(this, EventArgs.Empty);

        var panelUlang = BuatPanelAksi(
            "Kartu yang waktunya diulang", $"{jumlahUlang} kartu", keterangan: null, tombolUlang);
        panelUlang.Margin = new Padding(0, 0, 8, 0);

        var tombolPapan = BuatTombol("Lihat papan", Tema.PermukaanKartu, Tema.Teks, Tema.Garis);
        tombolPapan.Click += (_, _) => LihatPapanDiminta?.Invoke(this, EventArgs.Empty);

        var panelTantangan = BuatPanelAksi(
            $"Tantangan harian · {TantanganHarian.JumlahKartu} kartu acak",
            $"{hariBeruntun} hari beruntun",
            $"Peringkatmu: #{peringkat}",
            tombolPapan);
        panelTantangan.Margin = new Padding(8, 0, 0, 0);

        var panelAtas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 20),
        };
        panelAtas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panelAtas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panelAtas.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panelAtas.Controls.Add(panelUlang, 0, 0);
        panelAtas.Controls.Add(panelTantangan, 1, 0);

        // ---------- daftar topik ----------
        _daftarTopik = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = true,
            Margin = Padding.Empty,
        };
        _daftarTopik.SizeChanged += (_, _) => AturLebarKartu();

        // TabControl: satu tab per Dek (Kelas 5, Kelas 9). Daftar topik dipindah ke tab yang dipilih.
        _tabKelas = new TabControl
        {
            Dock = DockStyle.Fill,
            Padding = new Point(18, 6),
            Margin = Padding.Empty,
        };

        foreach (var dek in daftarDek)
        {
            var halaman = new TabPage($"Kelas {dek.Kelas}")
            {
                Tag = dek,
                BackColor = Tema.Latar,
                UseVisualStyleBackColor = false,
                Padding = new Padding(12),
            };
            _tabKelas.TabPages.Add(halaman);

            if (dek.Kelas == kelasAktif)
            {
                _tabKelas.SelectedTab = halaman;
            }
        }

        _tabKelas.SelectedTab ??= _tabKelas.TabPages[0];
        _tabKelas.SelectedTab.Controls.Add(_daftarTopik);
        _tabKelas.SelectedIndexChanged += (_, _) =>
        {
            if (_tabKelas.SelectedTab is { Tag: Dek dek } halaman)
            {
                halaman.Controls.Add(_daftarTopik);
                KelasDipilih?.Invoke(this, dek);
            }
        };

        var isi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(32, 20, 32, 24),
        };
        isi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        isi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        isi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        isi.RowStyles.Add(new RowStyle(SizeType.Absolute, 240));
        isi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        isi.Controls.Add(header, 0, 0);
        isi.Controls.Add(sapaan, 0, 1);
        isi.Controls.Add(panelAtas, 0, 2);
        isi.Controls.Add(_tabKelas, 0, 3);
        Controls.Add(isi);
    }

    public void KosongkanTopik()
    {
        while (_daftarTopik.Controls.Count > 0)
        {
            var kartu = _daftarTopik.Controls[0];
            _daftarTopik.Controls.RemoveAt(0);
            kartu.Dispose();
        }
    }

    public void TambahKartuTopik(string kode, string nama, string rumusUtama, int bintang, int bintangMaksimal)
    {
        var kartu = new KartuTopik(nama, rumusUtama, bintang, bintangMaksimal)
        {
            Margin = new Padding(0, 0, JarakKartu, JarakKartu),
            Cursor = Cursors.Hand,
        };
        kartu.Click += (_, _) => TopikDipilih?.Invoke(this, kode);

        _daftarTopik.Controls.Add(kartu);
        AturLebarKartu();
    }

    private static Panel BuatPanelAksi(string judul, string angka, string? keterangan, Button tombol)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            BackColor = Tema.PermukaanKartu,
        };

        var teks = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
        };
        teks.Controls.Add(new Label
        {
            Text = judul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4),
        });
        teks.Controls.Add(new Label
        {
            Text = angka,
            Font = Tema.FontSubjudul,
            ForeColor = Tema.Aksen,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4),
        });

        if (keterangan is not null)
        {
            teks.Controls.Add(new Label
            {
                Text = keterangan,
                ForeColor = Tema.Aksen,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4),
            });
        }

        tombol.AutoSize = false;
        tombol.Dock = DockStyle.Bottom;
        tombol.Height = 44;

        // Urutan penting: kontrol Fill ditambahkan lebih dulu, baru kontrol yang menempel di tepi.
        panel.Controls.Add(teks);
        panel.Controls.Add(tombol);

        panel.Paint += (_, e) =>
        {
            using var garis = new Pen(Tema.Garis);
            e.Graphics.DrawRectangle(garis, 0, 0, panel.Width - 1, panel.Height - 1);
        };
        return panel;
    }

    private void AturLebarKartu()
    {
        if (_daftarTopik.ClientSize.Width <= 0)
        {
            return;
        }

        int lebarTersedia = _daftarTopik.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        int kolom = Math.Clamp((lebarTersedia + JarakKartu) / (LebarMinimumKartu + JarakKartu), 1, 4);
        int lebarKartu = Math.Max(1, lebarTersedia / kolom - JarakKartu);

        _daftarTopik.SuspendLayout();
        try
        {
            int tinggiKartu = 184;
            foreach (Control kartu in _daftarTopik.Controls)
            {
                kartu.Width = lebarKartu;
                if (kartu is KartuTopik topik)
                {
                    tinggiKartu = Math.Max(tinggiKartu, topik.TinggiDibutuhkan());
                }
            }

            foreach (Control kartu in _daftarTopik.Controls)
            {
                kartu.Height = tinggiKartu;
            }
        }
        finally
        {
            _daftarTopik.ResumeLayout();
        }
    }

    private static Button BuatTombol(string teks, Color latar, Color teksTombol, Color garis)
    {
        var tombol = new Button
        {
            Text = teks,
            BackColor = latar,
            ForeColor = teksTombol,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            MinimumSize = new Size(0, 44),
            Padding = new Padding(12, 0, 12, 0),
            Margin = Padding.Empty,
        };
        tombol.FlatAppearance.BorderColor = garis;
        return tombol;
    }

    /// <summary>TopikCard di WF1: nama topik, rumus utama, bilah kemajuan, dan {bintang}/9 ★.</summary>
    private sealed class KartuTopik : Button
    {
        private const int Inset = 20;
        private const int TinggiBilah = 8;
        private const TextFormatFlags Format = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding
            | TextFormatFlags.EndEllipsis;

        private readonly string _rumus;
        private readonly string _progres;
        private readonly int _bintang;
        private readonly int _bintangMaksimal;

        public KartuTopik(string nama, string rumus, int bintang, int bintangMaksimal)
        {
            Text = nama;
            _rumus = rumus;
            _bintang = bintang;
            _bintangMaksimal = Math.Max(1, bintangMaksimal);
            _progres = $"{bintang}/{bintangMaksimal} ★";
            AccessibleName = nama;
            AccessibleDescription = $"{rumus}. {bintang} dari {bintangMaksimal} bintang.";

            Height = 184;
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            UseMnemonic = false;
        }

        public int TinggiDibutuhkan()
        {
            int lebarTeks = Math.Max(0, Width - 2 * Inset);

            int tinggiJudul = TextRenderer.MeasureText(
                Text, Tema.FontSubjudul, new Size(lebarTeks, int.MaxValue),
                Format | TextFormatFlags.WordBreak).Height;
            int tinggiRumus = TextRenderer.MeasureText(
                _rumus, Tema.FontRumus, new Size(lebarTeks, int.MaxValue),
                Format | TextFormatFlags.WordBreak).Height;
            int tinggiProgres = TextRenderer.MeasureText(
                _progres, Tema.FontIsi, new Size(lebarTeks, int.MaxValue), Format).Height;

            return 16 + tinggiJudul + 8 + tinggiRumus + 10 + TinggiBilah + 8 + tinggiProgres + Inset;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            bool disorot = ClientRectangle.Contains(PointToClient(MousePosition));
            e.Graphics.Clear(disorot ? Tema.PermukaanSorot : Tema.PermukaanKartu);

            using var garis = new Pen(Focused ? Tema.Aksen : Tema.Garis);
            e.Graphics.DrawRectangle(garis, 0, 0, Width - 1, Height - 1);
            if (Focused)
            {
                e.Graphics.DrawRectangle(garis, 2, 2, Width - 5, Height - 5);
            }

            int lebarTeks = Math.Max(0, Width - 2 * Inset);

            int tinggiProgres = TextRenderer.MeasureText(
                e.Graphics, _progres, Tema.FontIsi, new Size(lebarTeks, int.MaxValue), Format).Height;
            int atasProgres = Height - Inset - tinggiProgres;
            int atasBilah = atasProgres - 8 - TinggiBilah;

            int tinggiJudul = TextRenderer.MeasureText(
                e.Graphics, Text, Tema.FontSubjudul, new Size(lebarTeks, int.MaxValue),
                Format | TextFormatFlags.WordBreak).Height;
            TextRenderer.DrawText(e.Graphics, Text, Tema.FontSubjudul,
                new Rectangle(Inset, 16, lebarTeks, tinggiJudul), Tema.Teks,
                Format | TextFormatFlags.WordBreak);

            int atasRumus = 16 + tinggiJudul + 8;
            int tinggiRumus = Math.Max(0, atasBilah - 10 - atasRumus);
            TextRenderer.DrawText(e.Graphics, _rumus, Tema.FontRumus,
                new Rectangle(Inset, atasRumus, lebarTeks, tinggiRumus), Tema.Aksen,
                Format | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);

            // ProgressBar: bagian terisi = bintang yang sudah didapat dari bintang maksimal.
            using var latarBilah = new SolidBrush(Tema.Garis);
            using var isiBilah = new SolidBrush(Tema.Aksen);
            e.Graphics.FillRectangle(latarBilah, Inset, atasBilah, lebarTeks, TinggiBilah);
            e.Graphics.FillRectangle(isiBilah, Inset, atasBilah, lebarTeks * _bintang / _bintangMaksimal, TinggiBilah);

            TextRenderer.DrawText(e.Graphics, _progres, Tema.FontIsi,
                new Rectangle(Inset, atasProgres, lebarTeks, tinggiProgres), Tema.TeksSekunder, Format);
        }
    }
}
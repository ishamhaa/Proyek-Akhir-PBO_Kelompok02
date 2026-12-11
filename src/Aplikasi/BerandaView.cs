using Logika;

namespace Aplikasi;

public class BerandaView : UserControl
{
    private const int JarakKartu = 16;
    private const int LebarMinimumKartu = 272;
    private readonly FlowLayoutPanel _daftarTopik;

    public event EventHandler<Dek>? KelasDipilih;
    public event EventHandler<string>? TopikDipilih;
    public event EventHandler? CaraPakaiDiminta;
    public event EventHandler? UlangSekarangDiminta;
    public event EventHandler? LihatPapanDiminta;

    public BerandaView(IReadOnlyList<Dek> daftarDek, int kelasAktif, int jumlahUlang, int hariBeruntun, int peringkat)
    {
        var judul = new Label
        {
            Text = "Mathflash",
            Font = Tema.FontJudul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 20),
        };

        var ringkasan = new Label
        {
            Text = $"{jumlahUlang} kartu siap diulang",
            ForeColor = Tema.TeksSekunder,
            Anchor = AnchorStyles.Left,
            AutoSize = true,
            Margin = new Padding(0, 0, 16, 0),
        };

        bool bisaUlang = jumlahUlang > 0;
        var tombolUlang = bisaUlang
            ? BuatTombol("Ulang sekarang", Tema.Aksen, Tema.TeksAksen, Tema.Aksen)
            : BuatTombol("Ulang sekarang", Tema.PermukaanKartu, Tema.TeksSekunder, Tema.Garis);
        tombolUlang.Margin = new Padding(0, 0, 12, 0);
        tombolUlang.Enabled = bisaUlang;
        tombolUlang.Click += (_, _) => UlangSekarangDiminta?.Invoke(this, EventArgs.Empty);

        var tombolBantuan = BuatTombol("Cara pakai", Tema.PermukaanKartu, Tema.Teks, Tema.Garis);
        tombolBantuan.Click += (_, _) => CaraPakaiDiminta?.Invoke(this, EventArgs.Empty);

        var panelUlang = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 0, 12),
            BackColor = Tema.PermukaanKartu,
        };
        panelUlang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelUlang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panelUlang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panelUlang.Controls.Add(ringkasan, 0, 0);
        panelUlang.Controls.Add(tombolUlang, 1, 0);
        panelUlang.Controls.Add(tombolBantuan, 2, 0);
        
        var ringkasanTantangan = new Label
        {
            Text = $"Tantangan harian: {hariBeruntun} hari beruntun · Peringkatmu #{peringkat}",
            ForeColor = Tema.TeksSekunder,
            Anchor = AnchorStyles.Left,
            AutoSize = true,
            Margin = new Padding(0, 0, 16, 0),
        };

        var tombolPapan = BuatTombol("Lihat papan", Tema.PermukaanKartu, Tema.Teks, Tema.Garis);
        tombolPapan.Click += (_, _) => LihatPapanDiminta?.Invoke(this, EventArgs.Empty);

        var panelTantangan = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 0, 28),
            BackColor = Tema.PermukaanKartu,
        };
        panelTantangan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelTantangan.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panelTantangan.Controls.Add(ringkasanTantangan, 0, 0);
        panelTantangan.Controls.Add(tombolPapan, 1, 0);

        var judulTopik = new Label
        {
            Text = "Topik latihan",
            Font = Tema.FontSubjudul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
        };

        var pilihanKelas = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 16),
        };

        foreach (var dek in daftarDek)
        {
            pilihanKelas.Controls.Add(BuatPilihanKelas(dek, dek.Kelas == kelasAktif));
        }

        _daftarTopik = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = true,
            Margin = Padding.Empty,
        };
        _daftarTopik.SizeChanged += (_, _) => AturLebarKartu();

        var isi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(32, 24, 32, 24),
        };
        isi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        isi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        isi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        isi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        isi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        isi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        isi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        isi.Controls.Add(judul, 0, 0);
        isi.Controls.Add(panelUlang, 0, 1);
        isi.Controls.Add(panelTantangan, 0, 2);
        isi.Controls.Add(judulTopik, 0, 3);
        isi.Controls.Add(pilihanKelas, 0, 4);
        isi.Controls.Add(_daftarTopik, 0, 5);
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
        var kartu = new KartuTopik(nama, rumusUtama, $"{bintang} dari {bintangMaksimal} bintang")
        {
            Margin = new Padding(0, 0, JarakKartu, JarakKartu),
            Cursor = Cursors.Hand,
        };
        kartu.Click += (_, _) => TopikDipilih?.Invoke(this, kode);

        _daftarTopik.Controls.Add(kartu);
        AturLebarKartu();
    }

    private RadioButton BuatPilihanKelas(Dek dek, bool terpilih)
    {
        var tombol = new RadioButton
        {
            Text = $"Kelas {dek.Kelas}",
            Appearance = Appearance.Button,
            AutoSize = true,
            MinimumSize = new Size(112, 44),
            TextAlign = ContentAlignment.MiddleCenter,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Margin = new Padding(0, 0, 8, 0),
            Checked = terpilih,
        };

        void Warnai()
        {
            tombol.BackColor = tombol.Checked ? Tema.Aksen : Tema.PermukaanKartu;
            tombol.ForeColor = tombol.Checked ? Tema.TeksAksen : Tema.Teks;
            tombol.FlatAppearance.CheckedBackColor = Tema.Aksen;
            tombol.FlatAppearance.BorderColor = tombol.Checked ? Tema.Aksen : Tema.Garis;
        }

        tombol.CheckedChanged += (_, _) =>
        {
            Warnai();
            if (tombol.Checked)
            {
                KelasDipilih?.Invoke(this, dek);
            }
        };
        Warnai();
        return tombol;
    }

    private void AturLebarKartu()
    {
        if (_daftarTopik.ClientSize.Width <= 0)
        {
            return;
        }

        int lebarTersedia = _daftarTopik.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        int kolom = Math.Clamp((lebarTersedia + JarakKartu) / (LebarMinimumKartu + JarakKartu), 1, 3);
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

    private sealed class KartuTopik : Button
    {
        private readonly string _rumus;
        private readonly string _progres;

        public KartuTopik(string nama, string rumus, string progres)
        {
            Text = nama;
            AccessibleName = nama;
            AccessibleDescription = $"{rumus}. {progres}.";
            _rumus = rumus;
            _progres = progres;

            Height = 184;
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            UseMnemonic = false;
        }

        public int TinggiDibutuhkan()
        {
            const int inset = 20;
            int lebarTeks = Math.Max(0, Width - 2 * inset);
            const TextFormatFlags format = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding
                | TextFormatFlags.EndEllipsis;

            int tinggiJudul = TextRenderer.MeasureText(
                Text, Tema.FontSubjudul, new Size(lebarTeks, int.MaxValue),
                format | TextFormatFlags.WordBreak).Height;
            int tinggiRumus = TextRenderer.MeasureText(
                _rumus, Tema.FontRumus, new Size(lebarTeks, int.MaxValue),
                format | TextFormatFlags.WordBreak).Height;
            int tinggiProgres = TextRenderer.MeasureText(
                _progres, Tema.FontIsi, new Size(lebarTeks, int.MaxValue), format).Height;

            return 16 + tinggiJudul + 8 + tinggiRumus + 10 + 1 + 10 + tinggiProgres + inset;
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

        const int inset = 20;
        int lebarTeks = Math.Max(0, Width - 2 * inset);
        const TextFormatFlags format = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding
            | TextFormatFlags.EndEllipsis;

        int tinggiProgres = TextRenderer.MeasureText(e.Graphics, _progres, Tema.FontIsi, new Size(lebarTeks, int.MaxValue), format).Height;
        int atasProgres = Height - inset - tinggiProgres;
        int garisY = atasProgres - 10;

        int tinggiJudul = TextRenderer.MeasureText(
            e.Graphics, Text, Tema.FontSubjudul, new Size(lebarTeks, int.MaxValue),
            format | TextFormatFlags.WordBreak).Height;
        TextRenderer.DrawText(e.Graphics, Text, Tema.FontSubjudul,
            new Rectangle(inset, 16, lebarTeks, tinggiJudul), Tema.Teks,
            format | TextFormatFlags.WordBreak);

        int atasRumus = 16 + tinggiJudul + 8;
        int tinggiRumus = Math.Max(0, garisY - 8 - atasRumus);
        TextRenderer.DrawText(e.Graphics, _rumus, Tema.FontRumus,
            new Rectangle(inset, atasRumus, lebarTeks, tinggiRumus), Tema.Aksen,
                        format | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);

        e.Graphics.DrawLine(garis, inset, garisY, Math.Max(inset, Width - inset), garisY);
        TextRenderer.DrawText(e.Graphics, _progres, Tema.FontIsi,
            new Rectangle(inset, atasProgres, lebarTeks, tinggiProgres), Tema.TeksSekunder, format);
        }
    }
}

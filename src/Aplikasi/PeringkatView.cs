using System.Globalization;
using Logika;

namespace Aplikasi;

public class PeringkatView : UserControl
{
    private const int LebarTeksKartu = 300;
    private const int LebarTeksPapan = 500;

    public event EventHandler? BerandaDiminta;
    public event EventHandler? CaraPakaiDiminta;
    public event EventHandler? MulaiTantanganDiminta;
    public event EventHandler<string>? NamaSamaranDipilih;

    public PeringkatView(
        DateOnly hariIni,
        string namaSamaran,
        int hariBeruntun,
        bool bisaMulai,
        IReadOnlyList<EntriPeringkat> papan,
        IReadOnlyList<string> daftarNama)
    {
        // Panel header: Beranda, judul, Cara Pakai.
        var tombolBeranda = BuatTombol("←  Beranda", Tema.PermukaanKartu, Tema.Teks, Tema.Garis);
        tombolBeranda.Click += (_, _) => BerandaDiminta?.Invoke(this, EventArgs.Empty);

        var judul = new Label
        {
            Text = "Tantangan Harian",
            Font = Tema.FontSubjudul,
            Anchor = AnchorStyles.Left,
            AutoSize = true,
            Margin = new Padding(16, 0, 0, 0),
        };

        var tombolBantuan = BuatTombol("?  Cara Pakai", Tema.PermukaanKartu, Tema.Teks, Tema.Garis);
        tombolBantuan.Click += (_, _) => CaraPakaiDiminta?.Invoke(this, EventArgs.Empty);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 20),
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(tombolBeranda, 0, 0);
        header.Controls.Add(judul, 1, 0);
        header.Controls.Add(tombolBantuan, 2, 0);

        // Panel kiri atas: tantangan hari ini.
        var kapsiTantangan = new Label
        {
            Text = "TANTANGAN HARI INI",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4),
        };

        var judulTantangan = new Label
        {
            Text = $"{TantanganHarian.JumlahKartu} kartu acak dari topik yang sudah dipelajari",
            Font = Tema.FontSubjudul,
            AutoSize = true,
            MaximumSize = new Size(LebarTeksKartu, 0),
            Margin = new Padding(0, 0, 0, 12),
        };

        var labelBeruntun = new Label
        {
            Text = $"Hari beruntunmu: {hariBeruntun} hari",
            ForeColor = Tema.Aksen,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
        };

        var tombolMulai = BuatTombol("Mulai tantangan", Tema.Aksen, Tema.TeksAksen, Tema.Aksen);
        tombolMulai.Dock = DockStyle.Fill;
        tombolMulai.Enabled = bisaMulai;
        tombolMulai.Click += (_, _) => MulaiTantanganDiminta?.Invoke(this, EventArgs.Empty);

        var panelTantangan = BuatPanelKiri(kapsiTantangan, judulTantangan, labelBeruntun, tombolMulai);
        if (!bisaMulai)
        {
            panelTantangan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelTantangan.Controls.Add(new Label
            {
                Text = "Pelajari satu topik dulu supaya ada kartu yang bisa diacak.",
                ForeColor = Tema.TeksSekunder,
                AutoSize = true,
                MaximumSize = new Size(LebarTeksKartu, 0),
                Margin = new Padding(0, 12, 0, 0),
            });
        }

        // Panel kiri bawah: nama samaran, dipilih dari daftar (tanpa ketik bebas).
        var kapsiNama = new Label
        {
            Text = "Kamu bermain sebagai",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4),
        };

        var labelNama = new Label
        {
            Text = namaSamaran,
            Font = Tema.FontSubjudul,
            ForeColor = Tema.Aksen,
            AutoSize = true,
            MaximumSize = new Size(LebarTeksKartu, 0),
            Margin = new Padding(0, 0, 0, 12),
        };

        var pilihNama = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
        };
        foreach (var nama in daftarNama)
        {
            pilihNama.Items.Add(nama);
        }

        // Nama bawaan "Pelajar" tidak ada di daftar, jadi sebelum memilih tidak ada item yang terpilih.
        pilihNama.SelectedItem = namaSamaran;
        pilihNama.SelectedIndexChanged += (_, _) =>
        {
            if (pilihNama.SelectedItem is string dipilih)
            {
                NamaSamaranDipilih?.Invoke(this, dipilih);
            }
        };

        var petunjukNama = new Label
        {
            Text = "Pilih dari daftar nama hewan. Jangan pakai nama asli.",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            MaximumSize = new Size(LebarTeksKartu, 0),
            Margin = new Padding(0, 12, 0, 0),
        };

        var panelNama = BuatPanelKiri(kapsiNama, labelNama, pilihNama, petunjukNama);

        var kolomKiri = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            AutoScroll = true,
            Margin = new Padding(0, 0, 16, 0),
        };
        kolomKiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        kolomKiri.Controls.Add(panelTantangan, 0, 0);
        kolomKiri.Controls.Add(panelNama, 0, 1);

        // Panel kanan: papan peringkat hari ini.
        var judulPapan = new Label
        {
            Text = "Papan peringkat hari ini",
            Font = Tema.FontSubjudul,
            Anchor = AnchorStyles.Left,
            AutoSize = true,
            Margin = Padding.Empty,
        };

        var tanggal = new Label
        {
            Text = hariIni.ToString("dddd, d MMMM yyyy", CultureInfo.GetCultureInfo("id-ID")),
            ForeColor = Tema.Aksen,
            Anchor = AnchorStyles.Right,
            AutoSize = true,
            Margin = Padding.Empty,
        };

        var catatanPapan = new Label
        {
            Text = "✓ = sudah belajar hari ini. Rival dibuat acak oleh aplikasi, bukan pemain sungguhan. "
                + "Data hanya tersimpan di komputer ini.",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            MaximumSize = new Size(LebarTeksPapan, 0),
            Margin = Padding.Empty,
        };

        var panelPapan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            Padding = new Padding(20),
            BackColor = Tema.PermukaanKartu,
        };
        panelPapan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelPapan.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panelPapan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelPapan.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panelPapan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelPapan.Controls.Add(judulPapan, 0, 0);
        panelPapan.Controls.Add(tanggal, 1, 0);
        var daftar = BuatDaftar(papan);
        panelPapan.Controls.Add(daftar, 0, 1);
        panelPapan.SetColumnSpan(daftar, 2);
        panelPapan.Controls.Add(catatanPapan, 0, 2);
        panelPapan.SetColumnSpan(catatanPapan, 2);

        var badan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
        };
        badan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        badan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        badan.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        badan.Controls.Add(kolomKiri, 0, 0);
        badan.Controls.Add(panelPapan, 1, 0);

        var isi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(32, 24, 32, 24),
        };
        isi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        isi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        isi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        isi.Controls.Add(header, 0, 0);
        isi.Controls.Add(badan, 0, 1);
        Controls.Add(isi);
    }

    private static TableLayoutPanel BuatPanelKiri(params Control[] isi)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Padding = new Padding(20),
            Margin = new Padding(0, 0, 0, 16),
            BackColor = Tema.PermukaanKartu,
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        foreach (var kontrol in isi)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(kontrol);
        }

        return panel;
    }

    private static ListView BuatDaftar(IReadOnlyList<EntriPeringkat> papan)
    {
        var daftar = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            HideSelection = true,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            BorderStyle = BorderStyle.None,
            BackColor = Tema.PermukaanKartu,
            Font = Tema.FontIsi,
            Margin = new Padding(0, 12, 0, 12),
        };
        daftar.Columns.Add("#", 60);
        daftar.Columns.Add("Nama samaran", 200);
        daftar.Columns.Add("Hari beruntun", 170);
        daftar.Columns.Add("Hari ini", 110);

        var tebal = new Font(Tema.FontIsi, FontStyle.Bold);
        foreach (var entri in papan)
        {
            var baris = new ListViewItem(entri.Peringkat.ToString(CultureInfo.InvariantCulture));
            baris.SubItems.Add(entri.Nama);
            baris.SubItems.Add($"{entri.HariBeruntun} hari");
            baris.SubItems.Add(entri.Main ? "✓" : "-");

            if (entri.Pemain)
            {
                // Baris pemain sendiri disorot.
                baris.BackColor = Tema.PermukaanSorot;
                baris.ForeColor = Tema.Aksen;
                baris.Font = tebal;
            }

            daftar.Items.Add(baris);
        }

        daftar.SizeChanged += (_, _) =>
            daftar.Columns[1].Width = Math.Max(120, daftar.ClientSize.Width - 60 - 170 - 110 - 4);
        daftar.Disposed += (_, _) => tebal.Dispose();
        return daftar;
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
}
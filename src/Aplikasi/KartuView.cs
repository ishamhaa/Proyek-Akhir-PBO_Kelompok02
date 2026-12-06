using Logika;

namespace Aplikasi;

public class KartuView : UserControl
{
    private readonly SesiKartu _sesi;
    private readonly List<Butir> _kartuLupa = new();

    private readonly Label _kemajuan;
    private readonly ProgressBar _bilah;

    private readonly Panel _kartuDepan;
    private readonly Label _depan;

    private readonly Panel _kartuBelakang;
    private readonly Label _rumus;
    private readonly Label _tampilBelakang;
    private readonly Label _tanyaIngat;
    private readonly FlowLayoutPanel _panelNilai;
    private readonly Label _umpanBalik;
    private readonly Button _tombolLanjut;

    private int _nomorKartu = 1;
    private SesiSelesaiEventArgs? _hasilAkhir;

    public event EventHandler<SesiSelesaiEventArgs>? SesiSelesai;
    public event EventHandler? KeluarDiminta;
    public event EventHandler? CaraPakaiDiminta;

    /// <summary>Kartu yang ditandai Lupa, dipakai HasilView (WF4).</summary>
    public IReadOnlyList<Butir> KartuLupa => _kartuLupa;

    public KartuView(SesiKartu sesi, string namaTopik, int? nomorLevel)
    {
        _sesi = sesi ?? throw new ArgumentNullException(nameof(sesi));

        // ---------- header ----------
        var tombolKeluar = new Button
        {
            Text = "←  Keluar",
            Size = new Size(140, 44),
            Location = new Point(16, 10),
        };
        tombolKeluar.Click += (_, _) => KeluarDiminta?.Invoke(this, EventArgs.Empty);

        var judul = new Label
        {
            Text = nomorLevel is int nomor ? $"{namaTopik}  ·  Level {nomor}" : namaTopik,
            Font = Tema.FontSubjudul,
            AutoSize = true,
            Location = new Point(172, 18),
        };

        var tombolBantuan = new Button
        {
            Text = "Cara pakai",
            Size = new Size(170, 44),
        };
        tombolBantuan.Click += (_, _) => CaraPakaiDiminta?.Invoke(this, EventArgs.Empty);

        var header = new Panel { Dock = DockStyle.Top, Height = 66 };
        header.Controls.Add(tombolKeluar);
        header.Controls.Add(judul);
        header.Controls.Add(tombolBantuan);
        header.Resize += (_, _) =>
            tombolBantuan.Location = new Point(header.Width - tombolBantuan.Width - 16, 10);

        // ---------- bilah kemajuan ----------
        _kemajuan = new Label { AutoSize = true, Location = new Point(16, 8) };
        _bilah = new ProgressBar
        {
            Location = new Point(16, 40),
            Height = 10,
            Minimum = 0,
            Maximum = _sesi.JumlahKartu,
        };

        var panelKemajuan = new Panel { Dock = DockStyle.Top, Height = 62 };
        panelKemajuan.Controls.Add(_kemajuan);
        panelKemajuan.Controls.Add(_bilah);
        panelKemajuan.Resize += (_, _) => _bilah.Width = panelKemajuan.Width - 32;

        // ---------- sisi depan ----------
        var labelSisiDepan = new Label
        {
            Text = "Sisi depan",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10),
        };

        _depan = new Label
        {
            Font = Tema.FontSubjudul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 24),
        };

        var tombolBalik = new Button
        {
            Text = "Balik kartu",
            Size = new Size(220, 52),
            Margin = Padding.Empty,
        };
        tombolBalik.Click += (_, _) => Balik();

        _kartuDepan = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Tema.PermukaanKartu };
        _kartuDepan.Controls.Add(SusunIsi(labelSisiDepan, _depan, tombolBalik));

        // ---------- sisi belakang ----------
        var labelRumusUtama = new Label
        {
            Text = "Rumus utama",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        _rumus = new Label
        {
            Font = Tema.FontRumus,
            ForeColor = Tema.Aksen,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
        };

        _tampilBelakang = new Label
        {
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 16),
        };

        _tanyaIngat = new Label
        {
            Text = "Seberapa ingat kamu tadi?",
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        _panelNilai = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = Padding.Empty,
        };
        _panelNilai.Controls.Add(BuatTombolNilai("Lupa", TingkatIngat.Lupa));
        _panelNilai.Controls.Add(BuatTombolNilai("Ragu", TingkatIngat.Ragu));
        _panelNilai.Controls.Add(BuatTombolNilai("Ingat", TingkatIngat.Ingat));

        _umpanBalik = new Label
        {
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
            Visible = false,
        };

        _tombolLanjut = new Button
        {
            Text = "Lanjut",
            Size = new Size(220, 52),
            Margin = Padding.Empty,
            Visible = false,
        };
        _tombolLanjut.Click += (_, _) => Lanjut();

        _kartuBelakang = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Tema.PermukaanKartu,
            Visible = false,
        };
        _kartuBelakang.Controls.Add(SusunIsi(
            labelRumusUtama, _rumus, _tampilBelakang, _tanyaIngat, _panelNilai, _umpanBalik, _tombolLanjut));
        _kartuDepan.SizeChanged += (_, _) => AturLebarTeks(_kartuDepan, _depan);
        _kartuBelakang.SizeChanged += (_, _) => AturLebarTeks(_kartuBelakang, _rumus, _tampilBelakang, _umpanBalik);

        var isi = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
        isi.Controls.Add(_kartuBelakang);
        isi.Controls.Add(_kartuDepan);

        Controls.Add(isi);
        Controls.Add(panelKemajuan);
        Controls.Add(header);

        // K6: tampilan berlangganan event yang dideklarasikan di proyek Logika
        _sesi.KartuDinilai += SaatKartuDinilai;
        _sesi.SesiSelesai += SaatSesiSelesai;

        TampilkanKartu();
    }

    private static TableLayoutPanel SusunIsi(params Control[] kontrol)
    {
        var isi = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Padding = new Padding(24),
        };
        isi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var elemen in kontrol)
        {
            isi.Controls.Add(elemen);
        }

        return isi;
    }

    private static void AturLebarTeks(Panel panel, params Label[] label)
    {
        int lebar = Math.Max(1, panel.ClientSize.Width - 48 - SystemInformation.VerticalScrollBarWidth);
        foreach (var teks in label)
        {
            teks.MaximumSize = new Size(lebar, 0);
        }
    }

    private Button BuatTombolNilai(string teks, TingkatIngat tingkat)
    {
        var tombol = new Button
        {
            Text = teks,
            Size = new Size(172, 48),
            Margin = new Padding(0, 0, 16, 0),
        };
        tombol.Click += (_, _) => Nilai(tingkat);
        return tombol;
    }

    private void TampilkanKartu()
    {
        var kartu = _sesi.KartuSaatIni;
        if (kartu is null) return;

        _kemajuan.Text = $"Kartu {_nomorKartu} dari {_sesi.JumlahKartu}";
        _bilah.Value = _nomorKartu - 1;
        _depan.Text = kartu.Depan;
        _kartuDepan.AutoScrollPosition = Point.Empty;
        _kartuBelakang.AutoScrollPosition = Point.Empty;

        _kartuDepan.Visible = true;
        _kartuBelakang.Visible = false;

        _panelNilai.Visible = true;
        _umpanBalik.Visible = false;
        _tombolLanjut.Visible = false;
    }

    private void Balik()
    {
        var kartu = _sesi.KartuSaatIni;
        if (kartu is null) return;

        _sesi.Balik();

        _rumus.Text = kartu.Rumus;
        string penjelasan = kartu.TampilBelakang();
        _tampilBelakang.Text = penjelasan == kartu.Rumus
            ? kartu.NamaRumus
            : string.Join(Environment.NewLine, penjelasan.Split(Environment.NewLine)
                .Where(baris => baris != kartu.Rumus && baris != $"Rumus: {kartu.Rumus}"));

        _kartuDepan.Visible = false;
        _kartuBelakang.Visible = true;
        _panelNilai.Controls[0].Focus();
    }

    private void Nilai(TingkatIngat tingkat)
    {
        _panelNilai.Enabled = false;
        try
        {
            _sesi.Nilai(tingkat);
        }
        catch (PenilaianTidakValidException ex)
        {
            MessageBox.Show(ex.Message, "Mathflash");
        }
        finally
        {
            _panelNilai.Enabled = true;
        }
    }

    private void SaatKartuDinilai(object? pengirim, KartuDinilaiEventArgs e)
    {
        if (e.Tingkat == TingkatIngat.Lupa)
        {
            _kartuLupa.Add(e.Kartu);
        }

        _umpanBalik.Text = e.Kartu.UmpanBalik(e.Tingkat);

        _tanyaIngat.Visible = false;
        _panelNilai.Visible = false;
        _umpanBalik.Visible = true;
        _tombolLanjut.Visible = true;
        _tombolLanjut.Focus();
        _bilah.Value = _nomorKartu;
    }

    private void SaatSesiSelesai(object? pengirim, SesiSelesaiEventArgs e)
    {
        _hasilAkhir = e;
        _tombolLanjut.Text = "Lihat hasil";
    }

    private void Lanjut()
    {
        if (_hasilAkhir is not null)
        {
            SesiSelesai?.Invoke(this, _hasilAkhir);
            return;
        }

        _nomorKartu++;
        _tanyaIngat.Visible = true;
        TampilkanKartu();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _sesi.KartuDinilai -= SaatKartuDinilai;
            _sesi.SesiSelesai -= SaatSesiSelesai;
        }

        base.Dispose(disposing);
    }
}

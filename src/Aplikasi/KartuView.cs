using System.Text.RegularExpressions;
using Logika;

namespace Aplikasi;

public class KartuView : UserControl
{
    private readonly SesiKartu _sesi;
    private readonly List<Butir> _kartuLupa = new();

    private readonly Label _kemajuan;
    private readonly ProgressBar _bilah;

    private readonly Panel _kartuDepan;
    private readonly Label _labelDepan;
    private readonly Label _depan;
    private readonly Label _petunjukDepan;

    private readonly Panel _kartuBelakang;
    private readonly Label _rumus;
    private readonly Label _tampilBelakang;
    private readonly TableLayoutPanel _kotakPenjelasan;
    private readonly Label _labelLangkah;
    private readonly FlowLayoutPanel _daftarLangkah;
    private readonly FlowLayoutPanel _barisJawaban;
    private readonly Label _jawaban;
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
            Text = "?  Cara Pakai",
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

        // ---------- sisi depan (WF2 dan WF3) ----------
        _labelDepan = new Label
        {
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10),
        };

        _depan = new Label
        {
            Font = Tema.FontSubjudul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 16),
        };

        _petunjukDepan = new Label
        {
            Text = "Kerjakan di kertas dulu, lalu balik kartu.",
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
        _kartuDepan.Controls.Add(SusunIsi(_labelDepan, _depan, _petunjukDepan, tombolBalik));

        // ---------- sisi belakang ----------
        var labelRumusUtama = new Label
        {
            Text = "RUMUS UTAMA",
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

        // Level 2: Arti tiap huruf | Kenapa begitu?  ·  Level 3: Diketahui | Kenapa rumus ini?
        _kotakPenjelasan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            Margin = new Padding(0, 0, 0, 4),
        };
        _kotakPenjelasan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _kotakPenjelasan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        _labelLangkah = new Label
        {
            Text = "Langkah",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        // Satu Label per langkah (WF3).
        _daftarLangkah = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 0, 4),
        };

        _jawaban = new Label
        {
            Font = Tema.FontSubjudul,
            ForeColor = Tema.Aksen,
            AutoSize = true,
            Margin = Padding.Empty,
        };

        _barisJawaban = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 20),
        };
        _barisJawaban.Controls.Add(new Label
        {
            Text = "Jawaban",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 4, 16, 0),
        });
        _barisJawaban.Controls.Add(_jawaban);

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
            Margin = new Padding(0, 0, 0, 12),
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
            labelRumusUtama, _rumus, _tampilBelakang, _kotakPenjelasan, _labelLangkah, _daftarLangkah,
            _barisJawaban, _tanyaIngat, _panelNilai, _umpanBalik, _tombolLanjut));
        _kartuDepan.SizeChanged += (_, _) => AturLebarTeks(_kartuDepan, _depan, _petunjukDepan);
        _kartuBelakang.SizeChanged += (_, _) => AturLebarBelakang();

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

    private static int LebarIsi(Panel panel) =>
        Math.Max(1, panel.ClientSize.Width - 48 - SystemInformation.VerticalScrollBarWidth);

    private static void AturLebarTeks(Panel panel, params Label[] label)
    {
        int lebar = LebarIsi(panel);
        foreach (var teks in label)
        {
            teks.MaximumSize = new Size(lebar, 0);
        }
    }

    private void AturLebarBelakang()
    {
        AturLebarTeks(_kartuBelakang, _rumus, _tampilBelakang, _umpanBalik);
        int lebar = LebarIsi(_kartuBelakang);

        // Teks di kotak: setengah lebar dikurangi jarak antarkotak (12) dan padding kotak (2 × 12).
        foreach (Control kotak in _kotakPenjelasan.Controls)
        {
            foreach (Control teks in kotak.Controls)
            {
                teks.MaximumSize = new Size(Math.Max(1, lebar / 2 - 12 - 24), 0);
            }
        }

        foreach (Control langkah in _daftarLangkah.Controls)
        {
            langkah.MinimumSize = new Size(lebar, 0);
            langkah.MaximumSize = new Size(lebar, 0);
        }

        _jawaban.MaximumSize = new Size(Math.Max(1, lebar - 120), 0);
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

    private static string NamaLevel(int nomorLevel) => nomorLevel switch
    {
        1 => "Level 1: Kenali Rumus",
        2 => "Level 2: Arti dan Alasan",
        _ => "Level 3: Contoh Pakai",
    };

    private void TampilkanKartu()
    {
        var kartu = _sesi.KartuSaatIni;
        if (kartu is null) return;

        bool contohPakai = kartu.NomorLevel == 3;
        _kemajuan.Text = $"Kartu {_nomorKartu} dari {_sesi.JumlahKartu}  ·  {NamaLevel(kartu.NomorLevel)}";
        _bilah.Value = _nomorKartu - 1;
        _labelDepan.Text = contohPakai ? "SOAL (hitungan singkat atau soal cerita)" : "SISI DEPAN";
        _depan.Text = kartu.Depan;
        _petunjukDepan.Visible = contohPakai;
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
        IsiBelakang(kartu);

        _kartuDepan.Visible = false;
        _kartuBelakang.Visible = true;
        AturLebarBelakang();
        _panelNilai.Controls[0].Focus();
    }

    /// <summary>
    /// K3: hanya memanggil TampilBelakang() lewat tipe induk Butir, tanpa memeriksa jenis kartu.
    /// Tiap baris "Judul: isi" dari Logika dijadikan kotak, daftar langkah, atau baris jawaban sesuai WF2 dan WF3.
    /// </summary>
    private void IsiBelakang(Butir kartu)
    {
        KosongkanIsi(_kotakPenjelasan);
        KosongkanIsi(_daftarLangkah);
        _kotakPenjelasan.RowStyles.Clear();
        _kotakPenjelasan.RowCount = 0;
        _jawaban.Text = "";

        string penjelasan = kartu.TampilBelakang();
        var teksBiasa = new List<string>();

        foreach (string baris in penjelasan.Split(Environment.NewLine))
        {
            if (baris == kartu.Rumus || baris == $"Rumus: {kartu.Rumus}")
            {
                continue;
            }

            int titikDua = baris.IndexOf(": ", StringComparison.Ordinal);
            if (titikDua <= 0)
            {
                teksBiasa.Add(baris);
                continue;
            }

            string judul = baris[..titikDua];
            string isi = baris[(titikDua + 2)..];

            if (judul == "Langkah")
            {
                // Satu langkah per kalimat; "2.500" tidak terpotong karena titiknya harus diikuti spasi.
                foreach (string langkah in Regex.Split(isi, @"(?<=\.)\s+"))
                {
                    _daftarLangkah.Controls.Add(BuatLangkah(langkah));
                }
            }
            else if (judul == "Jawaban")
            {
                _jawaban.Text = isi;
            }
            else
            {
                _kotakPenjelasan.Controls.Add(BuatKotak(JudulKotak(judul), isi));
            }
        }

        // Level 1 hanya berisi rumus, jadi yang ditampilkan nama rumusnya.
        _tampilBelakang.Text = teksBiasa.Count > 0 ? string.Join(Environment.NewLine, teksBiasa) : kartu.NamaRumus;

        _kotakPenjelasan.Visible = _kotakPenjelasan.Controls.Count > 0;
        _labelLangkah.Visible = _daftarLangkah.Controls.Count > 0;
        _daftarLangkah.Visible = _daftarLangkah.Controls.Count > 0;
        _barisJawaban.Visible = _jawaban.Text.Length > 0;
    }

    private static string JudulKotak(string judul) => judul switch
    {
        "Arti simbol" => "Arti tiap huruf",
        "Alasan" => "Kenapa begitu?",
        "Alasan memilih rumus" => "Kenapa rumus ini?",
        _ => judul,
    };

    private static void KosongkanIsi(Control wadah)
    {
        while (wadah.Controls.Count > 0)
        {
            wadah.Controls[0].Dispose();
        }
    }

    private static TableLayoutPanel BuatKotak(string judul, string isi)
    {
        var kotak = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 12, 12),
            BackColor = Tema.PermukaanSorot,
        };
        kotak.Controls.Add(new Label
        {
            Text = judul,
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4),
        });
        kotak.Controls.Add(new Label
        {
            Text = isi,
            ForeColor = Tema.Aksen,
            AutoSize = true,
            Margin = Padding.Empty,
        });
        kotak.Paint += GambarGaris;
        return kotak;
    }

    private static Label BuatLangkah(string teks)
    {
        var langkah = new Label
        {
            Text = teks,
            AutoSize = true,
            BackColor = Tema.PermukaanSorot,
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 0, 0, 8),
        };
        langkah.Paint += GambarGaris;
        return langkah;
    }

    private static void GambarGaris(object? pengirim, PaintEventArgs e)
    {
        if (pengirim is not Control kontrol) return;

        using var garis = new Pen(Tema.Garis);
        e.Graphics.DrawRectangle(garis, 0, 0, kontrol.Width - 1, kontrol.Height - 1);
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
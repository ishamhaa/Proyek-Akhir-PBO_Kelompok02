using System.Drawing.Drawing2D;
using Logika;

namespace Aplikasi;

/// <summary>
/// Layar hasil setelah satu level selesai (WF4). Kiri: bintang, persen Ingat, rekor. Kanan: kartu yang
/// ditandai Lupa. Layar ini hanya menampilkan data dari FormUtama dan melapor lewat event, jadi tidak
/// tahu cara memulai sesi atau berpindah layar.
/// </summary>
public sealed class HasilView : UserControl
{
    public event EventHandler? BerandaDiminta;
    public event EventHandler? CaraPakaiDiminta;
    public event EventHandler? UlangiLupaDiminta;
    public event EventHandler? LanjutDiminta;

    /// <param name="hasil">Hasil sesi: jumlah kartu, jumlah Ingat, dan persen Ingat.</param>
    /// <param name="bintang">Bintang dari sesi ini (0 sampai 3).</param>
    /// <param name="persenSebelumnya">Persen terbaik di level ini sebelum sesi dimulai.</param>
    /// <param name="adaLevelBerikutnya">False pada level terakhir, tombol Lanjut disembunyikan.</param>
    /// <param name="levelBerikutnyaTerbuka">True bila level berikutnya sudah terbuka.</param>
    /// <param name="kartuLupa">Kartu yang dinilai Lupa pada sesi ini.</param>
    public HasilView(
        string namaTopik,
        int nomorLevel,
        SesiSelesaiEventArgs hasil,
        int bintang,
        int persenSebelumnya,
        bool adaLevelBerikutnya,
        bool levelBerikutnyaTerbuka,
        IReadOnlyList<Butir> kartuLupa)
    {
        ArgumentNullException.ThrowIfNull(hasil);
        ArgumentNullException.ThrowIfNull(kartuLupa);

        var utama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
        };
        utama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        utama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        utama.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
        utama.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        utama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        utama.Controls.Add(BuatHeader(namaTopik, nomorLevel), 0, 0);
        utama.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Tema.Garis }, 0, 1);
        utama.Controls.Add(BuatIsi(hasil, bintang, persenSebelumnya, levelBerikutnyaTerbuka, kartuLupa), 0, 2);
        utama.Controls.Add(BuatTombolBawah(adaLevelBerikutnya, levelBerikutnyaTerbuka, kartuLupa.Count > 0), 0, 3);

        Controls.Add(utama);
    }

    // ---------- header: Beranda, judul, Cara pakai ----------

    private Control BuatHeader(string namaTopik, int nomorLevel)
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(32, 16, 32, 16),
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var beranda = new Button
        {
            Text = "←  Beranda",
            AutoSize = true,
            MinimumSize = new Size(140, 44),
            Anchor = AnchorStyles.Left,
        };
        beranda.Click += (_, _) => BerandaDiminta?.Invoke(this, EventArgs.Empty);

        var judul = new Label
        {
            Text = $"{namaTopik}  ·  Level {nomorLevel} selesai",
            Font = Tema.FontSubjudul,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(16, 0, 16, 0),
        };

        var caraPakai = new Button
        {
            Text = "?  Cara Pakai",
            AutoSize = true,
            MinimumSize = new Size(140, 44),
            Anchor = AnchorStyles.Right,
        };
        caraPakai.Click += (_, _) => CaraPakaiDiminta?.Invoke(this, EventArgs.Empty);

        header.Controls.Add(beranda, 0, 0);
        header.Controls.Add(judul, 1, 0);
        header.Controls.Add(caraPakai, 2, 0);
        return header;
    }

    // ---------- isi: panel kiri (bintang) dan panel kanan (kartu Lupa) ----------

    private static Control BuatIsi(
        SesiSelesaiEventArgs hasil, int bintang, int persenSebelumnya,
        bool levelBerikutnyaTerbuka, IReadOnlyList<Butir> kartuLupa)
    {
        var isi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(32, 24, 32, 8),
        };
        isi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        isi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        isi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        isi.Controls.Add(BuatPanelBintang(hasil, bintang, persenSebelumnya, levelBerikutnyaTerbuka), 0, 0);
        isi.Controls.Add(BuatPanelKartuLupa(kartuLupa), 1, 0);
        return isi;
    }

    private static Control BuatPanelBintang(
        SesiSelesaiEventArgs hasil, int bintang, int persenSebelumnya, bool levelBerikutnyaTerbuka)
    {
        var kartu = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.PermukaanKartu,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 12, 0),
        };

        var isi = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.None,
        };

        var barisBintang = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 0, 12),
        };
        for (int i = 1; i <= 3; i++)
        {
            barisBintang.Controls.Add(BuatBintang(terisi: i <= bintang, nomor: i));
        }

        isi.Controls.Add(barisBintang);
        isi.Controls.Add(new Label
        {
            Text = $"{bintang} dari 3 bintang",
            Font = Tema.FontSubjudul,
            ForeColor = Tema.Aksen,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4),
        });
        isi.Controls.Add(new Label
        {
            Text = $"{hasil.PersenIngat}% Ingat",
            Font = Tema.FontJudul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4),
        });
        isi.Controls.Add(new Label
        {
            Text = "60% = 1 bintang  ·  80% = 2  ·  100% = 3",
            ForeColor = Tema.TeksSekunder,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
        });
        isi.Controls.Add(new Label
        {
            Text = TeksRekor(hasil.PersenIngat, persenSebelumnya),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        });

        if (levelBerikutnyaTerbuka)
        {
            isi.Controls.Add(new Label
            {
                Text = "Level berikutnya terbuka",
                ForeColor = Tema.Aksen,
                AutoSize = true,
            });
        }

        var tengah = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 1 };
        tengah.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tengah.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tengah.Controls.Add(isi, 0, 0);
        kartu.Controls.Add(tengah);
        return kartu;
    }

    private static string TeksRekor(int persenSekarang, int persenSebelumnya)
    {
        string sebelumnya = persenSebelumnya > 0 ? $"{persenSebelumnya}%" : "belum ada";
        return persenSekarang > persenSebelumnya
            ? $"Rekor sebelumnya: {sebelumnya}  ·  Rekor baru!"
            : $"Rekor sebelumnya: {sebelumnya}";
    }

    private static Control BuatPanelKartuLupa(IReadOnlyList<Butir> kartuLupa)
    {
        var kartu = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.PermukaanKartu,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(16),
            Margin = new Padding(12, 0, 0, 0),
        };

        var daftar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
        };

        void SesuaikanLebar()
        {
            foreach (Control baris in daftar.Controls)
            {
                baris.Width = Math.Max(0, daftar.ClientSize.Width - baris.Margin.Horizontal);
            }
        }

        if (kartuLupa.Count == 0)
        {
            daftar.Controls.Add(new Label
            {
                Text = "Tidak ada kartu yang lupa. Mantap!",
                ForeColor = Tema.TeksSekunder,
                AutoSize = true,
            });
        }

        foreach (var butir in kartuLupa)
        {
            daftar.Controls.Add(BuatBarisKartu(butir));
        }

        daftar.ClientSizeChanged += (_, _) => SesuaikanLebar();
        SesuaikanLebar();

        var judul = new Label
        {
            Text = "Kartu yang lupa",
            Font = Tema.FontSubjudul,
            Dock = DockStyle.Top,
            AutoSize = false,
            Height = 48,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        // Urutan Add: yang terakhir ditambahkan ditata lebih dulu oleh Dock, jadi daftar (Fill) di depan judul (Top).
        kartu.Controls.Add(daftar);
        kartu.Controls.Add(judul);
        return kartu;
    }

    private static Control BuatBarisKartu(Butir butir)
    {
        var baris = new TableLayoutPanel
        {
            Height = 64,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Tema.PermukaanSorot,
            Padding = new Padding(12, 6, 12, 6),
            Margin = new Padding(0, 0, 0, 8),
        };
        baris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        baris.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        baris.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        baris.Controls.Add(new Label
        {
            Text = butir.NamaRumus,
            Dock = DockStyle.Fill,
            AutoSize = false,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);

        var buka = new Button
        {
            Text = "Buka kartu",
            AutoSize = true,
            MinimumSize = new Size(0, 44),
            Anchor = AnchorStyles.Right,
        };
        buka.Click += (_, _) => MessageBox.Show(
            $"{butir.Depan}{Environment.NewLine}{Environment.NewLine}{butir.TampilBelakang()}",
            butir.NamaRumus,
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        baris.Controls.Add(buka, 1, 0);
        return baris;
    }

    // ---------- tombol bawah: Ulangi yang lupa, Lanjut ke level berikutnya ----------

    private Control BuatTombolBawah(bool adaLevelBerikutnya, bool levelBerikutnyaTerbuka, bool adaKartuLupa)
    {
        var tombol = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 8, 32, 24),
        };

        var ulangi = new Button
        {
            Text = "Ulangi yang lupa",
            AutoSize = true,
            MinimumSize = new Size(0, 48),
            Enabled = adaKartuLupa,
            Margin = new Padding(0, 0, 12, 0),
        };
        ulangi.Click += (_, _) => UlangiLupaDiminta?.Invoke(this, EventArgs.Empty);
        tombol.Controls.Add(ulangi);

        if (adaLevelBerikutnya)
        {
            var lanjut = new Button
            {
                Text = "Lanjut ke level berikutnya",
                AutoSize = true,
                MinimumSize = new Size(0, 48),
                Enabled = levelBerikutnyaTerbuka,
                Margin = new Padding(0),
            };
            if (levelBerikutnyaTerbuka)
            {
                lanjut.BackColor = Tema.Aksen;
                lanjut.ForeColor = Tema.TeksAksen;
                lanjut.FlatStyle = FlatStyle.Flat;
            }

            lanjut.Click += (_, _) => LanjutDiminta?.Invoke(this, EventArgs.Empty);
            tombol.Controls.Add(lanjut);
        }

        return tombol;
    }

    // ---------- bintang: PictureBox yang menggambar sendiri lewat event Paint ----------

    private static PictureBox BuatBintang(bool terisi, int nomor)
    {
        var kotak = new PictureBox
        {
            Size = new Size(64, 64),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Tema.PermukaanKartu,
            Margin = new Padding(0, 0, 8, 0),
            AccessibleName = terisi ? $"Bintang {nomor} terisi" : $"Bintang {nomor} kosong",
        };
        kotak.Paint += (_, e) => GambarBintang(e.Graphics, kotak.ClientSize, terisi);
        return kotak;
    }

    private static void GambarBintang(Graphics g, Size ukuran, bool terisi)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float pusatX = ukuran.Width / 2f;
        float pusatY = ukuran.Height / 2f + 2;
        float luar = Math.Min(ukuran.Width, ukuran.Height) * 0.40f;
        float dalam = luar * 0.42f;

        var titik = new PointF[10];
        for (int i = 0; i < titik.Length; i++)
        {
            float jari = i % 2 == 0 ? luar : dalam;
            double sudut = -Math.PI / 2 + i * Math.PI / 5;
            titik[i] = new PointF(
                pusatX + jari * (float)Math.Cos(sudut),
                pusatY + jari * (float)Math.Sin(sudut));
        }

        using var isi = new SolidBrush(terisi ? Tema.Aksen : Tema.PermukaanSorot);
        using var garis = new Pen(terisi ? Tema.Aksen : Tema.Garis, 2);
        g.FillPolygon(isi, titik);
        g.DrawPolygon(garis, titik);
    }
}
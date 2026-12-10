using Logika;

namespace Aplikasi;

public sealed class LevelView : UserControl
{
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

        var kembali = new Button
        {
            Text = "Kembali ke Beranda",
            AutoSize = true,
            MinimumSize = new Size(0, 44),
            Margin = new Padding(0, 0, 0, 16),
        };
        kembali.Click += (_, _) => BerandaDiminta?.Invoke(this, EventArgs.Empty);
        panel.Controls.Add(kembali);
        panel.Controls.Add(new Label
        {
            Text = topik.Nama,
            Font = Tema.FontJudul,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 16),
        });

        if (hasilTerakhir is not null)
        {
            panel.Controls.Add(new Label
            {
                Text = hasilTerakhir,
                ForeColor = Tema.Aksen,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 16),
            });
        }

        bool terbuka = true;
        foreach (var level in topik.DaftarLevel.OrderBy(level => level.Nomor))
        {
            int bintang = bintangLevel(level);
            string keterangan = terbuka
                ? $"{level.DaftarButir.Count} kartu · {bintang} dari 3 bintang"
                : $"Dapatkan 2 bintang di Level {level.Nomor - 1} untuk membukanya";

            var baris = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.PermukaanKartu,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 0, 12),
            };
            baris.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            baris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var pilih = new Button
            {
                Name = $"level{level.Nomor}",
                Text = $"Level {level.Nomor} · {NamaLevel(level.Nomor)}",
                AutoSize = true,
                MinimumSize = new Size(250, 44),
                Enabled = terbuka,
                AccessibleDescription = keterangan,
                Margin = new Padding(0, 0, 16, 0),
            };

            if (terbuka)
            {
                pilih.FlatStyle = FlatStyle.Flat;
                pilih.BackColor = Tema.Aksen;
                pilih.ForeColor = Tema.TeksAksen;
            }

            pilih.Click += (_, _) => LevelDipilih?.Invoke(this, level);
            baris.Controls.Add(pilih, 0, 0);
            baris.Controls.Add(new Label
            {
                Text = keterangan,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                ForeColor = Tema.TeksSekunder,
            }, 1, 0);
            panel.Controls.Add(baris);

            terbuka = terbuka && bintang >= 2;
        }

        Controls.Add(panel);
    }

    private static string NamaLevel(int nomor) => nomor switch
    {
        1 => "Rumus",
        2 => "Arti dan alasan",
        3 => "Contoh pakai",
        _ => "Latihan",
    };
}

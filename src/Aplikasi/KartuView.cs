using Logika;

namespace Aplikasi;

public class KartuView : UserControl
{
    private readonly SesiKartu _sesi;
    private readonly Label _kemajuan;
    private readonly Label _namaRumus;
    private readonly Label _depan;
    private readonly Label _belakang;
    private readonly Label _umpanBalik;
    private readonly Button _tombolBalik;
    private readonly FlowLayoutPanel _panelNilai;
    private readonly Button _tombolLanjut;

    private int _nomorKartu = 1;
    private SesiSelesaiEventArgs? _hasilAkhir;

    public event EventHandler<SesiSelesaiEventArgs>? SesiSelesai;

    public KartuView(SesiKartu sesi)
    {
        _sesi = sesi ?? throw new ArgumentNullException(nameof(sesi));

        _kemajuan = new Label { AutoSize = true, Location = new Point(24, 20) };

        _namaRumus = new Label
        {
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 60),
        };

        _depan = new Label
        {
            Font = new Font("Segoe UI", 18F),
            AutoSize = true,
            MaximumSize = new Size(1000, 0),
            Location = new Point(24, 110),
        };

        _belakang = new Label
        {
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            AutoSize = true,
            MaximumSize = new Size(1000, 0),
            Location = new Point(24, 220),
            Visible = false,
        };

        _umpanBalik = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(1000, 0),
            Location = new Point(24, 300),
            Visible = false,
        };

        _tombolBalik = new Button
        {
            Text = "Balik kartu",
            Size = new Size(220, 56),
            Location = new Point(24, 420),
        };
        _tombolBalik.Click += (_, _) => Balik();

        _panelNilai = new FlowLayoutPanel
        {
            Location = new Point(24, 420),
            Size = new Size(800, 70),
            Visible = false,
        };
        _panelNilai.Controls.Add(BuatTombolNilai("Lupa", TingkatIngat.Lupa));
        _panelNilai.Controls.Add(BuatTombolNilai("Ragu", TingkatIngat.Ragu));
        _panelNilai.Controls.Add(BuatTombolNilai("Ingat", TingkatIngat.Ingat));

        _tombolLanjut = new Button
        {
            Text = "Lanjut",
            Size = new Size(220, 56),
            Location = new Point(24, 500),
            Visible = false,
        };
        _tombolLanjut.Click += (_, _) => Lanjut();

        Controls.Add(_kemajuan);
        Controls.Add(_namaRumus);
        Controls.Add(_depan);
        Controls.Add(_belakang);
        Controls.Add(_umpanBalik);
        Controls.Add(_tombolBalik);
        Controls.Add(_panelNilai);
        Controls.Add(_tombolLanjut);

        // K6: tampilan berlangganan event yang dideklarasikan di proyek Logika
        _sesi.KartuDinilai += SaatKartuDinilai;
        _sesi.SesiSelesai += SaatSesiSelesai;

        TampilkanKartu();
    }

    private Button BuatTombolNilai(string teks, TingkatIngat tingkat)
    {
        var tombol = new Button
        {
            Text = teks,
            Size = new Size(180, 56),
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
        _namaRumus.Text = kartu.NamaRumus;
        _depan.Text = kartu.Depan;

        _belakang.Visible = false;
        _umpanBalik.Visible = false;
        _panelNilai.Visible = false;
        _tombolLanjut.Visible = false;
        _tombolBalik.Visible = true;
    }

    private void Balik()
    {
        var kartu = _sesi.KartuSaatIni;
        if (kartu is null) return;

        _sesi.Balik();

        _belakang.Text = kartu.TampilBelakang();
        _belakang.Visible = true;
        _tombolBalik.Visible = false;
        _panelNilai.Visible = true;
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
        _umpanBalik.Text = e.Kartu.UmpanBalik(e.Tingkat);
        _umpanBalik.Visible = true;
        _panelNilai.Visible = false;
        _tombolLanjut.Visible = true;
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
namespace Logika;

public class KartuDinilaiEventArgs : EventArgs
{
    public Butir Kartu { get; }
    public TingkatIngat Tingkat { get; }

    public KartuDinilaiEventArgs(Butir kartu, TingkatIngat tingkat)
    {
        Kartu = kartu;
        Tingkat = tingkat;
    }
}

public class SesiSelesaiEventArgs : EventArgs
{
    /// <summary>Pengenal sesi, mis. satu level pada satu topik.</summary>
    public string Kunci { get; }
    public int JumlahKartu { get; }
    public int JumlahIngat { get; }

    public int PersenIngat => JumlahKartu == 0 ? 0 : JumlahIngat * 100 / JumlahKartu;

    public SesiSelesaiEventArgs(string kunci, int jumlahKartu, int jumlahIngat)
    {
        Kunci = kunci;
        JumlahKartu = jumlahKartu;
        JumlahIngat = jumlahIngat;
    }
}

/// <summary>
/// Satu putaran belajar: kartu ditampilkan satu per satu, dibalik, lalu dinilai. Kelas ini hanya mengenal
/// tipe induk <see cref="Butir"/>, sehingga semua jenis kartu diperlakukan sama (polimorfisme).
/// Pihak lain (tampilan, jadwal ulang, penyimpanan) mengikuti lewat event.
/// </summary>
public class SesiKartu
{
    private readonly List<Butir> kartu;
    private int urutan;
    private int jumlahIngat;

    public string Kunci { get; }
    public int JumlahKartu => kartu.Count;
    public bool Selesai => urutan >= kartu.Count;

    /// <summary>Kartu yang sedang ditampilkan, atau null bila sesi sudah selesai.</summary>
    public Butir? KartuSaatIni => Selesai ? null : kartu[urutan];

    public event EventHandler<KartuDinilaiEventArgs>? KartuDinilai;
    public event EventHandler<SesiSelesaiEventArgs>? SesiSelesai;

    public SesiKartu(string kunci, IEnumerable<Butir> daftarKartu)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kunci);
        ArgumentNullException.ThrowIfNull(daftarKartu);

        kartu = daftarKartu.ToList();
        if (kartu.Count == 0 || kartu.Contains(null!))
        {
            throw new ArgumentException("Sesi harus berisi minimal satu kartu, tanpa elemen kosong.", nameof(daftarKartu));
        }

        foreach (var k in kartu)
        {
            k.Tutup(); // sesi yang ditinggalkan sebelumnya bisa meninggalkan kartu dalam keadaan terbalik
        }

        Kunci = kunci;
    }

    public void Balik()
    {
        var saatIni = KartuSaatIni ?? throw new InvalidOperationException("Sesi sudah selesai.");
        saatIni.Balik();
    }

    public void Nilai(TingkatIngat tingkat)
    {
        var saatIni = KartuSaatIni ?? throw new InvalidOperationException("Sesi sudah selesai.");
        saatIni.Nilai(tingkat); // melempar PenilaianTidakValidException bila belum dibalik
        if (tingkat == TingkatIngat.Ingat)
        {
            jumlahIngat++;
        }

        urutan++;
        KartuDinilai?.Invoke(this, new KartuDinilaiEventArgs(saatIni, tingkat));

        if (Selesai)
        {
            SesiSelesai?.Invoke(this, new SesiSelesaiEventArgs(Kunci, JumlahKartu, jumlahIngat));
        }
    }
}

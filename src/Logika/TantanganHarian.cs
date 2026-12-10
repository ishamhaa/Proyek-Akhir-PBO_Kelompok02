namespace Logika;

/// <summary>
/// Tantangan harian: 10 kartu acak dari topik yang sudah pernah dipelajari. Acaknya memakai
/// <see cref="Random"/> dengan seed tanggal dari <see cref="IJam"/>, jadi kartunya sama sepanjang hari dan
/// berganti besok. Kelas ini hanya memilih kartu dan membuat <see cref="SesiKartu"/>; penilaian dan jadwal
/// ulang tetap dikerjakan SesiKartu beserta pemantaunya.
/// </summary>
public class TantanganHarian
{
    public const int JumlahKartu = 10;

    private readonly BankKartu bank;
    private readonly PengelolaPengulangan pengulangan;
    private readonly IJam jam;

    public TantanganHarian(BankKartu bank, PengelolaPengulangan pengulangan, IJam jam)
    {
        ArgumentNullException.ThrowIfNull(bank);
        ArgumentNullException.ThrowIfNull(pengulangan);
        ArgumentNullException.ThrowIfNull(jam);

        this.bank = bank;
        this.pengulangan = pengulangan;
        this.jam = jam;
    }

    /// <summary>Kunci sesi hari ini, dipakai ProgresPemain untuk menyimpan persen terbaik.</summary>
    public string Kunci => $"tantangan-harian.{jam.HariIni.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)}";

    /// <summary>False bila belum ada kartu yang pernah dinilai, jadi belum ada topik yang dipelajari.</summary>
    public bool BisaDimulai => KartuHariIni().Count > 0;

    /// <summary>
    /// Sampai <see cref="JumlahKartu"/> kartu untuk hari ini. Kumpulan kartunya diurutkan berdasarkan Id lebih dulu
    /// supaya hasil acaknya hanya ditentukan oleh seed tanggal, bukan oleh urutan penyusunan bank kartu.
    /// </summary>
    public IReadOnlyList<Butir> KartuHariIni()
    {
        var kumpulan = KartuTopikDipelajari().OrderBy(k => k.Id, StringComparer.Ordinal).ToList();
        var acak = new Random(jam.HariIni.DayNumber);

        // Fisher-Yates: tukar tiap posisi dengan posisi acak di depannya.
        for (int i = kumpulan.Count - 1; i > 0; i--)
        {
            int j = acak.Next(i + 1);
            (kumpulan[i], kumpulan[j]) = (kumpulan[j], kumpulan[i]);
        }

        return kumpulan.Take(JumlahKartu).ToList();
    }

    /// <summary>Membuat sesi untuk hari ini. Melempar <see cref="InvalidOperationException"/> bila belum bisa dimulai.</summary>
    public SesiKartu BuatSesi()
    {
        var kartu = KartuHariIni();
        if (kartu.Count == 0)
        {
            throw new InvalidOperationException("Belum ada topik yang dipelajari, jadi tantangan harian belum bisa dimulai.");
        }

        return new SesiKartu(Kunci, kartu);
    }

    /// <summary>Semua kartu dari topik yang minimal satu kartunya sudah pernah dinilai (ada di jadwal).</summary>
    private List<Butir> KartuTopikDipelajari()
    {
        var sudahDinilai = pengulangan.Jadwal.Keys.ToHashSet();

        return bank.DaftarDek
            .SelectMany(dek => dek.DaftarTopik)
            .Select(topik => topik.DaftarLevel.SelectMany(level => level.DaftarButir).ToList())
            .Where(kartuTopik => kartuTopik.Any(kartu => sudahDinilai.Contains(kartu.Id)))
            .SelectMany(kartuTopik => kartuTopik)
            .ToList();
    }
}
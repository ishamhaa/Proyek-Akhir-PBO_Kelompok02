namespace Logika;

/// <summary>
/// Mengatur kapan tiap kartu muncul lagi. Mendengarkan <see cref="SesiKartu.KartuDinilai"/> lalu
/// memperbarui <see cref="JadwalKartu"/> kartu itu. Tanggal datang dari <see cref="IJam"/>.
/// </summary>
public class PengelolaPengulangan
{
    private readonly IJam jam;
    private readonly Dictionary<string, Butir> semuaKartu;
    private readonly Dictionary<string, JadwalKartu> jadwal = new();

    /// <summary>Jadwal semua kartu yang pernah dinilai, dengan Id kartu sebagai kunci.</summary>
    public IReadOnlyDictionary<string, JadwalKartu> Jadwal => jadwal;

    internal IJam Jam => jam;

    public PengelolaPengulangan(IJam jam, IEnumerable<Butir> semuaKartu)
    {
        ArgumentNullException.ThrowIfNull(jam);
        ArgumentNullException.ThrowIfNull(semuaKartu);

        var daftar = semuaKartu.ToList();
        if (daftar.Contains(null!))
        {
            throw new ArgumentException("Daftar kartu tidak boleh berisi elemen kosong.", nameof(semuaKartu));
        }

        this.jam = jam;
        this.semuaKartu = daftar.ToDictionary(k => k.Id);
    }

    public void Pantau(SesiKartu sesi)
    {
        ArgumentNullException.ThrowIfNull(sesi);
        sesi.KartuDinilai += (_, e) => Catat(e.Kartu, e.Tingkat);
    }

    public void Catat(Butir kartu, TingkatIngat tingkat)
    {
        ArgumentNullException.ThrowIfNull(kartu);
        if (!Enum.IsDefined(tingkat))
        {
            throw new PenilaianTidakValidException("Tingkat ingatan tidak valid.");
        }

        var hariIni = jam.HariIni;

        if (!jadwal.TryGetValue(kartu.Id, out var j))
        {
            j = new JadwalKartu(hariIni);
            jadwal[kartu.Id] = j;
        }

        j.Terapkan(tingkat, hariIni);
    }

    /// <summary>
    /// Memulihkan jadwal dari penyimpanan. Jadwal kartu yang tidak ada di daftar kartu tetap disimpan
    /// (supaya tidak terhapus dari berkas) tetapi tidak muncul di <see cref="KartuHariIni"/>.
    /// </summary>
    public void Pulihkan(IEnumerable<KeyValuePair<string, JadwalKartu>> tersimpan)
    {
        ArgumentNullException.ThrowIfNull(tersimpan);
        jadwal.Clear();
        foreach (var (id, j) in tersimpan)
        {
            jadwal[id] = j;
        }
    }

    public int JumlahJatuhTempo() => KartuHariIni().Count;

    /// <summary>Kartu yang sudah pernah dinilai dan waktunya diulang hari ini atau sebelumnya.</summary>
    public IReadOnlyList<Butir> KartuHariIni()
    {
        var hariIni = jam.HariIni;
        return jadwal
            .Where(p => p.Value.JatuhTempoPada(hariIni))
            .Where(p => semuaKartu.ContainsKey(p.Key))
            .Select(p => semuaKartu[p.Key])
            .ToList();
    }
}

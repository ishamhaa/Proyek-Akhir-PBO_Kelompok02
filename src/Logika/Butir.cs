namespace Logika;

public abstract class Butir
{
    public string Id { get; }
    public string Depan { get; }
    public string NamaRumus { get; }
    public string Rumus { get; }
    public int NomorLevel { get; }

    public bool SudahDibalik { get; private set; }
    public TingkatIngat? PenilaianTerakhir { get; private set; }

    protected Butir(
        string id,
        string depan,
        string namaRumus,
        string rumus,
        int nomorLevel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(depan);
        ArgumentException.ThrowIfNullOrWhiteSpace(namaRumus);
        ArgumentException.ThrowIfNullOrWhiteSpace(rumus);

        if (nomorLevel < 1 || nomorLevel > 3)
        {
            throw new ArgumentOutOfRangeException(
                nameof(nomorLevel),
                "Nomor level harus antara 1 sampai 3.");
        }

        Id = id;
        Depan = depan;
        NamaRumus = namaRumus;
        Rumus = rumus;
        NomorLevel = nomorLevel;
        SudahDibalik = false;
    }

    public void Balik()
    {
        SudahDibalik = true;
    }

    public void Nilai(TingkatIngat tingkatIngat)
    {
        if (!SudahDibalik)
        {
            throw new PenilaianTidakValidException(
                "Kartu harus dibalik sebelum dinilai.");
        }

        if (!Enum.IsDefined(tingkatIngat))
        {
            throw new PenilaianTidakValidException(
                "Tingkat ingatan tidak valid.");
        }

        PenilaianTerakhir = tingkatIngat;
        Tutup(); // kartu dipakai lagi di sesi berikutnya, mulai dari sisi depan
    }

    /// <summary>Mengembalikan kartu ke sisi depan. Dipanggil saat kartu dinilai dan saat sesi baru dimulai.</summary>
    internal void Tutup() => SudahDibalik = false;

    public virtual string UmpanBalik(TingkatIngat tingkatIngat)
    {
        if (!Enum.IsDefined(tingkatIngat))
        {
            throw new PenilaianTidakValidException(
                "Tingkat ingatan tidak valid.");
        }

        return tingkatIngat switch
        {
            TingkatIngat.Lupa =>
                "Tidak apa-apa! Pelajari kembali rumus ini.",

            TingkatIngat.Ragu =>
                "Hampir bisa! Coba perhatikan kembali penjelasannya.",

            TingkatIngat.Ingat =>
                "Bagus! Kamu sudah mengingat rumus ini.",

            _ => throw new PenilaianTidakValidException(
                "Tingkat ingatan tidak valid.")
        };
    }

    public abstract string TampilBelakang();

    public override string ToString()
    {
        return $"{NamaRumus} (Level {NomorLevel})";
    }
}
namespace Logika;

public class Dek
{
    private readonly List<Topik> daftarTopik = new();

    public int Kelas { get; }
    public IReadOnlyList<Topik> DaftarTopik => daftarTopik.AsReadOnly();

    public Dek(int kelas)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kelas);
        Kelas = kelas;
    }

    public void TambahTopik(Topik topik)
    {
        ArgumentNullException.ThrowIfNull(topik);
        daftarTopik.Add(topik);
    }
}
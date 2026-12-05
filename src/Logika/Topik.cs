namespace Logika;

public class Topik
{
    private readonly List<Level> daftarLevel = new();

    public string Kode { get; }
    public string Nama { get; }
    public IReadOnlyList<Level> DaftarLevel => daftarLevel.AsReadOnly();

    public Topik(string kode, string nama)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kode);
        ArgumentException.ThrowIfNullOrWhiteSpace(nama);

        Kode = kode;
        Nama = nama;
    }

    public void TambahLevel(Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        daftarLevel.Add(level);
    }
}
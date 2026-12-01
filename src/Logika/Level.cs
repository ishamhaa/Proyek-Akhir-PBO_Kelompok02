namespace Logika;

public class Level
{
    private readonly List<Butir> daftarButir = new();

    public int Nomor { get; }
    public IReadOnlyList<Butir> DaftarButir => daftarButir.AsReadOnly();

    public Level(int nomor)
    {
        if (nomor < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(nomor), "Nomor level harus dimulai dari 1.");
        }

        Nomor = nomor;
    }

    public void TambahButir(Butir butir)
    {
        ArgumentNullException.ThrowIfNull(butir);
        daftarButir.Add(butir);
    }

    public int Bintang(int persenIngat)
    {
        if (persenIngat < 0 || persenIngat > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(persenIngat),
                "Persentase ingatan harus antara 0 sampai 100.");
        }

        if (persenIngat == 100)
        {
            return 3;
        }

        if (persenIngat >= 80)
        {
            return 2;
        }

        if (persenIngat >= 60)
        {
            return 1;
        }
        return 0;
    }
}
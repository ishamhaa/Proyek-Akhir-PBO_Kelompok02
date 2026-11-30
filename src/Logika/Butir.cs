namespace Logika;

public abstract class Butir
{
    public string Id { get; }
    public string Depan { get; }
    public string NamaRumus { get; }
    public string Rumus { get; }
    public int NomorLevel { get; }

    public bool SudahDibalik { get; private set; }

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

    public abstract string TampilBelakang();

    public override string ToString()
    {
        return $"{NamaRumus} (Level {NomorLevel})";
    }
}

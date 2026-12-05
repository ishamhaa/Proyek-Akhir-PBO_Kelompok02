namespace Logika;

public class BankKartu
{
    public IReadOnlyList<Dek> DaftarDek { get; }

    public BankKartu()
    {
        DaftarDek = Array.AsReadOnly(new[] { new Dek(5), new Dek(9) });
    }

    public Dek? CariDek(int kelas)
    {
        return DaftarDek.FirstOrDefault(dek => dek.Kelas == kelas);
    }
}
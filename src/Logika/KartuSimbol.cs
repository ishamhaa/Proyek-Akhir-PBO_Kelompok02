namespace Logika;

public sealed class KartuSimbol : Butir
{
    public string ArtiSimbol { get; }
    public string Alasan { get; }

    public KartuSimbol(
        string id,
        string depan,
        string namaRumus,
        string rumus,
        string artiSimbol,
        string alasan)
        : base(id, depan, namaRumus, rumus, nomorLevel: 2)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(artiSimbol);
        ArgumentException.ThrowIfNullOrWhiteSpace(alasan);

        ArtiSimbol = artiSimbol;
        Alasan = alasan;
    }

    public override string TampilBelakang()
    {
        return string.Join(
            Environment.NewLine,
            Rumus,
            $"Arti simbol: {ArtiSimbol}",
            $"Alasan: {Alasan}");
    }

    public override string UmpanBalik(TingkatIngat tingkatIngat)
    {
        return $"{base.UmpanBalik(tingkatIngat)} {Alasan}";
    }
}
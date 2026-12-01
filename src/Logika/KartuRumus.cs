namespace Logika;

public sealed class KartuRumus : Butir
{
    public string Petunjuk { get; }

    public KartuRumus(string id, string depan, string namaRumus, string rumus)
        : this(id, depan, namaRumus, rumus, petunjuk: "")
    {
    }

    public KartuRumus(string id, string depan, string namaRumus, string rumus, string petunjuk)
        : base(id, depan, namaRumus, rumus, nomorLevel: 1)
    {
        Petunjuk = petunjuk;
    }

    public override string TampilBelakang() => Rumus;

    public override string UmpanBalik(TingkatIngat tingkatIngat)
    {
        string pesan = base.UmpanBalik(tingkatIngat);

        if (tingkatIngat == TingkatIngat.Ingat || string.IsNullOrWhiteSpace(Petunjuk))
        {
            return pesan;
        }

        return $"{pesan} {Petunjuk}";
    }
}
namespace Logika;

public sealed class KartuContoh : Butir
{
    public string Diketahui { get; }
    public string AlasanRumus { get; }
    public string Langkah { get; }
    public string Jawaban { get; }

    public KartuContoh(
        string id,
        string depan,
        string namaRumus,
        string rumus,
        string diketahui,
        string alasanRumus,
        string langkah,
        string jawaban)
        : base(id, depan, namaRumus, rumus, nomorLevel: 3)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(diketahui);
        ArgumentException.ThrowIfNullOrWhiteSpace(alasanRumus);
        ArgumentException.ThrowIfNullOrWhiteSpace(langkah);
        ArgumentException.ThrowIfNullOrWhiteSpace(jawaban);

        Diketahui = diketahui;
        AlasanRumus = alasanRumus;
        Langkah = langkah;
        Jawaban = jawaban;
    }

    public override string TampilBelakang()
    {
        return string.Join(
            Environment.NewLine,
            $"Diketahui: {Diketahui}",
            $"Rumus: {Rumus}",
            $"Alasan memilih rumus: {AlasanRumus}",
            $"Langkah: {Langkah}",
            $"Jawaban: {Jawaban}");
    }

    public override string UmpanBalik(TingkatIngat tingkatIngat)
    {
        return $"{base.UmpanBalik(tingkatIngat)} {AlasanRumus}";
    }
}
namespace Logika;

/// <summary>Satu baris di <see cref="PapanPeringkat"/>: nama samaran, hari beruntun, dan posisinya.</summary>
public class EntriPeringkat
{
    public string Nama { get; }
    public int HariBeruntun { get; }

    /// <summary>True untuk baris milik pemain, false untuk rival acak.</summary>
    public bool Pemain { get; }

    /// <summary>Posisi di papan, mulai dari 1. Diisi oleh <see cref="PapanPeringkat"/> setelah diurutkan.</summary>
    public int Peringkat { get; internal set; }

    public EntriPeringkat(string nama, int hariBeruntun, bool pemain)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nama);
        ArgumentOutOfRangeException.ThrowIfNegative(hariBeruntun);

        Nama = nama;
        HariBeruntun = hariBeruntun;
        Pemain = pemain;
    }
}
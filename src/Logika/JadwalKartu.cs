namespace Logika;

/// <summary>
/// Jadwal ulang satu kartu dengan sistem Leitner. Kotak 1 sampai 5 menunjukkan seberapa kuat ingatan;
/// jatuh tempo menunjukkan kapan kartu muncul lagi.
/// Lupa: kotak 1, muncul hari ini. Ragu: kotak tetap, besok. Ingat: kotak naik satu, 3 hari lagi.
/// </summary>
public class JadwalKartu
{
    public const int KotakTerendah = 1;
    public const int KotakTertinggi = 5;

    public int Kotak { get; private set; }
    public DateOnly JatuhTempo { get; private set; }

    public JadwalKartu(int kotak, DateOnly jatuhTempo)
    {
        if (kotak < KotakTerendah || kotak > KotakTertinggi)
        {
            throw new ArgumentOutOfRangeException(
                nameof(kotak), $"Kotak harus antara {KotakTerendah} sampai {KotakTertinggi}.");
        }

        Kotak = kotak;
        JatuhTempo = jatuhTempo;
    }

    /// <summary>Jadwal kartu yang baru pertama kali dilihat: kotak 1, jatuh tempo hari ini.</summary>
    public JadwalKartu(DateOnly hariIni) : this(KotakTerendah, hariIni)
    {
    }

    // Tanggal tidak melewati DateOnly.MaxValue, supaya penilaian tidak gagal di tengah jalan.
    private static DateOnly TambahHari(DateOnly hari, int jumlah) =>
        DateOnly.MaxValue.DayNumber - hari.DayNumber < jumlah ? DateOnly.MaxValue : hari.AddDays(jumlah);

    public bool JatuhTempoPada(DateOnly hari) => JatuhTempo <= hari;

    public void Terapkan(TingkatIngat tingkat, DateOnly hariIni)
    {
        switch (tingkat)
        {
            case TingkatIngat.Lupa:
                Kotak = KotakTerendah;
                JatuhTempo = hariIni;
                break;
            case TingkatIngat.Ragu:
                JatuhTempo = TambahHari(hariIni, 1);
                break;
            case TingkatIngat.Ingat:
                Kotak = Math.Min(Kotak + 1, KotakTertinggi);
                JatuhTempo = TambahHari(hariIni, 3);
                break;
            default:
                throw new PenilaianTidakValidException("Tingkat ingatan tidak valid.");
        }
    }
}

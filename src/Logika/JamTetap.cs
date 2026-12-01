namespace Logika;

/// <summary>Jam dengan tanggal yang diatur sendiri. Dipakai untuk uji dan percobaan.</summary>
public class JamTetap : IJam
{
    public DateOnly HariIni { get; private set; }

    public JamTetap(DateOnly hariIni) => HariIni = hariIni;

    public void Majukan(int hari) => HariIni = HariIni.AddDays(hari);
}

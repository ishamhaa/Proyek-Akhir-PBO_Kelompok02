using Logika;

namespace Aplikasi.Services;

/// <summary>IJam yang membaca tanggal dari komputer pengguna.</summary>
public class JamSistem : IJam
{
    public DateOnly HariIni => DateOnly.FromDateTime(DateTime.Today);
}

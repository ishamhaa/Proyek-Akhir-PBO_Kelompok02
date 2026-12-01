namespace Logika;

/// <summary>
/// Sumber tanggal untuk Logika. Logika tidak membaca jam komputer secara langsung supaya mudah diuji
/// dan tetap logika murni. Implementasi: <see cref="JamTetap"/> (Logika) dan JamSistem (Aplikasi).
/// </summary>
public interface IJam
{
    DateOnly HariIni { get; }
}

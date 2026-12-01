namespace Logika;

/// <summary>
/// Pembungkus satu rangkaian perubahan progres. Perubahan di dalam blok <c>using</c> disimpan satu kali
/// saat blok berakhir (Dispose), termasuk bila terjadi exception di tengah.
/// </summary>
public class TransaksiProgres : IDisposable
{
    private readonly Action simpan;
    private bool selesai;

    internal TransaksiProgres(Action simpan) => this.simpan = simpan;

    public void Dispose()
    {
        if (selesai)
        {
            return;
        }

        selesai = true;
        simpan();
    }
}

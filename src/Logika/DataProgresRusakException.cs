namespace Logika;

/// <summary>Dilempar saat data progres tersimpan tidak bisa dibaca (berkas rusak atau diubah manual).</summary>
public class DataProgresRusakException : Exception
{
    public DataProgresRusakException(string pesan, Exception? penyebab = null)
        : base(pesan, penyebab)
    {
    }
}

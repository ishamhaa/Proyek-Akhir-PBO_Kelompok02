namespace Logika;
public class PenilaianTidakValidException : Exception
{
    public PenilaianTidakValidException(string pesan)
        : base(pesan)
    {
    }
}

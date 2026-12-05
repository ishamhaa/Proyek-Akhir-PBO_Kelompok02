using Logika;

namespace Aplikasi;

public static class IsiKartu
{
    public static IReadOnlyList<Butir> Topik(string kode) => kode switch
    {
        "lingkaran" => Lingkaran(),
        _ => Array.Empty<Butir>(),
    };

    private static List<Butir> Lingkaran() => new()
    {
        new KartuRumus("lkr-1", "Bagaimana cara menghitung keliling lingkaran?",
            "Keliling lingkaran", "K = 2 × π × r  atau  K = π × d",
            "Kalau yang diketahui diameter, pakai K = π × d."),

        new KartuRumus("lkr-2", "Bagaimana cara menghitung luas lingkaran?",
            "Luas lingkaran", "L = π × r²",
            "Jari-jari dikuadratkan dulu, baru dikalikan π."),

        new KartuRumus("lkr-3", "Apa hubungan diameter dengan jari-jari?",
            "Diameter", "d = 2 × r",
            "Diameter selalu dua kali jari-jari."),

        new KartuRumus("lkr-4", "Bagaimana cara menghitung panjang busur lingkaran?",
            "Panjang busur", "Busur = (α / 360°) × 2 × π × r",
            "Bandingkan sudut pusatnya dengan 360°."),

        new KartuRumus("lkr-5", "Bagaimana cara menghitung luas juring?",
            "Luas juring", "Juring = (α / 360°) × π × r²",
            "Polanya sama seperti busur, tapi memakai luas."),

        new KartuRumus("lkr-6", "Apa hubungan sudut pusat dengan sudut keliling "
            + "yang menghadap busur yang sama?",
            "Sudut pusat dan sudut keliling", "Sudut pusat = 2 × sudut keliling",
            "Sudut pusat selalu dua kali lipat sudut kelilingnya."),
    };
}
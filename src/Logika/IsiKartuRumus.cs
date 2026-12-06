namespace Logika;

public static class IsiKartuRumus
{
    public static IReadOnlyList<Butir> KelilingKelas5() => new KartuRumus[]
    {
        new("k5-keliling-segitiga-l1",
            "Bagaimana cara menghitung keliling segitiga?",
            "Keliling segitiga",
            "K = a + b + c",
            "Jumlahkan panjang ketiga sisinya."),

        new("k5-keliling-persegi-panjang-l1",
            "Apa rumus keliling persegi panjang jika panjang dan lebarnya diketahui?",
            "Keliling persegi panjang",
            "K = 2 × (p + l)",
            "Persegi panjang punya dua sisi sepanjang p dan dua sisi sepanjang l."),
    };

    public static IReadOnlyList<Butir> LuasKelas5() => new KartuRumus[]
    {
        new("k5-luas-persegi-panjang-l1",
            "Bagaimana cara menghitung luas persegi panjang?",
            "Luas persegi panjang",
            "L = p × l",
            "Bayangkan daerahnya diisi petak persegi yang tersusun dalam baris dan kolom."),

        new("k5-luas-segitiga-l1",
            "Apa rumus luas segitiga jika alas dan tingginya diketahui?",
            "Luas segitiga",
            "L = ½ × a × t",
            "Dua segitiga yang sama dapat disusun menjadi jajargenjang."),

        new("k5-luas-jajargenjang-l1",
            "Bagaimana cara menghitung luas jajargenjang?",
            "Luas jajargenjang",
            "L = a × t",
            "Gunakan tinggi yang tegak lurus terhadap alas."),

        new("k5-luas-trapesium-l1",
            "Bagaimana mencari luas trapesium dari dua sisi sejajar dan tingginya?",
            "Luas trapesium",
            "L = ½ × (a + b) × t",
            "Jumlahkan dulu panjang kedua sisi sejajar."),
    };

    public static IReadOnlyList<Butir> PeluangKelas9() => new KartuRumus[]
    {
        new("k9-peluang-teoretis-l1",
            "Jika semua hasil sama mungkin terjadi, apa rumus peluang kejadian A?",
            "Peluang teoretis",
            "P(A) = n(A) / n(S)",
            "Bandingkan banyak hasil yang termasuk kejadian A dengan banyak seluruh hasil yang mungkin."),

        new("k9-peluang-empiris-l1",
            "Kejadian A muncul f kali dalam N percobaan. Apa rumus frekuensi relatifnya?",
            "Peluang empiris",
            "FR = f / N",
            "Bandingkan jumlah kemunculan yang tercatat dengan jumlah seluruh percobaan."),

        new("k9-frekuensi-harapan-l1",
            "Peluang kejadian A adalah P(A). Apa rumus frekuensi harapan jika ada N percobaan?",
            "Frekuensi harapan",
            "FH = P(A) × N",
            "Kalikan peluang teoretis dengan banyaknya percobaan."),
    };
}

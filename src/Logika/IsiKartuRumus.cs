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

        new("k5-keliling-setengah-lingkaran-l1",
            "Apa rumus panjang seluruh tepi setengah lingkaran jika diameternya diketahui?",
            "Keliling setengah lingkaran",
            "K = (π × d ÷ 2) + d",
            "Hitung panjang busur, lalu tambahkan sisi lurusnya."),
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

        new("k5-luas-belah-ketupat-l1",
            "Bagaimana menghitung luas belah ketupat jika dua diagonalnya diketahui?",
            "Luas belah ketupat",
            "L = ½ × d₁ × d₂",
            "Kalikan panjang kedua diagonal, lalu bagi dua."),
    };

    public static IReadOnlyList<Butir> SudutKelas5() => new KartuRumus[]
    {
        new("k5-sudut-segitiga-l1",
            "Berapa jumlah tiga sudut dalam segitiga?",
            "Jumlah sudut dalam segitiga",
            "∠A + ∠B + ∠C = 180°",
            "Ketiga sudut dapat disusun menjadi satu sudut lurus."),

        new("k5-sudut-segi-empat-l1",
            "Berapa jumlah empat sudut dalam segi empat?",
            "Jumlah sudut dalam segi empat",
            "∠A + ∠B + ∠C + ∠D = 360°",
            "Bagi segi empat menjadi dua segitiga dengan sebuah diagonal."),
    };

    public static IReadOnlyList<Butir> VolumeKelas5() => new KartuRumus[]
    {
        new("k5-volume-konversi-liter-l1",
            "Bagaimana mengubah volume dari sentimeter kubik ke liter?",
            "Konversi volume ke liter",
            "V (L) = V (cm³) ÷ 1.000",
            "Satu liter sama dengan 1.000 sentimeter kubik."),

        new("k5-volume-benda-tak-beraturan-l1",
            "Bagaimana menentukan volume batu dari dua bacaan gelas ukur?",
            "Volume benda tak beraturan",
            "V = V₁ − V₀",
            "Kurangi bacaan saat batu terendam penuh dengan bacaan sebelum batu dimasukkan."),
    };

    public static IReadOnlyList<Butir> RataRataKepadatanKelas5() => new KartuRumus[]
    {
        new("k5-rata-rata-l1",
            "Apa rumus rata-rata dari beberapa nilai?",
            "Rata-rata",
            "Rata-rata = jumlah nilai ÷ banyak data",
            "Jumlahkan semua nilai, lalu bagi dengan banyaknya nilai."),

        new("k5-kepadatan-penduduk-l1",
            "Bagaimana menghitung kepadatan penduduk suatu wilayah?",
            "Kepadatan penduduk",
            "Kepadatan = jumlah penduduk ÷ luas wilayah",
            "Bagilah jumlah penduduk dengan luas wilayah."),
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

        new("k9-peluang-komplemen-l1",
            "Jika peluang kejadian A diketahui, bagaimana menghitung peluang A tidak terjadi?",
            "Peluang komplemen",
            "P(Aᶜ) = 1 − P(A)",
            "Peluang A dan peluang komplemennya berjumlah 1."),
    };
}

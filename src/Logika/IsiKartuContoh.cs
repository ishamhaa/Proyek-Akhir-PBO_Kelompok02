namespace Logika;

public static class IsiKartuContoh
{
    public static IReadOnlyList<Butir> KelilingKelas5() => new KartuContoh[]
    {
        new("k5-keliling-segitiga-l3",
            "Hiasan kertas berbentuk segitiga memiliki sisi 5 cm, 6 cm, dan 7 cm. Berapa kelilingnya?",
            "Keliling segitiga",
            "K = a + b + c",
            "a = 5 cm, b = 6 cm, dan c = 7 cm.",
            "Keliling adalah jumlah panjang ketiga sisi.",
            "K = 5 + 6 + 7 = 18 cm.",
            "18 cm"),

        new("k5-keliling-persegi-panjang-l3",
            "Kebun berbentuk persegi panjang memiliki panjang 12 m dan lebar 8 m. Berapa panjang pagar untuk mengelilingi seluruh kebun?",
            "Keliling persegi panjang",
            "K = 2 × (p + l)",
            "p = 12 m dan l = 8 m.",
            "Pagar melewati dua sisi panjang dan dua sisi lebar.",
            "K = 2 × (12 + 8) = 2 × 20 = 40 m.",
            "40 m"),
    };

    public static IReadOnlyList<Butir> LuasKelas5() => new KartuContoh[]
    {
        new("k5-luas-persegi-panjang-l3",
            "Kartu nama berbentuk persegi panjang berukuran 9 cm × 5 cm. Berapa luas satu sisinya?",
            "Luas persegi panjang",
            "L = p × l",
            "p = 9 cm dan l = 5 cm.",
            "Sisi kartu berbentuk persegi panjang, jadi luasnya dihitung dari panjang dikali lebar.",
            "L = 9 × 5 = 45 cm².",
            "45 cm²"),

        new("k5-luas-segitiga-l3",
            "Bendera kecil berbentuk segitiga memiliki alas 8 cm dan tinggi 5 cm. Berapa luasnya?",
            "Luas segitiga",
            "L = ½ × a × t",
            "a = 8 cm dan t = 5 cm.",
            "Luas segitiga adalah separuh luas jajargenjang dengan alas dan tinggi sama.",
            "L = ½ × 8 × 5 = 20 cm².",
            "20 cm²"),

        new("k5-luas-jajargenjang-l3",
            "Potongan kain berbentuk jajargenjang beralas 12 cm. Tingginya 5 cm dan sisi miringnya 7 cm. Berapa luasnya?",
            "Luas jajargenjang",
            "L = a × t",
            "a = 12 cm, t = 5 cm, dan sisi miring = 7 cm.",
            "Rumus luas memakai panjang alas dan tinggi yang tegak lurus terhadap alas.",
            "L = 12 × 5 = 60 cm².",
            "60 cm²"),

        new("k5-luas-trapesium-l3",
            "Label berbentuk trapesium memiliki sisi sejajar 10 cm dan 6 cm. Jarak tegak lurus kedua sisi itu 4 cm. Berapa luas label?",
            "Luas trapesium",
            "L = ½ × (a + b) × t",
            "a = 10 cm, b = 6 cm, dan t = 4 cm.",
            "Luas trapesium didapat dari rata-rata panjang dua sisi sejajar dikali tinggi.",
            "L = ½ × (10 + 6) × 4 = ½ × 16 × 4 = 32 cm².",
            "32 cm²"),
    };

    public static IReadOnlyList<Butir> PeluangKelas9() => new KartuContoh[]
    {
        new("k9-peluang-teoretis-l3",
            "Dadu adil bersisi enam dilempar sekali. Berapa peluang muncul mata dadu lebih dari 4?",
            "Peluang teoretis",
            "P(A) = n(A) / n(S)",
            "S = {1, 2, 3, 4, 5, 6}. Kejadian A mencakup hasil {5, 6}.",
            "Keenam hasil sama mungkin, jadi bagi banyak hasil dalam A dengan banyak hasil dalam S.",
            "n(A) = 2 dan n(S) = 6. P(A) = 2/6 = 1/3.",
            "1/3"),

        new("k9-peluang-empiris-l3",
            "Sebuah koin dilempar 30 kali. Sisi gambar muncul 12 kali. Berapa frekuensi relatif sisi gambar?",
            "Peluang empiris",
            "FR = f / N",
            "f = 12 kali muncul sisi gambar dan N = 30 lemparan.",
            "Frekuensi relatif memakai jumlah kemunculan yang tercatat pada percobaan.",
            "FR = 12/30 = 2/5 = 40%.",
            "2/5 atau 40%"),

        new("k9-frekuensi-harapan-l3",
            "Roda putar adil punya empat bagian sama besar dan satu bagian berwarna kuning. Jika diputar 60 kali, berapa frekuensi harapan warna kuning?",
            "Frekuensi harapan",
            "FH = P(A) × N",
            "Satu dari empat bagian berwarna kuning dan N = 60 putaran.",
            "Peluang kuning sama pada tiap putaran, jadi kalikan peluangnya dengan jumlah putaran.",
            "P(A) = 1/4. FH = 1/4 × 60 = 15 kali.",
            "15 kali"),
    };
}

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

        new("k5-keliling-setengah-lingkaran-l3",
            "Sebuah stiker berbentuk setengah lingkaran memiliki diameter 14 cm. Berapa panjang pita untuk seluruh tepinya? Gunakan π ≈ 22/7.",
            "Keliling setengah lingkaran",
            "K = (π × d ÷ 2) + d",
            "d = 14 cm dan π ≈ 22/7.",
            "Pita menutup busur dan sisi lurus sepanjang diameter.",
            "Panjang busur ≈ (22/7 × 14) ÷ 2 = 22 cm. Tambahkan 14 cm untuk sisi lurus.",
            "Sekitar 36 cm"),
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

        new("k5-luas-belah-ketupat-l3",
            "Sebuah motif belah ketupat memiliki dua diagonal sepanjang 12 cm dan 8 cm. Berapa luas motif itu?",
            "Luas belah ketupat",
            "L = ½ × d₁ × d₂",
            "d₁ = 12 cm dan d₂ = 8 cm.",
            "Dua panjang yang diberikan adalah diagonal.",
            "L = (12 × 8) ÷ 2 = 96 ÷ 2.",
            "48 cm²"),
    };

    public static IReadOnlyList<Butir> SudutKelas5() => new KartuContoh[]
    {
        new("k5-sudut-segitiga-l3",
            "Sudut A dan B dalam segitiga besarnya 45° dan 65°. Berapa besar sudut C?",
            "Jumlah sudut dalam segitiga",
            "∠A + ∠B + ∠C = 180°",
            "∠A = 45° dan ∠B = 65°.",
            "Ketiga sudut dalam segitiga berjumlah 180°.",
            "∠C = 180° − (45° + 65°) = 180° − 110°.",
            "70°"),

        new("k5-sudut-segi-empat-l3",
            "Tiga sudut dalam segi empat ABCD adalah 80°, 95°, dan 110°. Berapa besar sudut D?",
            "Jumlah sudut dalam segi empat",
            "∠A + ∠B + ∠C + ∠D = 360°",
            "∠A = 80°, ∠B = 95°, dan ∠C = 110°.",
            "Jumlah sudut dalam segi empat adalah 360°.",
            "∠D = 360° − (80° + 95° + 110°) = 360° − 285°.",
            "75°"),
    };

    public static IReadOnlyList<Butir> VolumeKelas5() => new KartuContoh[]
    {
        new("k5-volume-konversi-liter-l3",
            "Sebuah jeriken kecil berisi 2.500 cm³ air. Berapa liter air di dalamnya?",
            "Konversi volume ke liter",
            "V (L) = V (cm³) ÷ 1.000",
            "V (cm³) = 2.500 cm³.",
            "Satuan yang diminta adalah liter dan 1 L = 1.000 cm³.",
            "V (L) = 2.500 ÷ 1.000.",
            "2,5 L"),

        new("k5-volume-benda-tak-beraturan-l3",
            "Gelas ukur menunjukkan 120 mL. Setelah batu terendam penuh, bacaannya 155 mL dan tidak ada air yang tumpah. Berapa volume batu?",
            "Volume benda tak beraturan",
            "V = V₁ − V₀",
            "V₀ = 120 mL dan V₁ = 155 mL.",
            "Volume batu sama dengan selisih bacaan gelas ukur. Satu mL setara dengan satu cm³.",
            "V = 155 − 120 = 35 mL. Ubah hasilnya ke cm³.",
            "35 cm³"),
    };

    public static IReadOnlyList<Butir> RataRataKepadatanKelas5() => new KartuContoh[]
    {
        new("k5-rata-rata-l3",
            "Dina membaca 6, 8, 9, dan 9 halaman pada empat hari berbeda. Berapa rata-rata halaman yang ia baca per hari?",
            "Rata-rata",
            "Rata-rata = jumlah nilai ÷ banyak data",
            "Jumlah halaman per hari adalah 6, 8, 9, dan 9. Ada 4 hari.",
            "Rata-rata per hari didapat dengan membagi total halaman dengan banyaknya hari.",
            "(6 + 8 + 9 + 9) ÷ 4 = 32 ÷ 4.",
            "8 halaman"),

        new("k5-kepadatan-penduduk-l3",
            "Sebuah desa dihuni 1.800 jiwa dan luas wilayahnya 5 km². Berapa kepadatan penduduknya?",
            "Kepadatan penduduk",
            "Kepadatan = jumlah penduduk ÷ luas wilayah",
            "Jumlah penduduk = 1.800 jiwa. Luas wilayah = 5 km².",
            "Cari rata-rata banyaknya penduduk per km².",
            "Kepadatan = 1.800 ÷ 5.",
            "360 jiwa/km²"),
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

        new("k9-peluang-komplemen-l3",
            "Dalam kotak ada 5 kartu hijau dan 3 kartu putih. Satu kartu diambil secara acak. Jika A berarti mendapat kartu hijau, berapa peluang mendapat kartu putih?",
            "Peluang komplemen",
            "P(Aᶜ) = 1 − P(A)",
            "Ada 8 kartu. P(A) = 5/8.",
            "Putih adalah komplemen hijau karena semua kartu hanya berwarna hijau atau putih.",
            "P(Aᶜ) = 1 − 5/8 = 8/8 − 5/8.",
            "3/8"),
    };
}

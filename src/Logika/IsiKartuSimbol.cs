namespace Logika;

public static class IsiKartuSimbol
{
    public static IReadOnlyList<Butir> KelilingKelas5() => new KartuSimbol[]
    {
        new("k5-keliling-segitiga-l2",
            "Apa arti a, b, dan c dalam rumus keliling segitiga?",
            "Keliling segitiga",
            "K = a + b + c",
            "K adalah keliling. a, b, dan c adalah panjang ketiga sisi.",
            "Untuk mengelilingi segitiga, kamu melewati ketiga sisinya. Jadi panjangnya dijumlahkan."),

        new("k5-keliling-persegi-panjang-l2",
            "Kenapa panjang dan lebar masing-masing dihitung dua kali?",
            "Keliling persegi panjang",
            "K = 2 × (p + l)",
            "K adalah keliling, p adalah panjang, dan l adalah lebar.",
            "Persegi panjang punya dua sisi sepanjang p dan dua sisi sepanjang l."),

        new("k5-keliling-setengah-lingkaran-l2",
            "Mengapa d ditambahkan setelah π × d dibagi dua?",
            "Keliling setengah lingkaran",
            "K = (π × d ÷ 2) + d",
            "K adalah keliling. d adalah diameter. π adalah perbandingan keliling lingkaran dengan diameternya.",
            "π × d ÷ 2 hanya menghitung bagian melengkung. Panjang sisi lurusnya sama dengan d."),
    };

    public static IReadOnlyList<Butir> LuasKelas5() => new KartuSimbol[]
    {
        new("k5-luas-persegi-panjang-l2",
            "Kenapa panjang dikali lebar saat mencari luas persegi panjang?",
            "Luas persegi panjang",
            "L = p × l",
            "L adalah luas, p adalah panjang, dan l adalah lebar.",
            "Petak satuan tersusun dalam baris. Luasnya didapat dari banyak petak per baris dikali banyak baris."),

        new("k5-luas-segitiga-l2",
            "Apa yang dimaksud tinggi segitiga, dan kenapa rumus luasnya memakai ½?",
            "Luas segitiga",
            "L = ½ × a × t",
            "L adalah luas, a adalah alas, dan t adalah jarak tegak lurus dari titik sudut ke garis alas.",
            "Luas segitiga adalah separuh luas jajargenjang dengan alas dan tinggi yang sama."),

        new("k5-luas-jajargenjang-l2",
            "Apa arti t dalam rumus luas jajargenjang?",
            "Luas jajargenjang",
            "L = a × t",
            "L adalah luas, a panjang alas, dan t jarak tegak lurus dari alas ke sisi di hadapannya.",
            "Susun ulang jajargenjang menjadi persegi panjang dengan alas dan tinggi tegak lurus yang sama."),

        new("k5-luas-trapesium-l2",
            "Sisi mana yang dijumlahkan saat mencari luas trapesium?",
            "Luas trapesium",
            "L = ½ × (a + b) × t",
            "L adalah luas. a dan b adalah panjang dua sisi sejajar. t adalah jarak tegak lurus di antaranya.",
            "Dua trapesium yang sama dapat disusun menjadi jajargenjang beralas a + b dan tinggi t. Ambil separuh luasnya."),

        new("k5-luas-belah-ketupat-l2",
            "Garis mana yang diwakili d₁ dan d₂?",
            "Luas belah ketupat",
            "L = ½ × d₁ × d₂",
            "L adalah luas. d₁ dan d₂ menghubungkan pasangan sudut yang berhadapan.",
            "Satu diagonal membagi belah ketupat menjadi dua segitiga. Jumlah tinggi kedua segitiga sama dengan panjang diagonal yang lain."),
    };

    public static IReadOnlyList<Butir> SudutKelas5() => new KartuSimbol[]
    {
        new("k5-sudut-segitiga-l2",
            "Apa arti ∠A, ∠B, dan ∠C?",
            "Jumlah sudut dalam segitiga",
            "∠A + ∠B + ∠C = 180°",
            "∠A, ∠B, dan ∠C adalah sudut di dalam segitiga pada titik A, B, dan C.",
            "Jika ketiga sudut diletakkan berdampingan, ketiganya membentuk sudut lurus sebesar 180°."),

        new("k5-sudut-segi-empat-l2",
            "Mengapa jumlah empat sudut dalam segi empat adalah 360°?",
            "Jumlah sudut dalam segi empat",
            "∠A + ∠B + ∠C + ∠D = 360°",
            "∠A, ∠B, ∠C, dan ∠D adalah empat sudut di dalam segi empat ABCD.",
            "Satu diagonal membagi segi empat menjadi dua segitiga. Masing-masing punya jumlah sudut 180°."),
    };

    public static IReadOnlyList<Butir> VolumeKelas5() => new KartuSimbol[]
    {
        new("k5-volume-konversi-liter-l2",
            "Mengapa volume dalam cm³ dibagi 1.000 saat diubah ke liter?",
            "Konversi volume ke liter",
            "V (L) = V (cm³) ÷ 1.000",
            "V (cm³) adalah volume dalam sentimeter kubik. V (L) adalah volume dalam liter.",
            "Setiap 1.000 cm³ setara dengan 1 L. Pembagian menghitung berapa kelompok 1.000 cm³ yang ada."),

        new("k5-volume-benda-tak-beraturan-l2",
            "Mana yang dicatat sebagai V₀ dan V₁ saat memakai gelas ukur?",
            "Volume benda tak beraturan",
            "V = V₁ − V₀",
            "V₀ adalah bacaan awal. V₁ adalah bacaan saat benda terendam penuh. V adalah volume benda.",
            "Saat benda terendam penuh dan air tidak tumpah, kenaikan bacaan sama dengan volume benda."),
    };

    public static IReadOnlyList<Butir> RataRataKepadatanKelas5() => new KartuSimbol[]
    {
        new("k5-rata-rata-l2",
            "Apa bedanya jumlah nilai dengan banyak data?",
            "Rata-rata",
            "Rata-rata = jumlah nilai ÷ banyak data",
            "Jumlah nilai adalah hasil penjumlahan semua nilai. Banyak data adalah berapa nilai yang dicatat, termasuk nilai nol.",
            "Rata-rata membagikan total nilai sama rata ke semua data."),

        new("k5-kepadatan-penduduk-l2",
            "Apa arti satuan jiwa/km² dalam kepadatan penduduk?",
            "Kepadatan penduduk",
            "Kepadatan = jumlah penduduk ÷ luas wilayah",
            "Jumlah penduduk dihitung dalam jiwa dan luas wilayah dapat diukur dalam km².",
            "Kepadatan menunjukkan rata-rata banyaknya penduduk per satu kilometer persegi."),
    };

    public static IReadOnlyList<Butir> PeluangKelas9() => new KartuSimbol[]
    {
        new("k9-peluang-teoretis-l2",
            "Apa beda n(A) dan n(S) dalam rumus peluang teoretis?",
            "Peluang teoretis",
            "P(A) = n(A) / n(S)",
            "P(A) adalah peluang A. n(A) menghitung hasil dalam A. n(S) menghitung hasil dalam ruang sampel.",
            "Jika setiap hasil sama mungkin, bagian hasil yang termasuk A menentukan peluang A."),

        new("k9-peluang-empiris-l2",
            "Apa yang dihitung oleh f dan N dalam peluang empiris?",
            "Peluang empiris",
            "FR = f / N",
            "FR adalah frekuensi relatif, f adalah jumlah kemunculan kejadian, dan N adalah jumlah percobaan.",
            "Membagi f dengan N menunjukkan bagian percobaan yang menghasilkan kejadian itu."),

        new("k9-frekuensi-harapan-l2",
            "Kenapa peluang kejadian A dikalikan dengan jumlah percobaan?",
            "Frekuensi harapan",
            "FH = P(A) × N",
            "FH adalah frekuensi harapan, P(A) adalah peluang kejadian A, dan N adalah jumlah percobaan.",
            "Jika peluang A sama tiap kali, kalikan peluang itu dengan jumlah percobaan untuk menaksir banyak kemunculannya."),

        new("k9-peluang-komplemen-l2",
            "Apa arti Aᶜ dan mengapa peluangnya sama dengan 1 − P(A)?",
            "Peluang komplemen",
            "P(Aᶜ) = 1 − P(A)",
            "P(A) adalah peluang A. Aᶜ berisi semua hasil di luar A.",
            "Setiap hasil termasuk tepat satu dari A atau Aᶜ, jadi kedua peluang berjumlah 1."),
    };
}

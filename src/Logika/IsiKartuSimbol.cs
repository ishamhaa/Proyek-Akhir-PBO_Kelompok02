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
    };
}

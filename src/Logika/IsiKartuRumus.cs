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

    public static IReadOnlyList<Butir> TranslasiRefleksiKelas9() => new KartuRumus[]
    {
        new("k9-translasi-l1",
            "Bagaimana menentukan koordinat bayangan titik P(x, y) jika digeser oleh translasi (a, b)?",
            "Translasi titik",
            "P'(x + a, y + b)",
            "Tambahkan pergeseran a pada absis x dan pergeseran b pada ordinat y."),

        new("k9-refleksi-sumbu-x-l1",
            "Apa koordinat bayangan titik P(x, y) jika dicerminkan terhadap sumbu-X?",
            "Refleksi terhadap sumbu-X",
            "P'(x, −y)",
            "Pencerminan terhadap sumbu-X hanya mengubah tanda ordinat y."),

        new("k9-refleksi-sumbu-y-l1",
            "Apa koordinat bayangan titik P(x, y) jika dicerminkan terhadap sumbu-Y?",
            "Refleksi terhadap sumbu-Y",
            "P'(−x, y)",
            "Pencerminan terhadap sumbu-Y hanya mengubah tanda absis x."),

        new("k9-refleksi-titik-asal-l1",
            "Apa koordinat bayangan titik P(x, y) jika dicerminkan terhadap titik asal O(0, 0)?",
            "Refleksi terhadap titik asal O(0, 0)",
            "P'(−x, −y)",
            "Ubah tanda kedua koordinat x dan y."),

        new("k9-refleksi-y-sama-x-l1",
            "Apa koordinat bayangan titik P(x, y) jika dicerminkan terhadap garis y = x?",
            "Refleksi terhadap garis y = x",
            "P'(y, x)",
            "Tukar posisi absis x dan ordinat y."),

        new("k9-refleksi-y-sama-min-x-l1",
            "Apa koordinat bayangan titik P(x, y) jika dicerminkan terhadap garis y = −x?",
            "Refleksi terhadap garis y = −x",
            "P'(−y, −x)",
            "Tukar posisi x dan y, lalu ubah tanda keduanya."),

        new("k9-refleksi-x-sama-k-l1",
            "Bagaimana rumus bayangan titik P(x, y) jika dicerminkan terhadap garis vertikal x = k?",
            "Refleksi terhadap garis x = k",
            "P'(2k − x, y)",
            "Nilai y tetap, sedangkan x' dihitung dari dua kali k dikurangi x."),

        new("k9-refleksi-y-sama-h-l1",
            "Bagaimana rumus bayangan titik P(x, y) jika dicerminkan terhadap garis horizontal y = h?",
            "Refleksi terhadap garis y = h",
            "P'(x, 2h − y)",
            "Nilai x tetap, sedangkan y' dihitung dari dua kali h dikurangi y."),
    };

    public static IReadOnlyList<Butir> RotasiDilatasiKekongruenanKelas9() => new KartuRumus[]
    {
        new("k9-rotasi-90-berlawanan-l1",
            "Apa koordinat bayangan titik P(x, y) setelah rotasi 90° berlawanan arah jarum jam terhadap O(0, 0)?",
            "Rotasi 90° berlawanan jarum jam",
            "P'(−y, x)",
            "Tukar x dan y, lalu ubah tanda komponen pertama menjadi −y."),

        new("k9-rotasi-90-searah-l1",
            "Apa koordinat bayangan titik P(x, y) setelah rotasi 90° searah jarum jam (−90°) terhadap O(0, 0)?",
            "Rotasi 90° searah jarum jam",
            "P'(y, −x)",
            "Tukar x dan y, lalu ubah tanda komponen kedua menjadi −x."),

        new("k9-rotasi-180-l1",
            "Apa koordinat bayangan titik P(x, y) setelah rotasi 180° terhadap titik asal O(0, 0)?",
            "Rotasi 180° pusat O(0, 0)",
            "P'(−x, −y)",
            "Putaran setengah lingkaran membalik tanda x dan y tanpa menukar posisinya."),

        new("k9-dilatasi-pusat-o-l1",
            "Bagaimana rumus bayangan titik P(x, y) oleh dilatasi berpusat di O(0, 0) dengan faktor skala k?",
            "Dilatasi pusat O(0, 0)",
            "P'(k × x, k × y)",
            "Kalikan masing-masing koordinat x dan y dengan faktor skala k."),

        new("k9-dilatasi-pusat-ab-l1",
            "Bagaimana rumus bayangan titik P(x, y) oleh dilatasi berpusat di (a, b) dengan faktor skala k?",
            "Dilatasi pusat (a, b)",
            "P'(a + k(x − a), b + k(y − b))",
            "Hitung jarak dari pusat (a, b), kalikan dengan k, lalu tambahkan kembali ke (a, b)."),

        new("k9-syarat-kekongruenan-l1",
            "Sebutkan empat syarat cukup agar dua segitiga pasti kongruen!",
            "Syarat dua segitiga kongruen",
            "SSS, SAS, ASA, atau AAS",
            "Periksa pasangan sisi (S) dan sudut (A) yang bersesuaian pada kedua segitiga."),
    };
        
    public static IReadOnlyList<Butir> LingkaranKelas9() => new KartuRumus[]
    {
        new("k9-lingkaran-keliling-l1",
            "Bagaimana cara menghitung keliling lingkaran?",
            "Keliling lingkaran",
            "K = 2 × π × r  atau  K = π × d",
            "Kalau yang diketahui diameter, pakai K = π × d."),

        new("k9-lingkaran-luas-l1",
            "Bagaimana cara menghitung luas lingkaran?",
            "Luas lingkaran",
            "L = π × r²",
            "Jari-jari dikuadratkan dulu, baru dikalikan π."),

        new("k9-lingkaran-diameter-l1",
            "Apa hubungan diameter dengan jari-jari?",
            "Diameter",
            "d = 2 × r",
            "Diameter selalu dua kali jari-jari."),

        new("k9-lingkaran-busur-l1",
            "Bagaimana cara menghitung panjang busur lingkaran?",
            "Panjang busur",
            "Busur = (α / 360°) × 2 × π × r",
            "Bandingkan sudut pusatnya dengan 360°."),

        new("k9-lingkaran-juring-l1",
            "Bagaimana cara menghitung luas juring?",
            "Luas juring",
            "Juring = (α / 360°) × π × r²",
            "Polanya sama seperti busur, tapi memakai luas."),

        new("k9-lingkaran-sudut-l1",
            "Apa hubungan sudut pusat dengan sudut keliling yang menghadap busur yang sama?",
            "Sudut pusat dan sudut keliling",
            "Sudut pusat = 2 × sudut keliling",
            "Sudut pusat selalu dua kali lipat sudut kelilingnya."),
    
    };

    public static IReadOnlyList<Butir> BangunRuangSisiDatarKelas9() => new KartuRumus[]
    {
        new("k9-sisi-datar-luas-kubus-l1",
            "Bagaimana cara menghitung luas permukaan kubus?",
            "Luas permukaan kubus",
            "L = 6 × s²",
            "Kubus punya 6 sisi berbentuk persegi yang sama besar."),

        new("k9-sisi-datar-luas-balok-l1",
            "Bagaimana cara menghitung luas permukaan balok?",
            "Luas permukaan balok",
            "L = 2 × (p × l + p × t + l × t)",
            "Balok punya tiga pasang sisi yang sama. Hitung luas tiap pasangan, jumlahkan, lalu kalikan 2."),

        new("k9-sisi-datar-luas-prisma-l1",
            "Bagaimana cara menghitung luas permukaan prisma?",
            "Luas permukaan prisma",
            "L = (2 × luas alas) + (keliling alas × tinggi prisma)",
            "Alas dan atas prisma ada dua. Sisi-sisi tegaknya dihitung dari keliling alas × tinggi prisma."),

        new("k9-sisi-datar-volume-kubus-l1",
            "Bagaimana cara menghitung volume kubus?",
            "Volume kubus",
            "V = s × s × s = s³",
            "Panjang rusuk dikalikan sebanyak tiga kali."),

        new("k9-sisi-datar-volume-balok-l1",
            "Bagaimana cara menghitung volume balok?",
            "Volume balok",
            "V = p × l × t",
            "Kalikan panjang, lebar, dan tingginya."),

        new("k9-sisi-datar-volume-prisma-l1",
            "Bagaimana cara menghitung volume prisma?",
            "Volume prisma",
            "V = luas alas × tinggi prisma",
            "Hitung dulu luas alasnya sesuai bentuk alas, misalnya segitiga atau persegi panjang."),

        new("k9-sisi-datar-volume-limas-l1",
            "Bagaimana cara menghitung volume limas?",
            "Volume limas",
            "V = 1/3 × luas alas × tinggi limas",
            "Volume limas sepertiga dari volume prisma yang alas dan tingginya sama."),
    };

    public static IReadOnlyList<Butir> BangunRuangSisiLengkungKelas9() => new KartuRumus[]
    {
        new("k9-sisi-lengkung-luas-tabung-l1",
            "Bagaimana cara menghitung luas permukaan tabung?",
            "Luas permukaan tabung",
            "L = 2 × π × r × (r + t)",
            "Tabung punya dua tutup lingkaran dan satu selimut yang bila dibuka berbentuk persegi panjang."),

        new("k9-sisi-lengkung-volume-tabung-l1",
            "Bagaimana cara menghitung volume tabung?",
            "Volume tabung",
            "V = π × r² × t",
            "Luas alas lingkaran (π × r²) dikalikan tinggi tabung."),

        new("k9-sisi-lengkung-volume-kerucut-l1",
            "Bagaimana cara menghitung volume kerucut?",
            "Volume kerucut",
            "V = 1/3 × π × r² × t",
            "Volume kerucut sepertiga dari volume tabung yang jari-jari dan tingginya sama."),

        new("k9-sisi-lengkung-volume-bola-l1",
            "Bagaimana cara menghitung volume bola?",
            "Volume bola",
            "V = 4/3 × π × r³",
            "Jari-jari dipangkatkan tiga, bukan dua."),
    };
}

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

    public static IReadOnlyList<Butir> TranslasiRefleksiKelas9() => new KartuSimbol[]
    {
        new("k9-translasi-l2",
            "Apa arti a dan b dalam rumus translasi P'(x + a, y + b)?",
            "Translasi titik",
            "P'(x + a, y + b)",
            "x dan y adalah koordinat awal titik P. a adalah pergeseran mendatar (kanan/kiri) dan b adalah pergeseran tegak (atas/bawah).",
            "Translasi menggeser setiap titik sejauh jarak yang sama pada arah sumbu-X dan sumbu-Y tanpa mengubah bentuk."),

        new("k9-refleksi-sumbu-x-l2",
            "Mengapa hanya nilai y yang berubah tanda saat refleksi terhadap sumbu-X?",
            "Refleksi terhadap sumbu-X",
            "P'(x, −y)",
            "x adalah jarak mendatar dari sumbu-Y, y adalah jarak tegak dari sumbu-X, dan P' adalah bayangan.",
            "Sumbu-X menjadi cermin mendatar, sehingga jarak ke cermin berbalik arah dari atas ke bawah atau sebaliknya sementara x tetap."),

        new("k9-refleksi-sumbu-y-l2",
            "Mengapa hanya nilai x yang berubah tanda saat refleksi terhadap sumbu-Y?",
            "Refleksi terhadap sumbu-Y",
            "P'(−x, y)",
            "x adalah posisi mendatar titik awal dan y adalah ketinggiannya terhadap sumbu-X.",
            "Sumbu-Y menjadi cermin tegak, sehingga posisi kiri dan kanan bertukar tanda sedangkan ketinggian y tetap."),

        new("k9-refleksi-titik-asal-l2",
            "Mengapa refleksi terhadap titik asal O(0, 0) mengubah tanda x dan y sekaligus?",
            "Refleksi terhadap titik asal O(0, 0)",
            "P'(−x, −y)",
            "O(0, 0) adalah titik pusat koordinat; x dan y adalah koordinat titik asal P.",
            "Titik asal berada tepat di tengah ruas garis PP', sehingga koordinat P' berlawanan arah pada sumbu-X maupun sumbu-Y."),

        new("k9-refleksi-y-sama-x-l2",
            "Mengapa x dan y bertukar tempat saat refleksi terhadap garis y = x?",
            "Refleksi terhadap garis y = x",
            "P'(y, x)",
            "y = x adalah garis diagonal miring ke kanan atas dengan gradien 1; x dan y adalah koordinat awal.",
            "Garis y = x berperan sebagai sumbu simetri yang menukar peran sumbu mendatar dan sumbu tegak."),

        new("k9-refleksi-y-sama-min-x-l2",
            "Apa perbedaan refleksi terhadap garis y = −x dibanding garis y = x?",
            "Refleksi terhadap garis y = −x",
            "P'(−y, −x)",
            "x dan y adalah koordinat awal; garis y = −x adalah diagonal menurun yang melalui titik asal.",
            "Karena syarat cerminnya y = −x, selain bertukar posisi seperti pada y = x, tanda kedua koordinat juga dibalik."),

        new("k9-refleksi-x-sama-k-l2",
            "Apa arti k dalam rumus refleksi terhadap garis x = k?",
            "Refleksi terhadap garis x = k",
            "P'(2k − x, y)",
            "k adalah letak garis cermin vertikal terhadap sumbu-Y, x absis awal, dan y ordinat yang tetap.",
            "Garis x = k menjadi titik tengah antara x dan x', sehingga (x + x') / 2 = k yang menghasilkan x' = 2k − x."),

        new("k9-refleksi-y-sama-h-l2",
            "Apa arti h dalam rumus refleksi terhadap garis y = h?",
            "Refleksi terhadap garis y = h",
            "P'(x, 2h − y)",
            "h adalah ketinggian garis cermin horizontal terhadap sumbu-X, x absis yang tetap, dan y ordinat awal.",
            "Garis y = h menjadi titik tengah antara y dan y', sehingga (y + y') / 2 = h yang menghasilkan y' = 2h − y."),
    };

    public static IReadOnlyList<Butir> RotasiDilatasiKekongruenanKelas9() => new KartuSimbol[]
    {
        new("k9-rotasi-90-berlawanan-l2",
            "Mengapa rumus rotasi 90° berlawanan arah jarum jam menjadi P'(−y, x)?",
            "Rotasi 90° berlawanan jarum jam",
            "P'(−y, x)",
            "x dan y adalah koordinat awal terhadap pusat rotasi O(0, 0).",
            "Putaran 90° berlawanan jarum jam memindahkan sumbu-X positif ke sumbu-Y positif dan sumbu-Y positif ke sumbu-X negatif."),

        new("k9-rotasi-90-searah-l2",
            "Apa beda rotasi 90° searah jarum jam dengan berlawanan jarum jam?",
            "Rotasi 90° searah jarum jam",
            "P'(y, −x)",
            "x dan y adalah koordinat awal; tanda minus pada y' menunjukkan perputaran searah jarum jam (−90°).",
            "Putaran 90° searah jarum jam memindahkan sumbu-X positif ke sumbu-Y negatif dan sumbu-Y positif ke sumbu-X positif."),

        new("k9-rotasi-180-l2",
            "Mengapa hasil rotasi 180° terhadap O(0, 0) sama dengan refleksi terhadap titik asal?",
            "Rotasi 180° pusat O(0, 0)",
            "P'(−x, −y)",
            "x dan y adalah koordinat awal terhadap pusat O(0, 0).",
            "Memutar 180° membawa titik ke sisi berlawanan dengan jarak sama dari O, baik searah maupun berlawanan jarum jam."),

        new("k9-dilatasi-pusat-o-l2",
            "Apa arti faktor skala k dalam dilatasi pusat O(0, 0)?",
            "Dilatasi pusat O(0, 0)",
            "P'(k × x, k × y)",
            "k adalah faktor skala pengali ukuran; x dan y adalah koordinat titik awal dari pusat O.",
            "Dilatasi memperbesar (|k| > 1) atau memperkecil (0 < |k| < 1) jarak titik dari pusat sebesar k kali."),

        new("k9-dilatasi-pusat-ab-l2",
            "Mengapa rumus dilatasi pusat (a, b) memuat (x − a) dan (y − b)?",
            "Dilatasi pusat (a, b)",
            "P'(a + k(x − a), b + k(y − b))",
            "(a, b) adalah pusat dilatasi, k faktor skala, serta (x − a) dan (y − b) adalah jarak titik ke pusat.",
            "Skala k hanya mengalikan jarak titik dari pusat (a, b), bukan koordinatnya langsung dari titik (0, 0)."),

        new("k9-syarat-kekongruenan-l2",
            "Apa arti huruf S dan A pada syarat kekongruenan SSS, SAS, ASA, dan AAS?",
            "Syarat dua segitiga kongruen",
            "SSS, SAS, ASA, atau AAS",
            "S (Side) adalah sisi yang sama panjang, dan A (Angle) adalah sudut yang sama besar sesuai urutannya.",
            "Keempat kombinasi itu sudah cukup menjamin bentuk dan ukuran kedua segitiga sama persis."),
    };

    
    public static IReadOnlyList<Butir> LingkaranKelas9() => new KartuSimbol[]
    {
        new("k9-lingkaran-keliling-l2",
            "Apa arti K, π, r, dan d pada rumus keliling lingkaran?",
            "Keliling lingkaran",
            "K = 2 × π × r  atau  K = π × d",
            "K adalah keliling, π ≈ 3,14 atau 22/7, r adalah jari-jari, dan d adalah diameter.",
            "Pada lingkaran mana pun, keliling dibagi diameter selalu bernilai π, sehingga K = π × d. Karena d = 2 × r, rumusnya juga boleh ditulis K = 2 × π × r."),

        new("k9-lingkaran-luas-l2",
            "Kenapa jari-jari pada rumus luas lingkaran dikuadratkan?",
            "Luas lingkaran",
            "L = π × r²",
            "L adalah luas daerah lingkaran, π ≈ 3,14 atau 22/7, dan r adalah jari-jari.",
            "Lingkaran dapat dipotong menjadi juring-juring kecil lalu disusun menyerupai persegi panjang dengan panjang π × r dan lebar r, sehingga luasnya π × r × r."),

        new("k9-lingkaran-diameter-l2",
            "Apa bedanya diameter dengan jari-jari?",
            "Diameter",
            "d = 2 × r",
            "d adalah diameter, yaitu ruas garis dari tepi ke tepi yang melalui pusat. r adalah jari-jari, yaitu jarak pusat ke tepi.",
            "Diameter tersusun dari dua jari-jari yang segaris melalui pusat, jadi panjangnya dua kali jari-jari."),

        new("k9-lingkaran-busur-l2",
            "Apa arti α pada rumus panjang busur, dan kenapa dibagi 360°?",
            "Panjang busur",
            "Busur = (α / 360°) × 2 × π × r",
            "α adalah sudut pusat yang menghadap busur, 360° adalah sudut satu putaran penuh, dan 2 × π × r adalah keliling lingkaran penuh.",
            "Panjang busur sebanding dengan sudut pusatnya. Pecahan α / 360° menunjukkan seberapa besar bagian keliling yang diambil busur itu."),

        new("k9-lingkaran-juring-l2",
            "Apa bedanya rumus luas juring dengan rumus panjang busur?",
            "Luas juring",
            "Juring = (α / 360°) × π × r²",
            "α adalah sudut pusat juring, 360° adalah satu putaran penuh, dan π × r² adalah luas lingkaran penuh.",
            "Juring adalah daerah yang dibatasi dua jari-jari dan satu busur. Bagiannya terhadap lingkaran penuh sama seperti busur, yaitu α / 360°, tetapi yang dikalikan luas, bukan keliling."),

        new("k9-lingkaran-sudut-l2",
            "Apa yang dimaksud sudut pusat dan sudut keliling?",
            "Sudut pusat dan sudut keliling",
            "Sudut pusat = 2 × sudut keliling",
            "Sudut pusat adalah sudut yang titik sudutnya di pusat lingkaran, sedangkan sudut keliling titik sudutnya di tepi lingkaran.",
            "Hubungan ini hanya berlaku bila kedua sudut menghadap busur yang sama. Akibatnya semua sudut keliling yang menghadap busur yang sama besarnya selalu sama."),
    };
}

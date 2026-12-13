namespace Logika;

public static class IsiBankKartu
{
    public static BankKartu Buat()
    {
        var bank = new BankKartu();
        var kelas5 = bank.CariDek(5) ?? throw new InvalidOperationException("Dek Kelas 5 tidak tersedia.");
        var kelas9 = bank.CariDek(9) ?? throw new InvalidOperationException("Dek Kelas 9 tidak tersedia.");

        kelas5.TambahTopik(BuatTopik("keliling-kelas5", "Keliling Bangun Datar",
            IsiKartuRumus.KelilingKelas5(), IsiKartuSimbol.KelilingKelas5(), IsiKartuContoh.KelilingKelas5()));
        kelas5.TambahTopik(BuatTopik("luas-kelas5", "Luas Bangun Datar",
            IsiKartuRumus.LuasKelas5(), IsiKartuSimbol.LuasKelas5(), IsiKartuContoh.LuasKelas5()));
        kelas5.TambahTopik(BuatTopik("sudut-kelas5", "Sudut Bangun Datar",
            IsiKartuRumus.SudutKelas5(),
            IsiKartuSimbol.SudutKelas5(),
            IsiKartuContoh.SudutKelas5()));
        kelas5.TambahTopik(BuatTopik("volume-kelas5", "Volume",
            IsiKartuRumus.VolumeKelas5(),
            IsiKartuSimbol.VolumeKelas5(),
            IsiKartuContoh.VolumeKelas5()));
        kelas5.TambahTopik(BuatTopik("rata-rata-kepadatan-kelas5", "Rata-rata dan Kepadatan",
            IsiKartuRumus.RataRataKepadatanKelas5(),
            IsiKartuSimbol.RataRataKepadatanKelas5(),
            IsiKartuContoh.RataRataKepadatanKelas5()));
        kelas9.TambahTopik(BuatTopik("lingkaran", "Lingkaran",
            IsiKartuRumus.LingkaranKelas9(),
            IsiKartuSimbol.LingkaranKelas9(),
            IsiKartuContoh.LingkaranKelas9()));
        kelas9.TambahTopik(BuatTopik("bangun-ruang-sisi-datar", "Bangun Ruang Sisi Datar",
            IsiKartuRumus.BangunRuangSisiDatarKelas9(),
            IsiKartuSimbol.BangunRuangSisiDatarKelas9(),
            IsiKartuContoh.BangunRuangSisiDatarKelas9()));
        kelas9.TambahTopik(BuatTopik("bangun-ruang-sisi-lengkung", "Bangun Ruang Sisi Lengkung",
            IsiKartuRumus.BangunRuangSisiLengkungKelas9(),
            IsiKartuSimbol.BangunRuangSisiLengkungKelas9(),
            IsiKartuContoh.BangunRuangSisiLengkungKelas9()));
        kelas9.TambahTopik(BuatTopik("peluang-kelas9", "Peluang",
            IsiKartuRumus.PeluangKelas9(), IsiKartuSimbol.PeluangKelas9(), IsiKartuContoh.PeluangKelas9()));
        kelas9.TambahTopik(BuatTopik("translasi-refleksi-kelas9", "Translasi dan Refleksi",
            IsiKartuRumus.TranslasiRefleksiKelas9(),
            IsiKartuSimbol.TranslasiRefleksiKelas9(),
            IsiKartuContoh.TranslasiRefleksiKelas9()));
        kelas9.TambahTopik(BuatTopik("rotasi-dilatasi-kekongruenan-kelas9", "Rotasi, Dilatasi, dan Kekongruenan",
            IsiKartuRumus.RotasiDilatasiKekongruenanKelas9(),
            IsiKartuSimbol.RotasiDilatasiKekongruenanKelas9(),
            IsiKartuContoh.RotasiDilatasiKekongruenanKelas9()));

        return bank;
    }

    public static Topik BuatTopik(string kode, string nama, params IReadOnlyList<Butir>[] isiLevel)
    {
        var topik = new Topik(kode, nama);
        for (int i = 0; i < isiLevel.Length; i++)
        {
            var level = new Level(i + 1);
            foreach (var kartu in isiLevel[i])
            {
                level.TambahButir(kartu);
            }

            topik.TambahLevel(level);
        }

        return topik;
    }
}

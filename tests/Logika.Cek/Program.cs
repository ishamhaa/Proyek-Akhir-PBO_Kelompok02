// Pemeriksaan logika inti tanpa tampilan. Jalankan: dotnet run --project tests/Logika.Cek
// Berhenti dengan kode 1 bila ada yang salah.
using Aplikasi.Services;
using Logika;

var gagal = 0;
void Cek(bool benar, string nama)
{
    Console.WriteLine($"{(benar ? "ok  " : "GAGAL")} {nama}");
    if (!benar) gagal++;
}
bool Melempar<T>(Action aksi) where T : Exception
{
    try { aksi(); return false; } catch (T) { return true; }
}

var awal = new DateOnly(2026, 12, 1);
var jam = new JamTetap(awal);
var kartu = new List<Butir> { new KartuUji("a"), new KartuUji("b"), new KartuUji("c") };
var memori = new PenyimpananMemori();

// Pengujian Level.Bintang() 
var levelBintangRizqi = new Level(1);

Cek(levelBintangRizqi.Bintang(0) == 0, "Bintang: 0% = 0");
Cek(levelBintangRizqi.Bintang(59) == 0, "Bintang: 59% = 0");
Cek(levelBintangRizqi.Bintang(60) == 1, "Bintang: 60% = 1");
Cek(levelBintangRizqi.Bintang(79) == 1, "Bintang: 79% = 1");
Cek(levelBintangRizqi.Bintang(80) == 2, "Bintang: 80% = 2");
Cek(levelBintangRizqi.Bintang(99) == 2, "Bintang: 99% = 2");
Cek(levelBintangRizqi.Bintang(100) == 3, "Bintang: 100% = 3");

Cek(
    Melempar<ArgumentOutOfRangeException>(
        () => levelBintangRizqi.Bintang(-1)),
    "Bintang: persentase negatif ditolak");

Cek(
    Melempar<ArgumentOutOfRangeException>(
        () => levelBintangRizqi.Bintang(101)),
    "Bintang: persentase di atas 100 ditolak");

PengelolaPengulangan BuatPengelola() => new(jam, kartu);

// Alur satu sesi dari awal sampai akhir
var pengelola = BuatPengelola();
var progres = new ProgresPemain(memori, pengelola);
progres.Muat();
var sesi = new SesiKartu("kelas9.lingkaran.1", kartu);
progres.Pantau(sesi);
var dinilai = 0;
SesiSelesaiEventArgs? hasil = null;
sesi.KartuDinilai += (_, _) => dinilai++;
sesi.SesiSelesai += (_, e) => hasil = e;

Cek(Melempar<PenilaianTidakValidException>(() => sesi.Nilai(TingkatIngat.Ingat)), "menilai sebelum dibalik ditolak");
sesi.Balik(); sesi.Nilai(TingkatIngat.Ingat);
sesi.Balik(); sesi.Nilai(TingkatIngat.Ragu);
sesi.Balik(); sesi.Nilai(TingkatIngat.Lupa);
Cek(sesi.Selesai && dinilai == 3, "sesi selesai dan event KartuDinilai terpanggil 3 kali");
Cek(hasil is { JumlahKartu: 3, JumlahIngat: 1, PersenIngat: 33 }, "event SesiSelesai membawa hasil benar");
Cek(progres.PersenTerbaik("kelas9.lingkaran.1") == 33, "persen terbaik tercatat");

// Jadwal Leitner: Ingat 3 hari lagi, Ragu besok, Lupa hari ini
Cek(pengelola.Jadwal["a"] is { Kotak: 2 } a && a.JatuhTempo == awal.AddDays(3), "Ingat: kotak 2, 3 hari lagi");
Cek(pengelola.Jadwal["b"] is { Kotak: 1 } b && b.JatuhTempo == awal.AddDays(1), "Ragu: kotak tetap, besok");
Cek(pengelola.Jadwal["c"] is { Kotak: 1 } c && c.JatuhTempo == awal, "Lupa: kotak 1, hari ini");
Cek(pengelola.JumlahJatuhTempo() == 1 && pengelola.KartuHariIni()[0].Id == "c", "hari ini hanya kartu Lupa jatuh tempo");
jam.Majukan(1);
Cek(pengelola.JumlahJatuhTempo() == 2, "besok kartu Ragu ikut jatuh tempo");
jam.Majukan(2);
Cek(pengelola.JumlahJatuhTempo() == 3, "3 hari kemudian semua jatuh tempo");

// Tanggal di ujung kalender tidak membuat penilaian gagal
var jadwalAkhir = new JadwalKartu(DateOnly.MaxValue);
jadwalAkhir.Terapkan(TingkatIngat.Ingat, DateOnly.MaxValue);
Cek(jadwalAkhir.Kotak == 2 && jadwalAkhir.JatuhTempo == DateOnly.MaxValue, "jatuh tempo berhenti di DateOnly.MaxValue");

// Kotak tidak melewati 5 dan tidak turun di bawah 1
var jadwal = new JadwalKartu(awal);
for (var i = 0; i < 10; i++) jadwal.Terapkan(TingkatIngat.Ingat, awal);
Cek(jadwal.Kotak == 5, "kotak berhenti di 5");
Cek(Melempar<ArgumentOutOfRangeException>(() => new JadwalKartu(6, awal)), "kotak di luar 1-5 ditolak");

// Simpan lalu muat di objek baru (seperti membuka aplikasi lagi)
var pengelola2 = BuatPengelola();
var progres2 = new ProgresPemain(memori, pengelola2);
progres2.Muat();
Cek(progres2.PersenTerbaik("kelas9.lingkaran.1") == 33 && pengelola2.Jadwal["a"].Kotak == 2, "progres pulih setelah muat ulang");

// Persen terbaik tidak turun saat sesi berikutnya lebih buruk
var sesi2 = new SesiKartu("kelas9.lingkaran.1", kartu);
progres2.Pantau(sesi2);
Cek(Melempar<PenilaianTidakValidException>(() => sesi2.Nilai(TingkatIngat.Lupa)), "sesi kedua: kartu yang dipakai ulang mulai dari sisi depan");
foreach (var _ in kartu) { sesi2.Balik(); sesi2.Nilai(TingkatIngat.Lupa); }
Cek(progres2.PersenTerbaik("kelas9.lingkaran.1") == 33, "persen terbaik tidak turun");
Cek(pengelola2.Jadwal["a"].Kotak == 1, "Lupa menurunkan kartu dari kotak 2 ke kotak 1");

// Data rusak: exception khusus, progres kosong, aplikasi bisa lanjut
var rusakSemua = new[]
{
    "{bukan json",
    "{\"Jadwal\":{\"a\":{\"Kotak\":9,\"JatuhTempo\":\"2026-12-01\"}}}",
    "{\"Jadwal\":null}",
    "{\"PersenTerbaik\":null}",
    "{\"Jadwal\":{\"a\":null}}",
    "null",
    "{\"PersenTerbaik\":{\"x\":9999}}",
    "{\"PersenTerbaik\":{\"a\":50,\"x\":9999},\"Jadwal\":{}}",
    "{\"NamaSamaran\":null,\"PersenTerbaik\":{},\"Jadwal\":{}}",
    "{\"NamaSamaran\":\"   \",\"PersenTerbaik\":{},\"Jadwal\":{}}",
    "{\"HariBeruntun\":-1,\"PersenTerbaik\":{},\"Jadwal\":{}}",
    "{\"HariBeruntun\":3,\"TanggalTerakhirAktif\":null,\"PersenTerbaik\":{},\"Jadwal\":{}}",
    "{\"HariBeruntun\":0,\"TanggalTerakhirAktif\":\"2026-12-01\",\"PersenTerbaik\":{},\"Jadwal\":{}}",
};
foreach (var rusak in rusakSemua)
{
    var bocor = new PenyimpananMemori();
    bocor.Simpan("mathflash.progres", rusak);
    var pengelolaR = BuatPengelola();
    var pg = new ProgresPemain(bocor, pengelolaR);
    Cek(
        Melempar<DataProgresRusakException>(pg.Muat)
        && pengelolaR.Jadwal.Count == 0
        && pg.PersenTerbaik("x") == 0
        && pg.PersenTerbaik("a") == 0
        && pg.NamaSamaran == ProgresPemain.NamaSamaranBawaan
        && pg.HariBeruntun == 0
        && pg.TanggalTerakhirAktif is null,
        $"data rusak ditangani: {rusak}");
}

// Muat ulang setelah data rusak membersihkan progres yang sebelumnya terisi
var pengelolaS = BuatPengelola();
var pgS = new ProgresPemain(memori, pengelolaS);
pgS.Muat();
Cek(pgS.PersenTerbaik("kelas9.lingkaran.1") == 33, "sebelum rusak: progres terisi");
memori.Simpan("mathflash.progres", "{bukan json");
Cek(Melempar<DataProgresRusakException>(pgS.Muat) && pgS.PersenTerbaik("kelas9.lingkaran.1") == 0 && pengelolaS.Jadwal.Count == 0, "setelah rusak: progres dikosongkan");

// Jadwal kartu yang tidak ada di daftar kartu tidak hilang dan tidak membuat KartuHariIni gagal
var memoriAsing = new PenyimpananMemori();
var pengelolaA = new PengelolaPengulangan(jam, kartu);
var pgA = new ProgresPemain(memoriAsing, pengelolaA);
pengelolaA.Catat(new KartuUji("asing"), TingkatIngat.Lupa);
using (pgA.MulaiTransaksi()) { }
var pengelolaA2 = new PengelolaPengulangan(jam, kartu);
var pgA2 = new ProgresPemain(memoriAsing, pengelolaA2);
pgA2.Muat();
Cek(pengelolaA2.Jadwal.ContainsKey("asing") && pengelolaA2.KartuHariIni().All(k => k.Id != "asing"), "jadwal kartu asing dipertahankan dan tidak merusak KartuHariIni");

// Progres tersimpan di tengah sesi, sebelum sesi selesai
var memoriTengah = new PenyimpananMemori();
var pengelolaT = BuatPengelola();
var progresT = new ProgresPemain(memoriTengah, pengelolaT);
var sesiT = new SesiKartu("t.1", kartu);
progresT.Pantau(sesiT);
sesiT.Balik(); sesiT.Nilai(TingkatIngat.Ingat);
var pengelolaT2 = BuatPengelola();
new ProgresPemain(memoriTengah, pengelolaT2).Muat();
Cek(!sesiT.Selesai && pengelolaT2.Jadwal.ContainsKey("a"), "jadwal tersimpan setelah satu kartu, sebelum sesi selesai");

// Transaksi menyimpan saat Dispose
var m3 = new PenyimpananMemori();
var pg3 = new ProgresPemain(m3, BuatPengelola());
using (pg3.MulaiTransaksi()) { }
Cek(m3.Muat("mathflash.progres") is not null, "transaksi menyimpan saat Dispose");

// Penyimpanan berkas asli: simpan, muat ulang, dan berkas rusak
var namaUji = "MathflashCek" + Guid.NewGuid().ToString("N");
var folderUji = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), namaUji);
try
{
    var berkas = new PenyimpananBerkas(namaUji);
    var pengelolaB = BuatPengelola();
    var progresB = new ProgresPemain(berkas, pengelolaB);
    progresB.Muat();
    var sesiB = new SesiKartu("k.1", kartu);
    progresB.Pantau(sesiB);
    foreach (var _ in kartu) { sesiB.Balik(); sesiB.Nilai(TingkatIngat.Ingat); }

    var pengelolaC = BuatPengelola();
    var progresC = new ProgresPemain(new PenyimpananBerkas(namaUji), pengelolaC);
    progresC.Muat();
    Cek(progresC.PersenTerbaik("k.1") == 100 && pengelolaC.Jadwal["b"].Kotak == 2, "progres pulih dari berkas asli");

    if (!OperatingSystem.IsWindows() && !Environment.IsPrivilegedProcess)
    {
        // Berkas sehat yang sementara tidak terbaca tidak boleh tertimpa.
        var jalurSehat = Path.Combine(folderUji, "progres.json");
        var isiSehat = File.ReadAllText(jalurSehat);
        File.SetUnixFileMode(jalurSehat, UnixFileMode.None);
        var terkunci = new PenyimpananBerkas(namaUji);
        terkunci.Simpan("k", "v");
        File.SetUnixFileMode(jalurSehat, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        Cek(terkunci.GagalMenyimpan && !terkunci.BerkasRusak && File.ReadAllText(jalurSehat) == isiSehat, "berkas tidak terbaca tidak ditimpa");
    }

    File.WriteAllText(Path.Combine(folderUji, "progres.json"), "{bukan json");
    var rusakB = new PenyimpananBerkas(namaUji);
    Cek(rusakB.BerkasRusak && rusakB.Muat("mathflash.progres") is null, "berkas rusak: ditandai dan mulai kosong");
    Cek(File.Exists(Path.Combine(folderUji, "progres.json.rusak")), "berkas rusak disalin ke .rusak");
    rusakB.Simpan("k", "v");
    Cek(new PenyimpananBerkas(namaUji) is { BerkasRusak: false } pulih && pulih.Muat("k") == "v", "simpan setelah rusak menghasilkan berkas baru yang sehat");
}
finally
{
    if (Directory.Exists(folderUji)) Directory.Delete(folderUji, recursive: true);
}

// Butir.Nilai mengembalikan kartu ke sisi depan, di luar sesi
var kartuLepas = new KartuUji("lepas");
kartuLepas.Balik();
kartuLepas.Nilai(TingkatIngat.Ingat);
Cek(!kartuLepas.SudahDibalik, "Butir.Nilai menutup kartu kembali");

// Kartu yang dibalik lalu ditinggalkan mulai dari sisi depan di sesi baru
var sesiU = new SesiKartu("u.1", kartu);
sesiU.Balik();
var sesiU2 = new SesiKartu("u.1", kartu);
Cek(!kartu[0].SudahDibalik && Melempar<PenilaianTidakValidException>(() => sesiU2.Nilai(TingkatIngat.Ingat)), "sesi baru menutup kartu yang ditinggalkan terbalik");

// Tingkat tidak valid tidak meninggalkan jadwal setengah jadi
var pengelolaV = BuatPengelola();
Cek(Melempar<PenilaianTidakValidException>(() => pengelolaV.Catat(kartu[0], (TingkatIngat)99)) && pengelolaV.Jadwal.Count == 0, "tingkat tidak valid ditolak tanpa jadwal baru");

// Daftar kartu dengan elemen kosong ditolak dengan ArgumentException
Cek(Melempar<ArgumentException>(() => new SesiKartu("x", new Butir?[] { kartu[0], null }!)), "sesi dengan kartu kosong ditolak");
Cek(Melempar<ArgumentException>(() => new PengelolaPengulangan(jam, new Butir?[] { null }!)), "pengelola dengan kartu kosong ditolak");

// Sesi yang sudah selesai menolak Balik dan Nilai
Cek(sesi.Selesai && Melempar<InvalidOperationException>(sesi.Balik) && Melempar<InvalidOperationException>(() => sesi.Nilai(TingkatIngat.Ingat)), "sesi selesai menolak Balik dan Nilai");

// Muat ulang saat penyimpanan kosong membersihkan persen, jadwal, nama samaran, dan hari beruntun lama
var penyimpananUji = new PenyimpananUji();
var pengelolaM = BuatPengelola();
var progresM = new ProgresPemain(penyimpananUji, pengelolaM);
progresM.UbahNamaSamaran("Rina");
var sesiM = new SesiKartu("m.1", kartu);
progresM.Pantau(sesiM);
foreach (var _ in kartu) { sesiM.Balik(); sesiM.Nilai(TingkatIngat.Ingat); }
Cek(progresM.PersenTerbaik("m.1") == 100 && pengelolaM.Jadwal.Count == kartu.Count && progresM.NamaSamaran == "Rina" && progresM.HariBeruntun == 1, "sebelum muat ulang: persen, jadwal, nama samaran, dan hari beruntun terisi");
penyimpananUji.Isi = null;
progresM.Muat();
Cek(progresM.PersenTerbaik("m.1") == 0, "muat dari penyimpanan kosong membersihkan persen lama");
Cek(pengelolaM.Jadwal.Count == 0, "muat dari penyimpanan kosong membersihkan jadwal lama");
Cek(progresM.NamaSamaran == ProgresPemain.NamaSamaranBawaan && progresM.HariBeruntun == 0 && progresM.TanggalTerakhirAktif is null, "muat dari penyimpanan kosong membersihkan nama samaran dan hari beruntun lama");

// Sesi kosong ditolak
Cek(Melempar<ArgumentException>(() => new SesiKartu("x", new List<Butir>())), "sesi tanpa kartu ditolak");

// NamaSamaran: bawaan, UbahNamaSamaran, persistensi, dan penolakan input kosong
var memoriProfil = new PenyimpananMemori();
var jamProfil = new JamTetap(new DateOnly(2026, 12, 1));
var pengelolaProfil = new PengelolaPengulangan(jamProfil, kartu);
var progresProfil = new ProgresPemain(memoriProfil, pengelolaProfil);
progresProfil.Muat();
Cek(progresProfil.NamaSamaran == ProgresPemain.NamaSamaranBawaan && progresProfil.HariBeruntun == 0 && progresProfil.TanggalTerakhirAktif is null, "profil awal: nama samaran bawaan dan hari beruntun 0");
progresProfil.UbahNamaSamaran("  Budi  ");
Cek(progresProfil.NamaSamaran == "Budi", "UbahNamaSamaran merapikan spasi di tepi");
Cek(Melempar<ArgumentException>(() => progresProfil.UbahNamaSamaran("")) && progresProfil.NamaSamaran == "Budi", "UbahNamaSamaran menolak string kosong tanpa mengubah nama");
Cek(Melempar<ArgumentException>(() => progresProfil.UbahNamaSamaran("   ")) && progresProfil.NamaSamaran == "Budi", "UbahNamaSamaran menolak spasi saja tanpa mengubah nama");
Cek(Melempar<ArgumentException>(() => progresProfil.UbahNamaSamaran(null!)) && progresProfil.NamaSamaran == "Budi", "UbahNamaSamaran menolak null tanpa mengubah nama");

var progresProfilMuat = new ProgresPemain(memoriProfil, new PengelolaPengulangan(jamProfil, kartu));
progresProfilMuat.Muat();
Cek(progresProfilMuat.NamaSamaran == "Budi", "nama samaran pulih setelah muat ulang");

// HariBeruntun: siklus harian, tidak ganda di hari yang sama, putus saat terlewat, dan jam mundur
var hari1 = new DateOnly(2026, 12, 1);
var jamStreak = new JamTetap(hari1);
var memoriStreak = new PenyimpananMemori();
var progresStreak = new ProgresPemain(memoriStreak, new PengelolaPengulangan(jamStreak, kartu));
progresStreak.Muat();
progresStreak.UbahNamaSamaran("Sari");

var sesiS1 = new SesiKartu("s.1", kartu);
progresStreak.Pantau(sesiS1);
sesiS1.Balik(); sesiS1.Nilai(TingkatIngat.Ingat);
Cek(progresStreak.HariBeruntun == 0 && progresStreak.TanggalTerakhirAktif is null, "HariBeruntun tidak naik di tengah sesi sebelum selesai");
sesiS1.Balik(); sesiS1.Nilai(TingkatIngat.Ingat);
sesiS1.Balik(); sesiS1.Nilai(TingkatIngat.Ingat);
Cek(progresStreak.HariBeruntun == 1 && progresStreak.TanggalTerakhirAktif == hari1, "sesi selesai hari 1: HariBeruntun menjadi 1");

var sesiS1Ulang = new SesiKartu("s.1", kartu);
progresStreak.Pantau(sesiS1Ulang);
foreach (var _ in kartu) { sesiS1Ulang.Balik(); sesiS1Ulang.Nilai(TingkatIngat.Ingat); }
Cek(progresStreak.HariBeruntun == 1, "sesi kedua pada hari yang sama tidak menggandakan HariBeruntun");

jamStreak.Majukan(1);
var hari2 = jamStreak.HariIni;
Cek(progresStreak.HariBeruntun == 1, "hari ke-2 sebelum sesi: HariBeruntun masih 1");
var sesiS2 = new SesiKartu("s.1", kartu);
progresStreak.Pantau(sesiS2);
foreach (var _ in kartu) { sesiS2.Balik(); sesiS2.Nilai(TingkatIngat.Ingat); }
Cek(progresStreak.HariBeruntun == 2 && progresStreak.TanggalTerakhirAktif == hari2, "sesi selesai hari ke-2: HariBeruntun menjadi 2");

var progresStreakMuat = new ProgresPemain(memoriStreak, new PengelolaPengulangan(jamStreak, kartu));
progresStreakMuat.Muat();
Cek(progresStreakMuat.HariBeruntun == 2 && progresStreakMuat.NamaSamaran == "Sari" && progresStreakMuat.TanggalTerakhirAktif == hari2, "HariBeruntun dan NamaSamaran pulih setelah muat ulang");

jamStreak.Majukan(2);
var hari4 = jamStreak.HariIni;
Cek(progresStreak.HariBeruntun == 0, "melewatkan satu hari penuh memutus HariBeruntun menjadi 0");
var sesiS4 = new SesiKartu("s.1", kartu);
progresStreak.Pantau(sesiS4);
foreach (var _ in kartu) { sesiS4.Balik(); sesiS4.Nilai(TingkatIngat.Ingat); }
Cek(progresStreak.HariBeruntun == 1 && progresStreak.TanggalTerakhirAktif == hari4, "sesi setelah terputus memulai ulang HariBeruntun dari 1");

jamStreak.Majukan(-1);
Cek(progresStreak.HariBeruntun == 1, "jam sistem mundur tidak memutus HariBeruntun");
var sesiS3 = new SesiKartu("s.1", kartu);
progresStreak.Pantau(sesiS3);
foreach (var _ in kartu) { sesiS3.Balik(); sesiS3.Nilai(TingkatIngat.Ingat); }
Cek(progresStreak.HariBeruntun == 1 && progresStreak.TanggalTerakhirAktif == hari4, "sesi saat jam mundur menjaga HariBeruntun dan TanggalTerakhirAktif");

// Kompatibilitas data JSON lama (M2) tanpa NamaSamaran, HariBeruntun, atau TanggalTerakhirAktif
var memoriLama = new PenyimpananMemori();
memoriLama.Simpan("mathflash.progres", "{\"PersenTerbaik\":{\"k\":80},\"Jadwal\":{}}");
var progresLama = new ProgresPemain(memoriLama, new PengelolaPengulangan(jamProfil, kartu));
progresLama.Muat();
Cek(progresLama.PersenTerbaik("k") == 80 && progresLama.NamaSamaran == ProgresPemain.NamaSamaranBawaan && progresLama.HariBeruntun == 0 && progresLama.TanggalTerakhirAktif is null, "data progres M2 tanpa kolom baru tetap terbaca dengan nilai bawaan");

// TantanganHarian, PapanPeringkat, dan EntriPeringkat (Isham)
BankKartu BuatBankUji()
{
    var bankUji = new BankKartu();
    var topikA = new Topik("topik-a", "Topik A");
    var levelA = new Level(1);
    for (int i = 1; i <= 12; i++) levelA.TambahButir(new KartuUji($"a{i:00}"));
    topikA.TambahLevel(levelA);
    var topikB = new Topik("topik-b", "Topik B");
    var levelB = new Level(1);
    for (int i = 1; i <= 4; i++) levelB.TambahButir(new KartuUji($"b{i:00}"));
    topikB.TambahLevel(levelB);
    bankUji.CariDek(5)!.TambahTopik(topikA);
    bankUji.CariDek(9)!.TambahTopik(topikB);
    return bankUji;
}

void SelesaikanSesi(SesiKartu s, TingkatIngat tingkat)
{
    while (!s.Selesai) { s.Balik(); s.Nilai(tingkat); }
}

var bankTh = BuatBankUji();
var kartuTh = bankTh.DaftarDek.SelectMany(d => d.DaftarTopik).SelectMany(t => t.DaftarLevel).SelectMany(l => l.DaftarButir).ToList();
var jamTh = new JamTetap(new DateOnly(2026, 12, 10));
var pengelolaTh = new PengelolaPengulangan(jamTh, kartuTh);
var progresTh = new ProgresPemain(new PenyimpananMemori(), pengelolaTh);
progresTh.Muat();
var tantangan = new TantanganHarian(bankTh, pengelolaTh, jamTh);

Cek(!tantangan.BisaDimulai && tantangan.KartuHariIni().Count == 0, "tantangan harian: belum bisa dimulai sebelum ada kartu yang dinilai");
Cek(Melempar<InvalidOperationException>(() => tantangan.BuatSesi()), "tantangan harian: BuatSesi ditolak bila belum ada topik yang dipelajari");

var sesiTh = new SesiKartu("topik-a.level1", kartuTh.Where(k => k.Id.StartsWith("a")));
progresTh.Pantau(sesiTh);
SelesaikanSesi(sesiTh, TingkatIngat.Ingat);

var hariIniTh = tantangan.KartuHariIni();
Cek(tantangan.BisaDimulai, "tantangan harian: bisa dimulai setelah ada kartu yang dinilai");
Cek(hariIniTh.Count == TantanganHarian.JumlahKartu, "tantangan harian: berisi paling banyak 10 kartu");
Cek(hariIniTh.All(k => k.Id.StartsWith("a")), "tantangan harian: hanya dari topik yang sudah dipelajari");
Cek(hariIniTh.Select(k => k.Id).Distinct().Count() == hariIniTh.Count, "tantangan harian: tidak ada kartu ganda");
Cek(hariIniTh.Select(k => k.Id).SequenceEqual(tantangan.KartuHariIni().Select(k => k.Id)), "tantangan harian: kartu sama sepanjang hari");
Cek(tantangan.Kunci == "tantangan-harian.2026-12-10", "tantangan harian: kunci memakai tanggal");

var kartuKemarin = hariIniTh.Select(k => k.Id).ToList();
jamTh.Majukan(1);
Cek(!kartuKemarin.SequenceEqual(tantangan.KartuHariIni().Select(k => k.Id)), "tantangan harian: kartu berganti di hari berikutnya");
jamTh.Majukan(-1);

var sesiTantangan = tantangan.BuatSesi();
Cek(sesiTantangan.JumlahKartu == 10 && sesiTantangan.Kunci == tantangan.Kunci, "tantangan harian: BuatSesi memakai kartu dan kunci hari ini");

var sesiThB = new SesiKartu("topik-b.level1", kartuTh.Where(k => k.Id.StartsWith("b")));
progresTh.Pantau(sesiThB);
SelesaikanSesi(sesiThB, TingkatIngat.Ragu);
var setelahDuaTopik = tantangan.KartuHariIni();
Cek(setelahDuaTopik.Count == 10 && setelahDuaTopik.All(k => k.Id.StartsWith("a") || k.Id.StartsWith("b")), "tantangan harian: tetap 10 kartu setelah topik kedua dipelajari");

// PapanPeringkat
var jamPp = new JamTetap(new DateOnly(2026, 12, 10));
var memoriPp = new PenyimpananMemori();
var pengelolaPp = new PengelolaPengulangan(jamPp, kartu);
var progresPp = new ProgresPemain(memoriPp, pengelolaPp);
progresPp.Muat();
var papan = new PapanPeringkat(jamPp, memoriPp, progresPp);

var susunan = papan.Susun();
Cek(susunan.Count == 1 + PapanPeringkat.JumlahRival, "papan: berisi pemain dan 3 rival");
Cek(susunan.Count(e => e.Pemain) == 1, "papan: tepat satu baris milik pemain");
Cek(susunan.Select(e => e.Nama).Distinct().Count() == susunan.Count, "papan: nama tidak ada yang kembar");
Cek(susunan.Where(e => !e.Pemain).All(e => PapanPeringkat.NamaDiizinkan(e.Nama)), "papan: nama rival berasal dari daftar nama samaran");
Cek(susunan.Select(e => e.Peringkat).SequenceEqual(new[] { 1, 2, 3, 4 }), "papan: peringkat 1 sampai 4 berurutan");
Cek(susunan.Zip(susunan.Skip(1)).All(p => p.First.HariBeruntun >= p.Second.HariBeruntun), "papan: urut dari hari beruntun terbanyak");
Cek(susunan.Select(e => (e.Nama, e.HariBeruntun)).SequenceEqual(papan.Susun().Select(e => (e.Nama, e.HariBeruntun))), "papan: susunan sama sepanjang hari");
Cek(papan.PeringkatPemain() == susunan.First(e => e.Pemain).Peringkat, "papan: PeringkatPemain cocok dengan susunan");

Cek(Melempar<ArgumentException>(() => papan.UbahNamaSamaran("Budi")) && progresPp.NamaSamaran == ProgresPemain.NamaSamaranBawaan, "papan: nama di luar daftar ditolak tanpa mengubah nama");
Cek(Melempar<ArgumentException>(() => papan.UbahNamaSamaran("")) && progresPp.NamaSamaran == ProgresPemain.NamaSamaranBawaan, "papan: nama kosong ditolak");
papan.UbahNamaSamaran("Kucing");
Cek(progresPp.NamaSamaran == "Kucing" && papan.Susun().Count(e => e.Nama == "Kucing") == 1, "papan: nama dari daftar diterima dan rival tidak memakai nama yang sama");
Cek(Melempar<ArgumentException>(() => new EntriPeringkat(" ", 1, false)) && Melempar<ArgumentOutOfRangeException>(() => new EntriPeringkat("Kucing", -1, false)), "entri: nama kosong dan hari beruntun negatif ditolak");

Cek(!new EntriPeringkat("Kucing", 1, false).Main && new EntriPeringkat("Kucing", 1, false, true).Main, "entri: Main bernilai false bila tidak diisi");

// Event RekorBaru
var rekorDiterima = new List<RekorBaruEventArgs>();
papan.RekorBaru += (_, e) => rekorDiterima.Add(e);
var sesiPp1 = new SesiKartu("pp.1", kartu);
progresPp.Pantau(sesiPp1);
papan.Pantau(sesiPp1);
Cek(rekorDiterima.Count == 0, "RekorBaru: tidak dilempar sebelum sesi selesai");

Cek(papan.HariIni == jamPp.HariIni && !papan.Susun().First(e => e.Pemain).Main, "papan: HariIni mengikuti jam, dan pemain belum ditandai main sebelum sesi selesai");

SelesaikanSesi(sesiPp1, TingkatIngat.Ingat);
Cek(rekorDiterima.Count == 1 && rekorDiterima[0].HariBeruntun == 1 && rekorDiterima[0].RekorSebelumnya == 0 && papan.RekorHariBeruntun == 1, "RekorBaru: dilempar saat hari beruntun pertama tercapai");

Cek(papan.Susun().First(e => e.Pemain).Main, "papan: pemain ditandai sudah main setelah menyelesaikan sesi hari ini");

var sesiPp2 = new SesiKartu("pp.2", kartu);
progresPp.Pantau(sesiPp2);
papan.Pantau(sesiPp2);
SelesaikanSesi(sesiPp2, TingkatIngat.Ingat);
Cek(rekorDiterima.Count == 1, "RekorBaru: tidak dilempar lagi untuk sesi kedua di hari yang sama");

jamPp.Majukan(1);
var sesiPp3 = new SesiKartu("pp.3", kartu);
progresPp.Pantau(sesiPp3);
papan.Pantau(sesiPp3);
SelesaikanSesi(sesiPp3, TingkatIngat.Lupa);
Cek(rekorDiterima.Count == 2 && rekorDiterima[1].HariBeruntun == 2 && rekorDiterima[1].RekorSebelumnya == 1, "RekorBaru: dilempar saat hari beruntun melampaui rekor");

var papanBaru = new PapanPeringkat(jamPp, memoriPp, progresPp);
Cek(papanBaru.RekorHariBeruntun == 2, "papan: rekor pulih dari penyimpanan");

jamPp.Majukan(3);
Cek(progresPp.HariBeruntun == 0, "papan: hari beruntun terputus setelah melewatkan hari");
var rekorSetelahPutus = new List<RekorBaruEventArgs>();
papanBaru.RekorBaru += (_, e) => rekorSetelahPutus.Add(e);
var sesiPp4 = new SesiKartu("pp.4", kartu);
progresPp.Pantau(sesiPp4);
papanBaru.Pantau(sesiPp4);
SelesaikanSesi(sesiPp4, TingkatIngat.Ingat);
Cek(rekorSetelahPutus.Count == 0 && papanBaru.RekorHariBeruntun == 2, "RekorBaru: tidak dilempar bila hari beruntun baru masih di bawah rekor lama");

var memoriRusak = new PenyimpananMemori();
memoriRusak.Simpan("mathflash.papan", "bukan json");
var papanRusak = new PapanPeringkat(jamPp, memoriRusak, progresPp);
Cek(papanRusak.RekorHariBeruntun == 0, "papan: data rekor rusak dimulai dari 0 tanpa melempar galat");
Cek(Melempar<ArgumentNullException>(() => new PapanPeringkat(jamPp, memoriPp, null!)) && Melempar<ArgumentNullException>(() => new TantanganHarian(null!, pengelolaPp, jamPp)), "papan dan tantangan: dependensi null ditolak");

// Pemeriksaan kelengkapan dan keunikan kartu di IsiBankKartu
var bankLengkap = IsiBankKartu.Buat();
var semuaIdKartu = bankLengkap.DaftarDek
    .SelectMany(d => d.DaftarTopik)
    .SelectMany(t => t.DaftarLevel)
    .SelectMany(l => l.DaftarButir)
    .Select(b => b.Id)
    .ToList();
Cek(semuaIdKartu.Distinct(StringComparer.Ordinal).Count() == semuaIdKartu.Count, "IsiBankKartu: seluruh Id kartu unik");

var dek9 = bankLengkap.CariDek(9);
var topikTranslasi = dek9?.DaftarTopik.FirstOrDefault(t => t.Kode == "translasi-refleksi-kelas9");
var topikRotasi = dek9?.DaftarTopik.FirstOrDefault(t => t.Kode == "rotasi-dilatasi-kekongruenan-kelas9");
Cek(topikTranslasi is not null && topikTranslasi.DaftarLevel.Count == 3 && topikTranslasi.DaftarLevel.All(l => l.DaftarButir.Count == 8),
    "IsiBankKartu: topik translasi-refleksi-kelas9 punya 3 level masing-masing 8 kartu (24 kartu)");
Cek(topikRotasi is not null && topikRotasi.DaftarLevel.Count == 3 && topikRotasi.DaftarLevel.All(l => l.DaftarButir.Count == 6),
    "IsiBankKartu: topik rotasi-dilatasi-kekongruenan-kelas9 punya 3 level masing-masing 6 kartu (18 kartu)");  
var topikLingkaran = dek9?.DaftarTopik.FirstOrDefault(t => t.Kode == "lingkaran");
Cek(topikLingkaran is not null && topikLingkaran.DaftarLevel.Count == 3 && topikLingkaran.DaftarLevel.All(l => l.DaftarButir.Count == 6),
    "IsiBankKartu: topik lingkaran punya 3 level masing-masing 6 kartu (18 kartu)");
var topikSisiDatar = dek9?.DaftarTopik.FirstOrDefault(t => t.Kode == "bangun-ruang-sisi-datar");
Cek(topikSisiDatar is not null && topikSisiDatar.DaftarLevel.Count == 3 && topikSisiDatar.DaftarLevel.All(l => l.DaftarButir.Count == 7),
    "IsiBankKartu: topik bangun-ruang-sisi-datar punya 3 level masing-masing 7 kartu (21 kartu)");
var topikSisiLengkung = dek9?.DaftarTopik.FirstOrDefault(t => t.Kode == "bangun-ruang-sisi-lengkung");
Cek(topikSisiLengkung is not null && topikSisiLengkung.DaftarLevel.Count == 3 && topikSisiLengkung.DaftarLevel.All(l => l.DaftarButir.Count == 4),
    "IsiBankKartu: topik bangun-ruang-sisi-lengkung punya 3 level masing-masing 4 kartu (12 kartu)");
var kartuBaru = new[] { topikTranslasi, topikRotasi }
    .Where(t => t is not null)
    .SelectMany(t => t!.DaftarLevel)
    .SelectMany(l => l.DaftarButir)
    .ToList();
Cek(kartuBaru.Count == 42 && kartuBaru.All(b => !string.IsNullOrWhiteSpace(b.TampilBelakang()) && !string.IsNullOrWhiteSpace(b.UmpanBalik(TingkatIngat.Lupa))),
    "IsiBankKartu: 42 kartu baru kelas 9 memiliki TampilBelakang dan UmpanBalik tidak kosong");

Console.WriteLine(gagal == 0 ? "\nSemua pemeriksaan lulus." : $"\n{gagal} pemeriksaan gagal.");
return gagal == 0 ? 0 : 1;

class PenyimpananUji : IPenyimpanan
{
    public string? Isi { get; set; }
    public string? Muat(string kunci) => Isi;
    public void Simpan(string kunci, string nilai) => Isi = nilai;
}

class KartuUji : Butir
{
    public KartuUji(string id) : base(id, "depan", "nama", "rumus", 1) { }
    public override string TampilBelakang() => "belakang";
}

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

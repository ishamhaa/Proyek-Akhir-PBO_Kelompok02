# Mathflash: Aplikasi Flashcard Pengulangan Berjarak untuk Penguasaan Rumus Matematika Kelas 5 SD dan Kelas 9 SMP

**Nomor Kelompok:** kel02

Mathflash adalah aplikasi pembelajaran desktop Windows luring untuk membantu siswa kelas 5 SD dan kelas 9 SMP menghafal dan memahami penerapan rumus matematika. Aplikasi ini memadukan metode flashcard pengulangan berjarak (*spaced repetition*) ala Anki dengan papan peringkat tantangan harian lokal, serta menyediakan umpan balik ringkas setiap kali siswa menilai ingatannya. Pendekatan ini dirancang untuk mengatasi kesulitan mengingat rumus, kejenuhan membaca penjelasan panjang, dan rasa cemas saat membuat kesalahan, sekaligus menjaga motivasi belajar mandiri melalui unsur kompetitif.

## Tautan

- Repositori proyek: https://github.com/ishamhaa/Proyek-Akhir-PBO_Kelompok02
- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): https://github.com/ishamhaa/proyek-akhir-pbo_kelompok02/releases/tag/v0.1.0-kerangka (pos M1: masih berisi kerangka)

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| Isham Hawali Arijuddin | 5025251079 | ishamhaa |
| Rizqi Ardiansyah Putra Pratama | 5025251211 | Ciko1140 |
| Wistara Banyu Kayana | 5025251098 | wistarabanyukayana |

## Ide dan pembeda

- Ide dalam satu kalimat: Mathflash adalah aplikasi desktop Windows luring yang memadukan flashcard pengulangan berjarak (*spaced repetition*) ala Anki, umpan balik ringkas setelah siswa menilai ingatannya, dan papan peringkat tantangan harian lokal agar siswa kelas 5 SD dan kelas 9 SMP dapat langsung memasang dan memakainya untuk menghafal serta memahami penerapan rumus matematika.
- Apa yang membuatnya berbeda dari aplikasi serupa lain:
  - **Langsung pasang dan pakai (*plug-and-play*):** Dirancang agar siswa dan guru cukup memasang atau mengekstrak aplikasi lalu langsung memakainya secara luring tanpa akun, internet, atau konfigurasi dek manual seperti pada aplikasi flashcard umum.
  - **Fokus hafalan sekaligus pemahaman penerapan rumus:** Ditujukan khusus untuk semua rumus wajib matematika kelas 5 dan kelas 9 beserta penerapannya, bukan sekadar kuis pilihan ganda biasa atau hafalan pasif.
  - **Umpan balik ringkas tanpa nilai salah:** Siswa menilai ingatannya sendiri (Lupa, Ragu, Ingat), lalu mendapat penjelasan singkat, sehingga tidak jenuh membaca materi panjang dan tidak cemas saat lupa.
  - **Papan peringkat tantangan harian lokal:** Menghadirkan unsur kompetitif lokal tanpa server untuk menjaga motivasi belajar mandiri siswa.

## Untuk guru

- Mata pelajaran dan jenjang: Matematika, SD/MI kelas 5 (Fase C) dan SMP/MTs kelas 9 (Fase D), Kurikulum Merdeka.
- Tujuan belajar:
  1. Siswa dapat menuliskan rumus yang dipelajari dan menjelaskan arti setiap simbolnya (mis. pada V = π × r² × t, r adalah jari-jari alas tabung).
  2. Siswa dapat memilih dan memakai rumus yang tepat untuk menyelesaikan soal hitungan dan soal cerita sederhana.
  3. Siswa dapat menjelaskan alasan memilih rumus dan mengenali kesalahan dalam pengerjaannya dengan mencocokkan langkah di sisi belakang kartu.
- Cakupan materi (dan sumber rujukannya): semua rumus wajib kelas 5 (luas bangun datar, keliling lingkaran dan volume, sudut bangun datar, rata-rata dan kepadatan) dan kelas 9 (lingkaran, bangun ruang sisi datar dan sisi lengkung, transformasi geometri, peluang). Tiap topik memiliki 3 level kartu: (1) Kenali Rumus, (2) Arti dan Alasan, (3) Contoh Pakai (hitungan singkat atau soal cerita); 57 kartu inti lalu 90 kartu tambahan. Rujukan: buku teks utama Kurikulum Merdeka (Pusat Perbukuan) di [SIBI Kemendikdasmen](https://buku.kemendikdasmen.go.id/katalog/buku-kurikulum-merdeka): *Belajar Bersama Temanmu Matematika untuk Sekolah Dasar Kelas V* Volume 1 (ISBN 978-602-244-812-9) dan Volume 2 (ISBN 978-602-244-813-6), serta [*Matematika untuk SMP/MTs Kelas IX*](https://buku.kemendikdasmen.go.id/katalog/matematika-untuk-smpmts-kelas-ix) Bab II-IV (ISBN 978-602-427-918-9). Setiap kartu dicek silang oleh anggota lain, dan divalidasi guru matematika bila bersedia.
- Cara menjalankan dan memakai:
  1. Unduh berkas zip dari tautan **Paket rilis** di atas, lalu ekstrak ke satu folder.
  2. Jalankan `Aplikasi.exe` (Windows 10/11, tidak perlu memasang .NET atau Visual Studio).
  3. (Alur yang direncanakan; paket pos M1 masih berupa kerangka.) Di Beranda, pilih tab Kelas 5 atau Kelas 9 dan satu topik, lalu mulai dari Level 1. Tekan "Balik kartu", lalu pilih Lupa, Ragu, atau Ingat.
  4. Lanjutkan ke Level 2 dan 3. Sisi belakang kartu Level 3 memuat yang diketahui, alasan memilih rumus, langkah, dan jawabannya.
  5. Tombol "Ulang sekarang" di Beranda memunculkan kartu yang waktunya diulang. "Tantangan harian" berisi 10 kartu acak dengan papan peringkat hari beruntun di komputer ini.
  6. Progres tersimpan otomatis di `%AppData%\Mathflash\progres.json`. Tidak ada akun, internet, atau data pribadi.

## Rancangan

Jelaskan singkat arsitektur aplikasi dan pola desain yang dipakai (mis. Strategy untuk penilaian). Tempel diagram kelas (Mermaid)
yang cocok dengan kode.

Rancangan awal (pos M1, akan disesuaikan dengan kode):

- Proyek **Logika** memuat seluruh aturan: isi pelajaran (`BankKartu` → `Dek` → `Topik` → `Level` → `Butir`), penilaian ingatan, penjadwalan ulang kartu, tantangan harian, papan peringkat, dan progres. Logika tidak merujuk Windows Forms. Waktu dan penyimpanan masuk lewat interface `IJam` dan `IPenyimpanan`.
- Proyek **Aplikasi** berisi satu `FormUtama` yang menukar satu UserControl per layar (Beranda, Level, Kartu, Hasil, Peringkat, Cara Pakai), plus `JamSistem` dan `PenyimpananBerkas` (JSON di `%AppData%\Mathflash`).
- Pola desain: **polimorfisme** lewat `Butir.TampilBelakang()` dan `UmpanBalik()` pada tiga jenis kartu (`KartuRumus`, `KartuSimbol`, `KartuContoh`), **Observer** lewat event (`SesiKartu.KartuDinilai`, `SesiKartu.SesiSelesai`, `PapanPeringkat.RekorBaru`) yang dilanggan `PengelolaPengulangan`, `ProgresPemain`, dan form.

```mermaid
classDiagram
    direction TB
    class Butir {
      <<abstract>>
      +string Id
      +string Depan
      +string NamaRumus
      +string Rumus
      +int NomorLevel
      +bool SudahDibalik
      +Balik()
      +Nilai(TingkatIngat)
      +TampilBelakang()* string
      +UmpanBalik(TingkatIngat) string
    }
    class TingkatIngat {
      <<enumeration>>
      Lupa
      Ragu
      Ingat
    }
    class IJam {
      <<interface>>
      +HariIni DateOnly
    }
    class IPenyimpanan {
      <<interface>>
      +Simpan(kunci, teks)
      +Muat(kunci) string
    }
    class KartuRumus
    class KartuSimbol {
      +string ArtiSimbol
      +string Alasan
    }
    class KartuContoh {
      +string Diketahui
      +string AlasanRumus
      +IReadOnlyList~string~ Langkah
      +string Jawaban
    }
    class Level {
      +int Nomor
      +Bintang(persenIngat) int
    }
    class SesiKartu {
      +Balik()
      +Nilai(TingkatIngat)
      +event KartuDinilai
      +event SesiSelesai
    }
    class PengelolaPengulangan {
      +Pantau(SesiKartu)
      +JumlahJatuhTempo() int
      +KartuHariIni() IReadOnlyList~Butir~
    }
    class JadwalKartu {
      +int Kotak
      +DateOnly JatuhTempo
      +Terapkan(TingkatIngat, DateOnly)
    }
    class TantanganHarian {
      +BuatSesi() SesiKartu
    }
    class PapanPeringkat {
      +event RekorBaru
    }
    class EntriPeringkat {
      +string NamaSamaran
      +int HariBeruntun
    }
    class ProgresPemain {
      +string NamaSamaran
      +int HariBeruntun
      +Muat()
      +UbahNamaSamaran(nama)
      +PersenTerbaik(kunciSesi) int
      +MulaiTransaksi() TransaksiProgres
    }
    class TransaksiProgres {
      <<IDisposable>>
      +Dispose()
    }
    class PenilaianTidakValidException {
      <<exception>>
    }
    class DataProgresRusakException {
      <<exception>>
    }
    Butir <|-- KartuRumus
    Butir <|-- KartuSimbol
    Butir <|-- KartuContoh
    BankKartu *-- Dek
    Dek *-- Topik
    Topik *-- Level
    Level *-- Butir
    SesiKartu --> Butir : memakai
    Butir ..> TingkatIngat : dinilai dengan
    PengelolaPengulangan *-- JadwalKartu
    PengelolaPengulangan --> IJam
    PengelolaPengulangan ..> SesiKartu : langganan KartuDinilai
    TantanganHarian --> BankKartu
    TantanganHarian --> IJam
    TantanganHarian ..> SesiKartu : membuat
    PapanPeringkat *-- EntriPeringkat
    ProgresPemain --> IPenyimpanan
    ProgresPemain --> PengelolaPengulangan : menyimpan jadwal
    ProgresPemain ..> SesiKartu : langganan SesiSelesai
    ProgresPemain ..> TransaksiProgres : membuat
    IJam <|.. JamSistem
    IJam <|.. JamTetap
    IPenyimpanan <|.. PenyimpananBerkas
    IPenyimpanan <|.. PenyimpananMemori
    Butir ..> PenilaianTidakValidException : melempar
    ProgresPemain ..> DataProgresRusakException : melempar
```

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
dotnet run --project tests/Logika.Cek # memeriksa logika inti tanpa tampilan
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | sebagian | Ide, proposal, dan alur belajar utama (Beranda, Level, Kartu, Hasil, Cara Pakai) berjalan; isi kelas 5 lengkap (14 rumus × 3 level = 42 kartu) dan kelas 9 bertambah Peluang (12 kartu), Lingkaran L1 (6 kartu), serta Transformasi Geometri & Kekongruenan (42 kartu); `PeringkatView`, sisa isi kelas 9 (Lingkaran L2–L3 dan Bangun Ruang), uji coba ≥ 3 pengguna, dan paket rilis final masih tersisa |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | Seluruh kelas di `Logika` sudah ada dan teruji: `Butir` (abstract), `KartuRumus`/`KartuSimbol`/`KartuContoh`, `BankKartu`/`Dek`/`Topik`/`Level` (`Level.Bintang`), `JadwalKartu`, `SesiKartu`, `PengelolaPengulangan`, `ProgresPemain`, `TantanganHarian`, `PapanPeringkat`, `EntriPeringkat`, `IJam` (`JamTetap`, `JamSistem`), `IPenyimpanan` (`PenyimpananMemori`, `PenyimpananBerkas`), `TransaksiProgres` (`IDisposable`), `PenilaianTidakValidException`, `DataProgresRusakException` |
| K6 | Event | sebagian | `SesiKartu.KartuDinilai` dan `SesiKartu.SesiSelesai` sudah terpasang di `KartuView`, `PengelolaPengulangan`, dan `ProgresPemain`; `PapanPeringkat.RekorBaru` sudah ada dan teruji di `tests/Logika.Cek`, tinggal dihubungkan ke `PeringkatView` |
| K7 | Logika murni | selesai | Proyek `Logika` tidak merujuk Windows Forms; waktu lewat `IJam`, penyimpanan lewat `IPenyimpanan`. `dotnet run --project tests/Logika.Cek` memverifikasi seluruh alur logika (sesi, jadwal Leitner, simpan/muat, data rusak, `HariBeruntun`, `TantanganHarian`, `PapanPeringkat`, kelengkapan dan keunikan ID kartu) |

## Yang belum selesai

- Layar `PeringkatView` dan penyambungan `TantanganHarian` / `PapanPeringkat` (`RekorBaru`) di `FormUtama` dan `BerandaView`.
- Sisa isi pelajaran kelas 9: Lingkaran Level 2–3 serta topik Bangun Ruang Sisi Datar dan Bangun Ruang Sisi Lengkung.
- Validasi isi: cek silang seluruh kartu ke buku teks Kelas V dan Kelas IX oleh anggota lain, dan oleh guru matematika bila bersedia.
- Uji coba pengguna nyata pada minimal 3 pengguna sasaran beserta minimal 3 perbaikan dari temuan.
- Paket rilis final (`win-x64` zip di GitHub Releases) dan **Laporan Akhir** (batas akhir Minggu, 13 Desember 2026).

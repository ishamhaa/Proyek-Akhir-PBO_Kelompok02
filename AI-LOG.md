# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1: Wistara Banyu Kayana (akun GitHub: wistarabanyukayana)

| Tanggal | Alat | Prompt (ringkas) | Bagian yang dipakai | Yang diubah atau diperiksa sendiri |
|---|---|---|---|---|
| 21 November 2026 | Claude | Membuat mockup tampilan Mathflash dari ide proposal (mudah dipakai, mudah dipahami, mudah dibuat di Windows Forms) | Mockup layar Beranda, Pilih Level, Kartu Rumus, Latihan Soal, Umpan Balik, Hasil, Cara Pakai, Papan Peringkat | Menandai data yang berasal dari Logika; meminta tambahan papan peringkat lokal agar sesuai ide; label "komputer" pada rival dihapus |
| 22 November 2026 | Claude | Membuat wireframe dan memindahkan mockup ke Figma | Wireframe WF1-WF5 di proposal, berkas Figma | Dipakai sebagai acuan desain, bukan kode |
| 22 November 2026 | Claude | Merapikan proposal bagian A, B2, D, E, F, H, I berdasarkan mockup, hasil wawancara, dan Requirement | Draf ringkasan, rancangan kelas awal, pemetaan K1-K7, diagram kelas, pembagian tugas, risiko | Data narasumber dan persona dari kelompok; pembagian tugas disesuaikan dengan peran dan disepakati kelompok |
| 22 November 2026 | Claude (faster-whisper) | Mentranskripsi rekaman wawancara N3 dan meringkas transkrip N1-N3 untuk Lampiran 2 | Transkrip ringkas, log wawancara, catatan per narasumber | Dicocokkan ulang dengan rekaman dan transkrip Zoom; kutipan yang tidak ada di rekaman diganti dengan kutipan asli |
| 22 November 2026 | Claude | Memeriksa isi repo untuk pos M1 dan mengisi README | Isi README (identitas, untuk guru, rancangan, status) | Diperiksa sebelum commit; rancangan akan disesuaikan dengan kode |
| 24 November 2026 | Claude | Menyederhanakan rancangan menjadi kartu saja untuk kelas 5 dan kelas 9, lalu memperbarui proposal, diagram kelas, wireframe, dan README | Daftar rumus per topik, rancangan tiga jenis kartu, diagram kelas, wireframe WF1-WF5, suntingan proposal dan README | Keputusan perubahan (hapus soal pilihan ganda, kelas 5 dan 9, nama Tantangan Harian dan PengelolaPengulangan, rumus utama di awal sisi belakang) dari saya; daftar rumus dicek ke daftar isi buku Kelas V dan Kelas IX; proposal dibaca ulang setelah disunting |

## Anggota 2: Isham Hawali Arijuddin (akun GitHub: ishamhaa)

| Tanggal | Alat | Prompt (ringkas) | Bagian yang dipakai | Yang diubah atau diperiksa sendiri |
|---|---|---|---|---|
| 30 November 2026 | Claude | Memeriksa isi repo dan riwayat git, lalu menyusun rencana mengejar pos M2 yang terlewat | Urutan pengerjaan minggu ini, pembagian langkah per anggota, dan keputusan memotong ruang lingkup M2 menjadi satu topik Level 1 | Temuan dicek ulang sendiri lewat `git log` dan `git status`; keputusan memotong ruang lingkup diambil sendiri setelah membaca Requirement bagian Jadwal baris M2 dan Proposal D4 (Tantangan Harian berprioritas Tambahan) |
| 30 November 2026 | Claude | Menanyakan cara merge PR Wistara, galat `cannot lock ref` saat membuat branch, dan masalah akhir baris CRLF | Perintah git yang dijalankan: `checkout main`, `pull`, pembuatan branch `isham-m2-layar`, setelan `core.autocrlf` | Semua perintah dijalankan sendiri dan hasilnya diperiksa dengan `git status` dan `git branch`; nama branch diubah dari `isham/m2-layar` menjadi `isham-m2-layar` karena bentrok dengan branch `isham` yang sudah ada |
| 30 November 2026 | Claude | Meminta draf struktur `FormUtama` sebagai shell penukar UserControl dan `BerandaView` sesuai Proposal D2 baris 1 | Kerangka `FormUtama.cs` dan `BerandaView.cs`: pola penukaran layar, event `TopikDipilih`, method `TambahKartuTopik` | Draf dipakai apa adanya tanpa perubahan; dijalankan dengan dotnet run dan tampilannya diperiksa, tiga kartu topik muncul dan bisa diklik. |
| 1 Desember 2026 | Claude | Meminta pemeriksaan PR #6 Rizqi dan draf komentar review | Isi komentar review: catatan bahwa K1 tertutup lewat `private set`, permintaan `KartuRumus` sebagai turunan `Butir`, dan perbaikan indentasi `Nilai()`/`UmpanBalik()` | Kode Rizqi dibaca sendiri di tab Files changed sebelum approve; komentar dipendekkan dengan bahasa sendiri saat ditempel |
| 5 Desember 2026 | Claude | Memeriksa progres terakhir seluruh repo dan menilai kesiapan pos M3 | Ringkasan status K1-K7 dan P1-P7, daftar yang belum ada (`LevelView`, `HasilView`, `BantuanView`, isi kartu), dan urutan prioritas menjelang M3 | Status dicek ulang sendiri lewat riwayat commit di GitHub; keputusan mendahulukan alur belajar yang bisa dijalankan diambil sendiri |
| 5 Desember 2026 | Claude | Menanyakan galat MSB4062 saat `dotnet build` | Diagnosis bahwa galat berasal dari ekstensi C# Dev Kit VS Code yang menuntut .NET 10, bukan dari kode proyek, serta cara menjalankan build di luar terminal VS Code | Dipastikan sendiri bahwa build berhasil setelah dijalankan dari PowerShell terpisah |
| 5 Desember 2026 | Claude | Meminta draf `KartuView` yang memakai `SesiKartu` milik Wistara, penyambungannya di `FormUtama`, dan isi kartu awal topik Lingkaran | `KartuView.cs` (langganan event `KartuDinilai` dan `SesiSelesai`, try/catch/finally saat menilai, pelepasan langganan di `Dispose`), method `TampilkanLevel` di `FormUtama.cs`, dan kerangka `IsiKartu.cs` | Dijalankan dengan `dotnet run` dan alurnya diperiksa dari Beranda sampai kotak hasil; keenam rumus Lingkaran dari draf dicocokkan sendiri ke buku Matematika Kelas IX sebelum dipakai |
| 5 Desember 2026 | Claude | Meminta `KartuView` disesuaikan dengan wireframe WF2 di proposal | Tata letak WF2: header Keluar/judul/Cara Pakai, bilah kemajuan, panel sisi depan dan sisi belakang yang bertukar mengikuti `SudahDibalik`, pengumpulan daftar kartu Lupa untuk WF4, serta event `KeluarDiminta` dan `CaraPakaiDiminta` | Dijalankan sendiri dengan `dotnet run` dan diperiksa perpindahan sisi depan–belakang serta bilah kemajuannya; usulan penampung topik sementara di `IsiKartu` sengaja tidak dipakai agar tidak menduplikasi `BankKartu`/`Dek`/`Topik` yang jadi bagian Rizqi |

## Anggota 3: Rizqi Ardiansyah Putra Pratama (akun GitHub: Ciko1140)

[Rizqi mengisi sendiri: tabel seperti di atas, atau tulis "tidak memakai AI".]

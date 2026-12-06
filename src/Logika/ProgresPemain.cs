using System.Text.Json;

namespace Logika;

/// <summary>
/// Progres belajar: persen ingat terbaik tiap sesi (level) dan jadwal ulang tiap kartu. Disimpan sebagai
/// JSON lewat <see cref="IPenyimpanan"/>, jadi Logika tidak tahu apakah itu berkas atau memori.
/// </summary>
public class ProgresPemain
{
    public const string NamaSamaranBawaan = "Pelajar";
    private const string Kunci = "mathflash.progres";

    private readonly IPenyimpanan penyimpanan;
    private readonly PengelolaPengulangan pengulangan;
    private readonly IJam jam;
    private readonly Dictionary<string, int> persenTerbaik = new();
    private string namaSamaran = NamaSamaranBawaan;
    private int hariBeruntunTersimpan;
    private DateOnly? tanggalTerakhirAktif;

    public ProgresPemain(IPenyimpanan penyimpanan, PengelolaPengulangan pengulangan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(pengulangan);

        this.penyimpanan = penyimpanan;
        this.pengulangan = pengulangan;
        jam = pengulangan.Jam;
    }

    public string NamaSamaran => namaSamaran;
    public DateOnly? TanggalTerakhirAktif => tanggalTerakhirAktif;

    /// <summary>
    /// Jumlah hari berturut-turut pemain menyelesaikan minimal satu sesi hingga hari ini atau kemarin.
    /// Bernilai 0 bila belum pernah menyelesaikan sesi atau sudah melewatkan minimal satu hari penuh.
    /// </summary>
    public int HariBeruntun
    {
        get
        {
            if (hariBeruntunTersimpan == 0 || tanggalTerakhirAktif is null)
            {
                return 0;
            }

            if (jam.HariIni.DayNumber - tanggalTerakhirAktif.Value.DayNumber > 1)
            {
                return 0;
            }

            return hariBeruntunTersimpan;
        }
    }

    /// <summary>Persen kartu Ingat terbaik pada sesi itu, 0 bila belum pernah diselesaikan.</summary>
    public int PersenTerbaik(string kunciSesi) =>
        persenTerbaik.TryGetValue(kunciSesi, out var persen) ? persen : 0;

    /// <summary>Mengubah nama samaran pemain (spasi di tepi dirapikan) lalu menyimpannya.</summary>
    public void UbahNamaSamaran(string nama)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nama);
        using var transaksi = MulaiTransaksi();
        namaSamaran = nama.Trim();
    }

    /// <summary>
    /// Memuat progres. Bila belum ada, mulai kosong. Bila data rusak, progres dikosongkan lalu
    /// <see cref="DataProgresRusakException"/> dilempar supaya tampilan bisa memberi tahu pengguna.
    /// </summary>
    public void Muat()
    {
        Kosongkan();

        var teks = penyimpanan.Muat(Kunci);
        if (teks is null)
        {
            return;
        }

        try
        {
            var data = JsonSerializer.Deserialize<DataProgres>(teks)
                ?? throw new JsonException("Data progres kosong.");

            if (string.IsNullOrWhiteSpace(data.NamaSamaran))
            {
                throw new JsonException("NamaSamaran tidak valid.");
            }

            if (data.HariBeruntun < 0)
            {
                throw new JsonException("HariBeruntun tidak boleh negatif.");
            }

            if ((data.HariBeruntun == 0) != (data.TanggalTerakhirAktif is null))
            {
                throw new JsonException("HariBeruntun dan TanggalTerakhirAktif tidak konsisten.");
            }

            var persen = data.PersenTerbaik ?? throw new JsonException("PersenTerbaik kosong.");
            var jadwal = data.Jadwal ?? throw new JsonException("Jadwal kosong.");
            var pulih = jadwal.Select(p =>
            {
                var d = p.Value ?? throw new JsonException("Jadwal kartu kosong.");
                return KeyValuePair.Create(p.Key, new JadwalKartu(d.Kotak, d.JatuhTempo));
            }).ToList();

            foreach (var (id, nilai) in persen)
            {
                if (nilai is < 0 or > 100)
                {
                    throw new JsonException("Persen di luar 0-100.");
                }

                persenTerbaik[id] = nilai;
            }

            pengulangan.Pulihkan(pulih);
            namaSamaran = data.NamaSamaran.Trim();
            hariBeruntunTersimpan = data.HariBeruntun;
            tanggalTerakhirAktif = data.TanggalTerakhirAktif;
        }
        catch (Exception e) when (e is JsonException or ArgumentException)
        {
            Kosongkan();
            throw new DataProgresRusakException("Data progres tidak bisa dibaca; progres dimulai dari awal.", e);
        }
    }

    public TransaksiProgres MulaiTransaksi() => new(Simpan);

    /// <summary>
    /// Memasang <see cref="PengelolaPengulangan"/> dan penyimpanan pada sesi: jadwal diperbarui lalu disimpan
    /// setiap kali kartu dinilai (progres tidak hilang bila aplikasi ditutup di tengah sesi), dan persen
    /// terbaik serta hari beruntun disimpan saat sesi selesai. Panggil satu kali per sesi; urutan pemasangan dijaga di sini.
    /// </summary>
    public void Pantau(SesiKartu sesi)
    {
        ArgumentNullException.ThrowIfNull(sesi);
        pengulangan.Pantau(sesi);
        sesi.KartuDinilai += (_, _) =>
        {
            using var transaksi = MulaiTransaksi();
        };
        sesi.SesiSelesai += (_, e) =>
        {
            using var transaksi = MulaiTransaksi();
            persenTerbaik[e.Kunci] = Math.Max(PersenTerbaik(e.Kunci), e.PersenIngat);
            CatatAktivitasHariIni();
        };
    }

    private void Kosongkan()
    {
        persenTerbaik.Clear();
        pengulangan.Pulihkan(Array.Empty<KeyValuePair<string, JadwalKartu>>());
        namaSamaran = NamaSamaranBawaan;
        hariBeruntunTersimpan = 0;
        tanggalTerakhirAktif = null;
    }

    private void CatatAktivitasHariIni()
    {
        var hariIni = jam.HariIni;
        if (tanggalTerakhirAktif is null || hariBeruntunTersimpan == 0)
        {
            hariBeruntunTersimpan = 1;
            tanggalTerakhirAktif = hariIni;
            return;
        }

        if (hariIni <= tanggalTerakhirAktif.Value)
        {
            return;
        }

        hariBeruntunTersimpan = hariIni.DayNumber - tanggalTerakhirAktif.Value.DayNumber == 1
            ? hariBeruntunTersimpan + 1
            : 1;
        tanggalTerakhirAktif = hariIni;
    }

    private void Simpan()
    {
        var data = new DataProgres
        {
            NamaSamaran = namaSamaran,
            HariBeruntun = hariBeruntunTersimpan,
            TanggalTerakhirAktif = tanggalTerakhirAktif,
            PersenTerbaik = new Dictionary<string, int>(persenTerbaik),
            Jadwal = pengulangan.Jadwal.ToDictionary(
                p => p.Key, p => new DataJadwal { Kotak = p.Value.Kotak, JatuhTempo = p.Value.JatuhTempo }),
        };
        penyimpanan.Simpan(Kunci, JsonSerializer.Serialize(data));
    }

    private class DataProgres
    {
        public string NamaSamaran { get; set; } = NamaSamaranBawaan;
        public int HariBeruntun { get; set; }
        public DateOnly? TanggalTerakhirAktif { get; set; }
        public Dictionary<string, int> PersenTerbaik { get; set; } = new();
        public Dictionary<string, DataJadwal> Jadwal { get; set; } = new();
    }

    private class DataJadwal
    {
        public int Kotak { get; set; }
        public DateOnly JatuhTempo { get; set; }
    }
}

using System.Text.Json;

namespace Logika;

/// <summary>
/// Progres belajar: persen ingat terbaik tiap sesi (level) dan jadwal ulang tiap kartu. Disimpan sebagai
/// JSON lewat <see cref="IPenyimpanan"/>, jadi Logika tidak tahu apakah itu berkas atau memori.
/// </summary>
public class ProgresPemain
{
    private const string Kunci = "mathflash.progres";

    private readonly IPenyimpanan penyimpanan;
    private readonly PengelolaPengulangan pengulangan;
    private readonly Dictionary<string, int> persenTerbaik = new();

    public ProgresPemain(IPenyimpanan penyimpanan, PengelolaPengulangan pengulangan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(pengulangan);

        this.penyimpanan = penyimpanan;
        this.pengulangan = pengulangan;
    }

    /// <summary>Persen kartu Ingat terbaik pada sesi itu, 0 bila belum pernah diselesaikan.</summary>
    public int PersenTerbaik(string kunciSesi) =>
        persenTerbaik.TryGetValue(kunciSesi, out var persen) ? persen : 0;

    /// <summary>
    /// Memuat progres. Bila belum ada, mulai kosong. Bila data rusak, progres dikosongkan lalu
    /// <see cref="DataProgresRusakException"/> dilempar supaya tampilan bisa memberi tahu pengguna.
    /// </summary>
    public void Muat()
    {
        persenTerbaik.Clear();
        pengulangan.Pulihkan(Array.Empty<KeyValuePair<string, JadwalKartu>>());

        var teks = penyimpanan.Muat(Kunci);
        if (teks is null)
        {
            return;
        }

        try
        {
            var data = JsonSerializer.Deserialize<DataProgres>(teks)
                ?? throw new JsonException("Data progres kosong.");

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
        }
        catch (Exception e) when (e is JsonException or ArgumentException)
        {
            persenTerbaik.Clear();
            pengulangan.Pulihkan(Array.Empty<KeyValuePair<string, JadwalKartu>>());
            throw new DataProgresRusakException("Data progres tidak bisa dibaca; progres dimulai dari awal.", e);
        }
    }

    public TransaksiProgres MulaiTransaksi() => new(Simpan);

    /// <summary>
    /// Memasang <see cref="PengelolaPengulangan"/> dan penyimpanan pada sesi: jadwal diperbarui lalu disimpan
    /// setiap kali kartu dinilai (progres tidak hilang bila aplikasi ditutup di tengah sesi), dan persen
    /// terbaik disimpan saat sesi selesai. Panggil satu kali per sesi; urutan pemasangan dijaga di sini.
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
        };
    }

    private void Simpan()
    {
        var data = new DataProgres
        {
            PersenTerbaik = new Dictionary<string, int>(persenTerbaik),
            Jadwal = pengulangan.Jadwal.ToDictionary(
                p => p.Key, p => new DataJadwal { Kotak = p.Value.Kotak, JatuhTempo = p.Value.JatuhTempo }),
        };
        penyimpanan.Simpan(Kunci, JsonSerializer.Serialize(data));
    }

    private class DataProgres
    {
        public Dictionary<string, int> PersenTerbaik { get; set; } = new();
        public Dictionary<string, DataJadwal> Jadwal { get; set; } = new();
    }

    private class DataJadwal
    {
        public int Kotak { get; set; }
        public DateOnly JatuhTempo { get; set; }
    }
}

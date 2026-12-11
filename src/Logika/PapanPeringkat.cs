using System.Text.Json;

namespace Logika;

public class RekorBaruEventArgs : EventArgs
{
    public int HariBeruntun { get; }
    public int RekorSebelumnya { get; }

    public RekorBaruEventArgs(int hariBeruntun, int rekorSebelumnya)
    {
        HariBeruntun = hariBeruntun;
        RekorSebelumnya = rekorSebelumnya;
    }
}

/// <summary>
/// Papan peringkat lokal berdasarkan hari beruntun: pemain melawan 3 rival acak buatan aplikasi (bukan orang
/// sungguhan, tanpa internet). Nama samaran harus dari <see cref="DaftarNamaSamaran"/> supaya nama asli anak
/// tidak pernah tersimpan. Rekor hari beruntun disimpan lewat <see cref="IPenyimpanan"/> dengan kuncinya
/// sendiri, dan event <see cref="RekorBaru"/> dilempar saat rekor itu terlampaui.
/// </summary>
public class PapanPeringkat
{
    public const int JumlahRival = 3;
    private const string Kunci = "mathflash.papan";

    public static IReadOnlyList<string> DaftarNamaSamaran { get; } = Array.AsReadOnly(new[]
    {
        "Kucing", "Kelinci", "Panda", "Kura-kura", "Rusa",
        "Burung Hantu", "Lumba-lumba", "Harimau", "Bebek", "Koala",
    });

    private readonly IJam jam;
    private readonly IPenyimpanan penyimpanan;
    private readonly ProgresPemain progres;
    private int rekorHariBeruntun;

    public PapanPeringkat(IJam jam, IPenyimpanan penyimpanan, ProgresPemain progres)
    {
        ArgumentNullException.ThrowIfNull(jam);
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(progres);

        this.jam = jam;
        this.penyimpanan = penyimpanan;
        this.progres = progres;
        rekorHariBeruntun = MuatRekor();
    }

    /// <summary>Hari beruntun terpanjang yang pernah dicapai pemain, 0 bila belum ada.</summary>
    public int RekorHariBeruntun => rekorHariBeruntun;

    /// <summary>Tanggal hari ini menurut <see cref="IJam"/>, untuk judul papan.</summary>
    public DateOnly HariIni => jam.HariIni;
    
    /// <summary>Dilempar saat sesi selesai dan hari beruntun pemain melampaui rekor sebelumnya.</summary>
    public event EventHandler<RekorBaruEventArgs>? RekorBaru;

    public static bool NamaDiizinkan(string? nama) =>
        nama is not null && DaftarNamaSamaran.Contains(nama.Trim());

    /// <summary>Mengganti nama samaran pemain. Melempar <see cref="ArgumentException"/> bila nama bukan dari daftar.</summary>
    public void UbahNamaSamaran(string nama)
    {
        if (!NamaDiizinkan(nama))
        {
            throw new ArgumentException("Nama samaran harus dipilih dari daftar.", nameof(nama));
        }

        progres.UbahNamaSamaran(nama);
    }

    /// <summary>
    /// Memasang pemeriksaan rekor pada sesi. Panggil setelah <see cref="ProgresPemain.Pantau"/> untuk sesi yang
    /// sama, karena hari beruntun baru diperbarui ProgresPemain saat sesi selesai.
    /// </summary>
    public void Pantau(SesiKartu sesi)
    {
        ArgumentNullException.ThrowIfNull(sesi);
        sesi.SesiSelesai += (_, _) => PeriksaRekor();
    }

    /// <summary>
    /// Pemain dan 3 rival, urut dari hari beruntun terbanyak. Rival dan hari beruntunnya diacak dengan seed tanggal,
    /// jadi papan tidak berubah-ubah selama sehari. Bila hari beruntun sama, pemain diletakkan di atas rival.
    /// </summary>
    public IReadOnlyList<EntriPeringkat> Susun()
    {
        var acak = new Random(jam.HariIni.DayNumber + 1);
        var namaRival = DaftarNamaSamaran.Where(nama => nama != progres.NamaSamaran).ToList();

        var daftar = new List<EntriPeringkat>
        {
            new(progres.NamaSamaran, progres.HariBeruntun, pemain: true,
                main: progres.TanggalTerakhirAktif == jam.HariIni),
        };

        for (int i = 0; i < JumlahRival; i++)
        {
            int pilih = acak.Next(namaRival.Count);
            daftar.Add(new EntriPeringkat(namaRival[pilih], acak.Next(1, 15), pemain: false, main: acak.Next(2) == 0));
            namaRival.RemoveAt(pilih);
        }

        var urut = daftar
            .OrderByDescending(e => e.HariBeruntun)
            .ThenByDescending(e => e.Pemain)
            .ThenBy(e => e.Nama, StringComparer.Ordinal)
            .ToList();

        for (int i = 0; i < urut.Count; i++)
        {
            urut[i].Peringkat = i + 1;
        }

        return urut;
    }

    /// <summary>Posisi pemain di papan hari ini (1 sampai 4).</summary>
    public int PeringkatPemain() => Susun().First(e => e.Pemain).Peringkat;

    private void PeriksaRekor()
    {
        int sekarang = progres.HariBeruntun;
        if (sekarang <= rekorHariBeruntun)
        {
            return;
        }

        int sebelumnya = rekorHariBeruntun;
        rekorHariBeruntun = sekarang;
        penyimpanan.Simpan(Kunci, JsonSerializer.Serialize(new DataPapan { RekorHariBeruntun = sekarang }));
        RekorBaru?.Invoke(this, new RekorBaruEventArgs(sekarang, sebelumnya));
    }

    private int MuatRekor()
    {
        var teks = penyimpanan.Muat(Kunci);
        if (teks is null)
        {
            return 0;
        }

        try
        {
            var data = JsonSerializer.Deserialize<DataPapan>(teks);
            return data is { RekorHariBeruntun: >= 0 } ? data.RekorHariBeruntun : 0;
        }
        catch (JsonException)
        {
            // Data papan rusak tidak boleh menghalangi aplikasi; rekor dimulai lagi dari 0.
            return 0;
        }
    }

    private class DataPapan
    {
        public int RekorHariBeruntun { get; set; }
    }
}
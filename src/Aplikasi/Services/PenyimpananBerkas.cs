using System.Text.Json;
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// IPenyimpanan di atas berkas JSON di folder %AppData%\&lt;namaAplikasi&gt;.
/// Data hanya tersimpan di komputer pengguna (tidak dikirim ke mana pun), sehingga tidak ada data pribadi
/// yang kita kumpulkan.
/// Bila berkas tidak bisa dibaca, berkas itu dipindah ke <c>progres.json.rusak</c> (supaya tidak tertimpa
/// simpanan berikutnya; bila pemindahan gagal, <see cref="GagalMenyimpan"/> bernilai true), aplikasi mulai dari
/// data kosong, dan <see cref="BerkasRusak"/> bernilai true agar
/// tampilan bisa memberi tahu pengguna. Bila berkas ada tetapi tidak terbaca (mis. terkunci), berkas itu
/// tidak ditulis ulang selama aplikasi berjalan dan <see cref="GagalMenyimpan"/> bernilai true.
/// </summary>
public class PenyimpananBerkas : IPenyimpanan
{
    private readonly string _jalur;
    private readonly Dictionary<string, string> _data;
    private bool _berkasAdaTapiTidakTerbaca;

    public bool BerkasRusak { get; private set; }

    /// <summary>True bila simpanan terakhir tidak sampai ke disk (data hanya ada di memori).</summary>
    public bool GagalMenyimpan { get; private set; }

    public PenyimpananBerkas(string namaAplikasi)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), namaAplikasi);
        _jalur = Path.Combine(folder, "progres.json");
        try
        {
            Directory.CreateDirectory(folder);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            GagalMenyimpan = true; // progres hanya hidup selama aplikasi terbuka
        }

        _data = Baca();
    }

    public string? Muat(string kunci) => _data.TryGetValue(kunci, out var nilai) ? nilai : null;

    public void Simpan(string kunci, string nilai)
    {
        _data[kunci] = nilai;
        if (_berkasAdaTapiTidakTerbaca)
        {
            // Berkas lama masih ada tetapi tidak terbaca; menulis sekarang akan menimpanya dengan data kosong.
            GagalMenyimpan = true;
            return;
        }

        try
        {
            // Tulis ke berkas sementara lalu ganti, supaya berkas tidak setengah tertulis bila aplikasi mati.
            var sementara = _jalur + ".tmp";
            File.WriteAllText(sementara, JsonSerializer.Serialize(_data));
            File.Move(sementara, _jalur, overwrite: true);
            GagalMenyimpan = false;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Aplikasi tetap berjalan dengan data di memori; tampilan bisa memberi tahu lewat GagalMenyimpan.
            GagalMenyimpan = true;
        }
    }

    private Dictionary<string, string> Baca()
    {
        if (!File.Exists(_jalur))
        {
            return new();
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(_jalur))
                ?? throw new JsonException("Berkas kosong.");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Berkas terkunci atau tidak terbaca: bukan tanda berkas rusak, jadi jangan dipindah atau ditimpa.
            _berkasAdaTapiTidakTerbaca = true;
            GagalMenyimpan = true;
            return new();
        }
        catch (JsonException)
        {
            BerkasRusak = true;
            try
            {
                File.Move(_jalur, _jalur + ".rusak", overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Salinan gagal dibuat: jangan menimpa berkas rusak itu dengan simpanan berikutnya.
                _berkasAdaTapiTidakTerbaca = true;
                GagalMenyimpan = true;
            }

            return new();
        }
    }
}

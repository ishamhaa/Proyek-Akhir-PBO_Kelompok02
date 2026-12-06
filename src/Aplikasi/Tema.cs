namespace Aplikasi;

internal static class Tema
{
    private const string KeluargaFont = "Segoe UI";
    private const string KeluargaJudul = "Segoe UI Semibold";

    public static Font FontIsi { get; } = new Font(KeluargaFont, 14F);
    public static Font FontJudul { get; } = new Font(KeluargaJudul, 28F);
    public static Font FontSubjudul { get; } = new Font(KeluargaJudul, 16F);
    public static Font FontRumus { get; } = new Font("Cambria", 22F);

    public static Color Latar { get; } = Color.FromArgb(246, 245, 239);
    public static Color PermukaanKartu { get; } = Color.FromArgb(255, 254, 250);
    public static Color PermukaanSorot { get; } = Color.FromArgb(238, 241, 232);
    public static Color Garis { get; } = Color.FromArgb(211, 215, 204);
    public static Color Teks { get; } = Color.FromArgb(36, 43, 39);
    public static Color TeksSekunder { get; } = Color.FromArgb(84, 95, 88);
    public static Color Aksen { get; } = Color.FromArgb(45, 81, 62);
    public static Color TeksAksen { get; } = Color.White;
}

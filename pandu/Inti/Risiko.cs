using System.Text.RegularExpressions;

namespace Pandu.Inti;

/// <summary>
/// Lapisan kedua di luar penilaian Claude: tombol yang namanya terdengar tidak bisa dibatalkan
/// selalu ditanyakan dulu, meskipun Claude tidak memintanya.
/// </summary>
public static partial class Risiko
{
    [GeneratedRegex(@"\b(kirim|send|submit|post|posting|publish|publikasikan|terbitkan|tweet|reply|balas|hapus|delete|remove|buang|kosongkan|empty recycle bin|erase|discard|bayar|pay|beli|buy|purchase|checkout|check out|order|pesan sekarang|transfer|konfirmasi|confirm|setuju|setujui|agree|accept|subscribe|berlangganan|uninstall|copot|install|pasang|format|reset|timpa|overwrite|replace|bagikan|share|undang|invite)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Kata();

    // Nama yang panjang biasanya isi dokumen, bukan tombol.
    public static bool Berisiko(string? nama) => nama is { Length: > 0 and <= 80 } && Kata().IsMatch(nama);

    public static bool TombolBerisiko(IReadOnlyList<ushort> tombol) =>
        tombol.Contains(Tombol.Shift) && tombol.Contains(Tombol.Hapus);

    public static bool MenekanFokus(IReadOnlyList<ushort> tombol) =>
        tombol.Count > 0 && tombol[^1] is Tombol.Enter or Tombol.Spasi;
}

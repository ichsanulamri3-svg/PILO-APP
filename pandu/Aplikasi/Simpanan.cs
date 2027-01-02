using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Pandu.Inti;

namespace Pandu;

sealed class Simpanan
{
    static readonly string Berkas = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pandu", "pengaturan.json");

    /// <summary>Terenkripsi dengan akun Windows pengguna (DPAPI), tidak terbaca dari akun atau PC lain.</summary>
    public string? KunciTerkunci { get; set; }
    public string Model { get; set; } = ModelClaude.Semua[0].Id;
    public Ketelitian Ketelitian { get; set; } = Ketelitian.Seimbang;
    public decimal BatasBiaya { get; set; } = 1m;
    public bool TanyaTiapAksi { get; set; }
    public bool Setuju { get; set; }

    public string? Kunci()
    {
        try
        {
            if (KunciTerkunci is { Length: > 0 })
                return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(KunciTerkunci), null, DataProtectionScope.CurrentUser));
        }
        catch (Exception e) when (e is CryptographicException or FormatException) { }
        return Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY") is { Length: > 0 } k ? k : null;
    }

    public void AturKunci(string kunci) =>
        KunciTerkunci = Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(kunci.Trim()), null, DataProtectionScope.CurrentUser));

    public static Simpanan Muat()
    {
        try { return JsonSerializer.Deserialize<Simpanan>(File.ReadAllText(Berkas)) ?? new(); }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException) { return new(); }
    }

    public void Simpan()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Berkas)!);
        File.WriteAllText(Berkas, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}

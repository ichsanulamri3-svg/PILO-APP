namespace Pandu.Inti;

/// <param name="Cadangan">Model ini mendukung pengalihan otomatis di server saat permintaan ditolak.</param>
public sealed record ModelClaude(
    string Id, string Nama, decimal Masuk, decimal TulisCache, decimal BacaCache, decimal Keluar, bool Cadangan)
{
    // Harga USD per 1 juta token, dicek 2 Januari 2027.
    public static readonly IReadOnlyList<ModelClaude> Semua =
    [
        new("claude-opus-5-6", "Opus 5.6, paling teliti", 4m, 5m, 0.20m, 20m, true),
        new("claude-sonnet-5-6", "Sonnet 5.6, setengah harga Opus", 2m, 2.5m, 0.10m, 10m, true),
        new("claude-haiku-5-5", "Haiku 5.5, paling murah", 0.10m, 0.125m, 0.01m, 0.50m, false),
    ];

    public static ModelClaude Cari(string? id) => Semua.FirstOrDefault(m => m.Id == id) ?? Semua[0];

    public decimal Biaya(long masuk, long tulisCache, long bacaCache, long keluar)
    {
        decimal total = (masuk * Masuk + tulisCache * TulisCache + bacaCache * BacaCache + keluar * Keluar) / 1_000_000m;
        // Haiku 5.5 lima kali lebih mahal untuk permintaan di atas 100 ribu token.
        return Id == "claude-haiku-5-5" && masuk + tulisCache + bacaCache > 100_000 ? total * 5 : total;
    }
}

using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic;
using Pandu.Inti;

namespace Uji;

/// <summary>Claude tiruan: membalas sesuai naskah dan mencatat semua permintaan yang masuk.</summary>
sealed class ClaudePalsu(params JsonObject[] naskah) : HttpMessageHandler
{
    readonly Queue<JsonObject> _naskah = new(naskah);
    public List<JsonObject> Permintaan { get; } = [];

    public AnthropicClient Klien => new() { ApiKey = "uji", HttpClient = new HttpClient(this), MaxRetries = 0 };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage minta, CancellationToken batal)
    {
        Permintaan.Add(JsonNode.Parse(await minta.Content!.ReadAsStringAsync(batal))!.AsObject());
        return new(HttpStatusCode.OK)
        {
            Content = new StringContent(_naskah.Dequeue().ToJsonString(), Encoding.UTF8, "application/json"),
        };
    }

    public static JsonObject Balas(string alasan, params JsonObject[] isi) => new()
    {
        ["id"] = "msg_1", ["type"] = "message", ["role"] = "assistant", ["model"] = "claude-opus-5-6",
        ["content"] = new JsonArray([.. isi]), ["stop_reason"] = alasan, ["stop_sequence"] = null,
        ["usage"] = new JsonObject
        {
            ["input_tokens"] = 1000, ["output_tokens"] = 100,
            ["cache_creation_input_tokens"] = 0, ["cache_read_input_tokens"] = 0,
        },
    };

    public static JsonObject Teks(string teks) => new() { ["type"] = "text", ["text"] = teks };

    public static JsonObject Pikir() => new() { ["type"] = "thinking", ["thinking"] = "", ["signature"] = "tandatangan" };

    public static JsonObject Komputer(string id, string nama, string input = "{}") => new()
    {
        ["type"] = "tool_use", ["id"] = id, ["name"] = nama, ["toolset_name"] = "computer", ["input"] = JsonNode.Parse(input),
    };

    public static JsonObject Izin(string id, string ringkasan, string tombol) => new()
    {
        ["type"] = "tool_use", ["id"] = id, ["name"] = "ask_permission",
        ["input"] = new JsonObject { ["summary"] = ringkasan, ["button"] = tombol },
    };

    /// <summary>Semua tool_result di pesan terakhir permintaan ke-n.</summary>
    public List<JsonNode> Jawaban(int n) =>
        Permintaan[n]["messages"]!.AsArray()[^1]!["content"]!.AsArray()
            .Where(b => (string?)b!["type"] == "tool_result").Select(b => b!).ToList();
}

sealed class LayarPalsu : IDesktop
{
    public List<string> Catatan { get; } = [];
    public Elemen? Di { get; set; }
    public Elemen? Fokus { get; set; }
    public Action? SaatKlik { get; set; }

    public int Lebar => 1456;
    public int Tinggi => 819;
    public byte[] TangkapLayar() => [1, 2, 3];
    public byte[] Perbesar(Titik a, Titik b) => [4, 5];
    public Titik PosisiKursor() => new(7, 8);
    public void Gerak(Titik ke) => Catatan.Add($"gerak {ke.X},{ke.Y}");
    public void Klik(TombolMouse t, int kali, IReadOnlyList<ushort> penyerta)
    {
        Catatan.Add($"klik {t} x{kali} [{string.Join(",", penyerta)}]");
        SaatKlik?.Invoke();
    }
    public void TombolKiri(bool turun) => Catatan.Add($"kiri {turun}");
    public Task Seret(Titik a, Titik b, IReadOnlyList<ushort> p, CancellationToken c) { Catatan.Add("seret"); return Task.CompletedTask; }
    public void Gulir(int datar, int tegak, IReadOnlyList<ushort> p) => Catatan.Add($"gulir {datar},{tegak}");
    public Task Ketik(string teks, CancellationToken c) { Catatan.Add($"ketik {teks}"); return Task.CompletedTask; }
    public void Tekan(IReadOnlyList<ushort> t) => Catatan.Add($"tekan {string.Join("+", t)}");
    public Task Tahan(IReadOnlyList<ushort> t, TimeSpan l, CancellationToken c) => Task.CompletedTask;
    public void LepasSemua() { }
    public Elemen? ElemenDi(Titik t) => Di;
    public Elemen? ElemenFokus() => Fokus;
}

sealed class PengawasPalsu(bool izinkan = true) : IPengawas
{
    public List<string> Ditanya { get; } = [];
    public void Langkah(string k) { }
    public void Biaya(decimal b) { }
    public Task<bool> MintaIzin(string r, CancellationToken c) { Ditanya.Add(r); return Task.FromResult(izinkan); }
}

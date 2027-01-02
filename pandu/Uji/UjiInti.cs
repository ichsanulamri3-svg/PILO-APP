using System.Text.Json.Nodes;
using Pandu.Inti;
using Xunit;
using static Uji.ClaudePalsu;

namespace Uji;

public class UjiInti
{
    static readonly OpsiAgen Opsi = new() { Model = ModelClaude.Semua[0], JedaLayar = TimeSpan.Zero };

    static Task<Hasil> Jalan(ClaudePalsu c, LayarPalsu l, PengawasPalsu p, OpsiAgen? o = null) =>
        new Agen(c.Klien, o ?? Opsi, p).Kerjakan("buka notepad", l, default);

    [Fact]
    public async Task SatuKelompokAksiSampaiSelesai()
    {
        var c = new ClaudePalsu(
            Balas("tool_use", Pikir(), Komputer("a", "left_click", """{"coordinate":[640,60],"text":"ctrl+shift"}"""),
                Komputer("b", "type", """{"text":"halo"}"""), Komputer("c", "key", """{"text":"ctrl+s","repeat":2}""")),
            Balas("end_turn", Teks("Sudah.")));
        var l = new LayarPalsu();
        var hasil = await Jalan(c, l, new());

        Assert.Equal(new Hasil(Akhir.Selesai, "Sudah."), hasil);
        Assert.Equal(["gerak 640,60", "klik Kiri x1 [17,16]", "ketik halo", "tekan 17+83", "tekan 17+83"], l.Catatan);

        var minta = c.Permintaan[0];
        Assert.Equal("computer_toolset_20260801", (string?)minta["tools"]![0]!["type"]);
        Assert.Equal("medium", (string?)minta["output_config"]!["effort"]);
        Assert.Equal("default", (string?)minta["fallbacks"]);
        Assert.Equal("image", (string?)minta["messages"]![0]!["content"]![1]!["type"]);

        // Pesan asisten dikirim balik persis, termasuk tanda tangan blok thinking.
        Assert.Equal("tandatangan", (string?)c.Permintaan[1]["messages"]![1]!["content"]![0]!["signature"]);
        var jawab = c.Jawaban(1);
        Assert.Equal(["a", "b", "c"], jawab.Select(j => (string?)j["tool_use_id"]));
        Assert.All(jawab, j => Assert.Equal("computer", (string?)j["toolset_name"]));
        // Hanya aksi terakhir yang membawa tangkapan layar.
        Assert.Equal([1, 1, 2], jawab.Select(j => j["content"]!.AsArray().Count));
    }

    [Fact]
    public async Task RiwayatHanyaBertambah()
    {
        var c = new ClaudePalsu(Balas("tool_use", Komputer("a", "screenshot")), Balas("tool_use", Komputer("b", "wait", """{"duration":0}""")),
            Balas("end_turn", Teks("ok")));
        await Jalan(c, new(), new());
        for (int i = 1; i < c.Permintaan.Count; i++)
        {
            var lama = c.Permintaan[i - 1]["messages"]!.AsArray();
            var baru = c.Permintaan[i]["messages"]!.AsArray();
            Assert.Equal(lama.Count + 2, baru.Count);
            for (int j = 0; j < lama.Count; j++) Assert.True(JsonNode.DeepEquals(lama[j], baru[j]));
        }
    }

    [Fact]
    public async Task GagalMenghentikanSisaKelompok()
    {
        var c = new ClaudePalsu(Balas("tool_use", Komputer("a", "left_click", """{"coordinate":[9999,1]}"""), Komputer("b", "type", """{"text":"x"}""")),
            Balas("end_turn", Teks("ok")));
        var l = new LayarPalsu();
        await Jalan(c, l, new());
        Assert.Empty(l.Catatan);
        var jawab = c.Jawaban(1);
        Assert.All(jawab, j => Assert.True((bool)j["is_error"]!));
        Assert.Equal("Not executed: an earlier computer action in this turn failed.", (string?)jawab[1]["content"]![0]!["text"]);
        // API menolak gambar di hasil yang gagal.
        Assert.All(jawab, j => Assert.All(j["content"]!.AsArray(), b => Assert.Equal("text", (string?)b!["type"])));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TombolBerisikoSelaluDitanya(bool boleh)
    {
        var c = new ClaudePalsu(Balas("tool_use", Komputer("a", "left_click", """{"coordinate":[1,1]}""")), Balas("end_turn", Teks("ok")));
        var l = new LayarPalsu { Di = new("Kirim", false) };
        var p = new PengawasPalsu(boleh);
        await Jalan(c, l, p);
        Assert.Single(p.Ditanya);
        // Kursor dikembalikan dulu, karena pengguna baru saja memakainya untuk menjawab.
        Assert.Equal(boleh ? ["gerak 1,1", "gerak 7,8", "klik Kiri x1 []"] : new[] { "gerak 1,1" }, l.Catatan);
    }

    [Fact]
    public async Task IzinBerlakuSekaliUntukTombolYangDisebut()
    {
        const string klik = """{"coordinate":[1,1]}""";
        var c = new ClaudePalsu(Balas("tool_use", Izin("a", "Kirim email ke Budi", "Send")),
            Balas("tool_use", Komputer("b", "left_click", klik)), Balas("tool_use", Komputer("c", "left_click", klik)), Balas("end_turn", Teks("ok")));
        var p = new PengawasPalsu();
        await Jalan(c, new() { Di = new("Send", false) }, p);
        Assert.Equal(2, p.Ditanya.Count);
        Assert.Null(c.Jawaban(1)[0]["toolset_name"]);
    }

    [Fact]
    public async Task IzinTidakMenularKeTombolLain()
    {
        var c = new ClaudePalsu(Balas("tool_use", Izin("a", "Buka folder", "Open")),
            Balas("tool_use", Komputer("b", "left_click", """{"coordinate":[1,1]}""")), Balas("end_turn", Teks("ok")));
        var p = new PengawasPalsu();
        await Jalan(c, new() { Di = new("Delete", false) }, p);
        Assert.Equal(2, p.Ditanya.Count);
    }

    [Theory]
    [InlineData("Return", "Send", 1)]
    [InlineData("Return", "Alamat", 0)]
    [InlineData("shift+Delete", "", 1)]
    public async Task TombolKeyboardBerisikoDitanya(string tombol, string fokus, int tanya)
    {
        var c = new ClaudePalsu(Balas("tool_use", Komputer("a", "key", new JsonObject { ["text"] = tombol }.ToJsonString())), Balas("end_turn", Teks("ok")));
        var p = new PengawasPalsu();
        await Jalan(c, new() { Fokus = new(fokus, false) }, p);
        Assert.Equal(tanya, p.Ditanya.Count);
    }

    [Fact]
    public async Task TidakPernahMengetikDiKolomSandi()
    {
        var c = new ClaudePalsu(Balas("tool_use", Komputer("a", "type", """{"text":"rahasia"}""")), Balas("end_turn", Teks("ok")));
        var l = new LayarPalsu { Fokus = new("Password", true) };
        await Jalan(c, l, new());
        Assert.Empty(l.Catatan);
    }

    [Fact]
    public async Task ModeTanyaTiapAksi()
    {
        var c = new ClaudePalsu(Balas("tool_use", Komputer("a", "scroll", """{"scroll_direction":"down","scroll_amount":3}"""),
            Komputer("b", "type", """{"text":"x"}""")), Balas("end_turn", Teks("ok")));
        var p = new PengawasPalsu(false);
        var l = new LayarPalsu();
        await Jalan(c, l, p, Opsi with { TanyaTiapAksi = true });
        Assert.Single(p.Ditanya);
        Assert.Equal(["gulir 0,-3"], l.Catatan);
    }

    [Fact]
    public async Task StopLaluLanjutTetapPunyaJawabanLengkap()
    {
        using var batal = new CancellationTokenSource();
        var c = new ClaudePalsu(Balas("tool_use", Komputer("a", "left_click", """{"coordinate":[1,1]}"""), Komputer("b", "type", """{"text":"x"}""")),
            Balas("end_turn", Teks("ok")));
        var l = new LayarPalsu { SaatKlik = batal.Cancel };
        var agen = new Agen(c.Klien, Opsi, new PengawasPalsu());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => agen.Kerjakan("satu", l, batal.Token));
        Assert.DoesNotContain("ketik x", l.Catatan);

        await agen.Kerjakan("lanjut", l, default);
        Assert.Equal(["a", "b"], c.Jawaban(1).Select(j => (string?)j["tool_use_id"]));
        Assert.Equal("text", (string?)c.Permintaan[1]["messages"]!.AsArray()[^1]!["content"]![2]!["type"]);
    }

    [Fact]
    public async Task BerhentiDiBatasBiaya()
    {
        var c = new ClaudePalsu(Balas("tool_use", Komputer("a", "type", """{"text":"x"}""")));
        var l = new LayarPalsu();
        var hasil = await Jalan(c, l, new(), Opsi with { BatasBiaya = 0.001m });
        Assert.Equal(Akhir.BatasBiaya, hasil.Akhir);
        Assert.Empty(l.Catatan);
    }

    [Theory]
    [InlineData("refusal", Akhir.Ditolak)]
    [InlineData("max_tokens", Akhir.Terpotong)]
    public async Task BalasanTidakUtuhTidakDijalankan(string alasan, Akhir akhir)
    {
        var c = new ClaudePalsu(Balas(alasan, Komputer("a", "type", """{"text":"x"}""")));
        var l = new LayarPalsu();
        Assert.Equal(akhir, (await Jalan(c, l, new())).Akhir);
        Assert.Empty(l.Catatan);
    }

    [Fact]
    public async Task HaikuTanpaPengalihan()
    {
        var c = new ClaudePalsu(Balas("end_turn", Teks("ok")));
        await Jalan(c, new(), new(), Opsi with { Model = ModelClaude.Cari("claude-haiku-5-5") });
        Assert.False(c.Permintaan[0].ContainsKey("fallbacks"));
    }

    [Theory]
    [InlineData(1920, 1080)]
    [InlineData(3840, 2160)]
    [InlineData(1366, 768)]
    [InlineData(1080, 1920)]
    public void SkalaBolakBalik(int lebar, int tinggi)
    {
        var s = new Skala(lebar, tinggi);
        Assert.True(Math.Max(s.Lebar, s.Tinggi) <= Skala.SisiTerpanjang);
        foreach (var t in new Titik[] { new(0, 0), new(s.Lebar / 2, s.Tinggi / 3), new(s.Lebar - 1, s.Tinggi - 1) })
            Assert.Equal(t, s.DariLayar(s.KeLayar(t)));
    }

    [Theory]
    [InlineData("ctrl+shift+s", new ushort[] { 0x11, 0x10, 0x53 })]
    [InlineData("Return", new ushort[] { 0x0D })]
    [InlineData("alt+F4", new ushort[] { 0x12, 0x73 })]
    [InlineData("ctrl++", new ushort[] { 0x11, 0xBB })]
    [InlineData("super", new ushort[] { 0x5B })]
    public void UraiTombol(string teks, ushort[] kode) => Assert.Equal(kode, Tombol.Urai(teks));

    [Fact]
    public void TombolTakDikenal() => Assert.Throws<AksiGagal>(() => Tombol.Urai("ctrl+ngawur"));

    [Theory]
    [InlineData("Kirim", true)]
    [InlineData("Delete permanently", true)]
    [InlineData("Place order", true)]
    [InlineData("Simpan", false)]
    [InlineData("Recorder", false)]
    [InlineData(null, false)]
    public void KataBerisiko(string? nama, bool ya) => Assert.Equal(ya, Risiko.Berisiko(nama));
}

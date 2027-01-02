namespace Pandu.Inti;

/// <summary>Mengubah nama tombol dari Claude ("ctrl+shift+s", "Return") menjadi kode tombol Windows.</summary>
public static class Tombol
{
    public const ushort Shift = 0x10, Ctrl = 0x11, Alt = 0x12, Win = 0x5B, Enter = 0x0D, Spasi = 0x20, Hapus = 0x2E;

    static readonly Dictionary<string, ushort> Nama = new(StringComparer.OrdinalIgnoreCase)
    {
        ["shift"] = Shift, ["shift_l"] = Shift, ["shift_r"] = Shift,
        ["ctrl"] = Ctrl, ["control"] = Ctrl, ["control_l"] = Ctrl, ["control_r"] = Ctrl,
        ["alt"] = Alt, ["alt_l"] = Alt, ["alt_r"] = Alt, ["option"] = Alt,
        ["super"] = Win, ["super_l"] = Win, ["super_r"] = Win, ["win"] = Win, ["windows"] = Win,
        ["meta"] = Win, ["cmd"] = Win, ["command"] = Win,
        ["return"] = Enter, ["enter"] = Enter, ["kp_enter"] = Enter,
        ["tab"] = 0x09, ["escape"] = 0x1B, ["esc"] = 0x1B, ["space"] = Spasi,
        ["backspace"] = 0x08, ["delete"] = Hapus, ["del"] = Hapus, ["insert"] = 0x2D,
        ["home"] = 0x24, ["end"] = 0x23, ["left"] = 0x25, ["up"] = 0x26, ["right"] = 0x27, ["down"] = 0x28,
        ["page_up"] = 0x21, ["pageup"] = 0x21, ["prior"] = 0x21,
        ["page_down"] = 0x22, ["pagedown"] = 0x22, ["next"] = 0x22,
        ["caps_lock"] = 0x14, ["print"] = 0x2C, ["printscreen"] = 0x2C, ["pause"] = 0x13,
        ["menu"] = 0x5D, ["num_lock"] = 0x90, ["scroll_lock"] = 0x91,
        ["plus"] = 0xBB, ["equal"] = 0xBB, ["="] = 0xBB, ["minus"] = 0xBD, ["-"] = 0xBD,
        ["comma"] = 0xBC, [","] = 0xBC, ["period"] = 0xBE, ["."] = 0xBE,
        ["slash"] = 0xBF, ["/"] = 0xBF, ["semicolon"] = 0xBA, [";"] = 0xBA,
        ["grave"] = 0xC0, ["`"] = 0xC0, ["bracketleft"] = 0xDB, ["["] = 0xDB,
        ["backslash"] = 0xDC, ["\\"] = 0xDC, ["bracketright"] = 0xDD, ["]"] = 0xDD,
        ["apostrophe"] = 0xDE, ["'"] = 0xDE,
    };

    public static IReadOnlyList<ushort> Urai(string? teks)
    {
        if (string.IsNullOrWhiteSpace(teks)) return [];
        // "ctrl++" berarti Ctrl dan tombol plus.
        string rapi = teks.Trim();
        if (rapi == "+") return [0xBB];
        if (rapi.EndsWith("++")) rapi = rapi[..^1] + "plus";
        return rapi.Split('+', StringSplitOptions.TrimEntries).Select(Satu).ToList();
    }

    static ushort Satu(string nama)
    {
        if (Nama.TryGetValue(nama, out ushort kode)) return kode;
        if (nama.Length == 1 && char.IsAsciiLetterOrDigit(nama[0])) return char.ToUpperInvariant(nama[0]);
        if (nama.Length is 2 or 3 && nama[0] is 'f' or 'F' && int.TryParse(nama[1..], out int f) && f is >= 1 and <= 24)
            return (ushort)(0x70 + f - 1);
        throw new AksiGagal($"Unknown key: {nama}");
    }

    /// <summary>Tombol yang butuh penanda "extended" supaya tidak terbaca sebagai numpad.</summary>
    public static bool Diperluas(ushort kode) => kode is >= 0x21 and <= 0x28 or 0x2C or 0x2D or 0x2E or 0x5B or 0x5C or 0x5D or 0x90;
}

/// <summary>Aksi tidak bisa dijalankan. Pesannya dikirim ke Claude supaya bisa cari jalan lain.</summary>
public sealed class AksiGagal(string pesan) : Exception(pesan);

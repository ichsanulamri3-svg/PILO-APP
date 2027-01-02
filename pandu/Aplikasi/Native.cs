using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Pandu;

static unsafe class Native
{
    public const int WM_HOTKEY = 0x0312;
    public const uint MOD_ALT = 1, MOD_CONTROL = 2, MOD_NOREPEAT = 0x4000;
    public const nint WS_EX_TRANSPARENT = 0x20, WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x08000000;
    const int GWL_EXSTYLE = -20;
    const uint WDA_EXCLUDEFROMCAPTURE = 0x11;

    public const uint GERAK = 0x0001, KIRI_TURUN = 0x0002, KIRI_NAIK = 0x0004, KANAN_TURUN = 0x0008, KANAN_NAIK = 0x0010,
        TENGAH_TURUN = 0x0020, TENGAH_NAIK = 0x0040, RODA = 0x0800, RODA_DATAR = 0x1000, LAYAR_VIRTUAL = 0x4000, MUTLAK = 0x8000;
    const uint KEY_EXTENDED = 1, KEY_UP = 2, KEY_UNICODE = 4;

    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT { public int dx, dy; public uint mouseData, dwFlags, time; public nuint dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)]
    struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public nuint dwExtraInfo; }
    [StructLayout(LayoutKind.Explicit)]
    struct ISI { [FieldOffset(0)] public MOUSEINPUT mi; [FieldOffset(0)] public KEYBDINPUT ki; }
    [StructLayout(LayoutKind.Sequential)]
    public struct INPUT { uint type; ISI isi;
        internal static INPUT M(uint flags, int x, int y, int data) => new() { type = 0, isi = new() { mi = new() { dx = x, dy = y, mouseData = (uint)data, dwFlags = flags } } };
        internal static INPUT K(ushort vk, ushort scan, uint flags) => new() { type = 1, isi = new() { ki = new() { wVk = vk, wScan = scan, dwFlags = flags } } };
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)]
    struct KBDLLHOOKSTRUCT { public uint vkCode, scanCode, flags, time; public nuint dwExtraInfo; }

    delegate nint HookProc(int kode, nint w, nint l);

    [DllImport("user32.dll", SetLastError = true)] static extern uint SendInput(uint n, INPUT* masukan, int ukuran);
    [DllImport("user32.dll")] static extern uint MapVirtualKeyW(uint kode, uint jenis);
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] public static extern nint GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(nint h);
    [DllImport("user32.dll")] public static extern bool IsWindow(nint h);
    [DllImport("user32.dll", SetLastError = true)] public static extern bool RegisterHotKey(nint h, int id, uint mod, uint vk);
    [DllImport("user32.dll")] public static extern bool UnregisterHotKey(nint h, int id);
    [DllImport("user32.dll", SetLastError = true)] static extern bool SetWindowDisplayAffinity(nint h, uint mode);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern nint GetWindowLongPtr(nint h, int i);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] static extern nint SetWindowLongPtr(nint h, int i, nint nilai);
    [DllImport("user32.dll", SetLastError = true)] public static extern bool SetWindowPos(nint h, nint setelah, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll", SetLastError = true)] static extern nint SetWindowsHookExW(int jenis, HookProc proc, nint modul, uint utas);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(nint h);
    [DllImport("user32.dll")] static extern nint CallNextHookEx(nint h, int kode, nint w, nint l);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern nint GetModuleHandleW(string? nama);

    public static bool SembunyikanDariTangkapan(nint h, bool ya = true) => SetWindowDisplayAffinity(h, ya ? WDA_EXCLUDEFROMCAPTURE : 0);

    public static void Gaya(nint h, nint bit, bool nyala)
    {
        nint lama = GetWindowLongPtr(h, GWL_EXSTYLE), baru = nyala ? lama | bit : lama & ~bit;
        if (lama != baru) SetWindowLongPtr(h, GWL_EXSTYLE, baru);
    }

    public static void Kirim(params ReadOnlySpan<INPUT> masukan)
    {
        fixed (INPUT* p = masukan)
            if (SendInput((uint)masukan.Length, p, sizeof(INPUT)) != masukan.Length)
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Windows blocked the input. The window may be running as administrator.");
    }

    public static INPUT Mouse(uint flags, int data = 0) => INPUT.M(flags, 0, 0, data);

    public static INPUT MouseKe(int x, int y)
    {
        int vx = GetSystemMetrics(76), vy = GetSystemMetrics(77), vw = GetSystemMetrics(78), vh = GetSystemMetrics(79);
        // Dibulatkan ke atas supaya Windows mendarat tepat di piksel yang diminta.
        int nx = (int)(((long)(x - vx) * 65536 + vw - 1) / vw), ny = (int)(((long)(y - vy) * 65536 + vh - 1) / vh);
        return INPUT.M(GERAK | MUTLAK | LAYAR_VIRTUAL, nx, ny, 0);
    }

    public static INPUT Kunci(ushort vk, bool turun) => INPUT.K(vk, (ushort)MapVirtualKeyW(vk, 0),
        (turun ? 0 : KEY_UP) | (Inti.Tombol.Diperluas(vk) ? KEY_EXTENDED : 0));

    public static INPUT Huruf(char c, bool turun) => INPUT.K(0, c, KEY_UNICODE | (turun ? 0 : KEY_UP));

    /// <summary>Menangkap tombol Esc yang ditekan tangan, bukan Esc yang dikirim Claude.</summary>
    public sealed class PenangkapEsc : IDisposable
    {
        readonly HookProc _proc;
        readonly nint _hook;

        public PenangkapEsc(Action saatEsc)
        {
            _proc = (kode, w, l) =>
            {
                if (kode >= 0)
                {
                    var k = *(KBDLLHOOKSTRUCT*)l;
                    bool buatan = (k.flags & 0x10) != 0;
                    if (k.vkCode == 0x1B && !buatan)
                    {
                        if (w is 0x0100 or 0x0104) saatEsc();
                        return 1;
                    }
                }
                return CallNextHookEx(0, kode, w, l);
            };
            _hook = SetWindowsHookExW(13, _proc, GetModuleHandleW(null), 0);
        }

        public bool Aktif => _hook != 0;
        public void Dispose() => UnhookWindowsHookEx(_hook);
    }
}

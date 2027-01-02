// Menjalankan Pandu sungguhan di desktop Windows dengan Claude tiruan: mouse, keyboard,
// tangkapan layar, dan izin semuanya asli. Gambar panelnya disimpan untuk dilihat.
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Pandu;
using Pandu.Inti;
using Uji;
using static Uji.ClaudePalsu;

static class Program
{
    static readonly List<string> Gagal = [];
    static string _folder = "hasil";

    [STAThread]
    static int Main(string[] args)
    {
        _folder = Path.GetFullPath(args.FirstOrDefault() ?? "hasil");
        Directory.CreateDirectory(_folder);
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Resources.MergedDictionaries.Add(new() { Source = new("pack://application:,,,/Pandu;component/Gaya.xaml") });
        app.Startup += async (_, _) =>
        {
            try { await Jalan().WaitAsync(TimeSpan.FromSeconds(90)); }
            catch (Exception e) { Gagal.Add(e.ToString()); }
            app.Shutdown();
        };
        app.Run();
        foreach (string g in Gagal) Console.WriteLine($"GAGAL: {g}");
        Console.WriteLine(Gagal.Count == 0 ? "SEMUA LULUS" : $"{Gagal.Count} gagal");
        return Gagal.Count == 0 ? 0 : 1;
    }

    static void Cek(string nama, bool ya, object? dapat = null)
    {
        Console.WriteLine($"{(ya ? "ok   " : "GAGAL")} {nama}{(dapat is null ? "" : $" ({dapat})")}");
        if (!ya) Gagal.Add(nama);
    }

    static async Task Jalan()
    {
        var kotak = new TextBox { Height = 32 };
        var tandai = new Button { Content = "Tandai", Height = 40, Margin = new(0, 10, 0, 0) };
        var kirim = new Button { Content = "Kirim", Height = 40, Margin = new(0, 10, 0, 0) };
        var sandi = new PasswordBox { Height = 32, Margin = new(0, 10, 0, 0) };
        int nTandai = 0, nKirim = 0;
        tandai.Click += (_, _) => nTandai++;
        kirim.Click += (_, _) => nKirim++;
        var isi = new StackPanel { Margin = new(20) };
        foreach (var k in new UIElement[] { kotak, tandai, kirim, sandi }) isi.Children.Add(k);
        var target = new Window { Title = "Target", Width = 420, Height = 300, Left = 60, Top = 60, Background = Brushes.Magenta, Content = isi };
        target.Show();
        target.Activate();
        await Task.Delay(800);

        var simpanan = new Simpanan { Setuju = true };
        simpanan.AturKunci("uji-kunci");
        Cek("kunci terenkripsi bolak-balik", simpanan.Kunci() == "uji-kunci" && !simpanan.KunciTerkunci!.Contains("uji"));

        var layar = System.Windows.Forms.Screen.PrimaryScreen!.Bounds;
        var skala = new Skala(layar.Width, layar.Height);
        string Xy(FrameworkElement e)
        {
            var p = e.PointToScreen(new(e.ActualWidth / 2, e.ActualHeight / 2));
            var t = skala.DariLayar(new((int)p.X - layar.X, (int)p.Y - layar.Y));
            return $$"""{"coordinate":[{{t.X}},{{t.Y}}]}""";
        }
        Console.WriteLine($"layar {layar.Width}x{layar.Height}, gambar {skala.Lebar}x{skala.Tinggi}");

        const string teks = "Halo, café – 15% (ya) 🎬";
        var claude = new ClaudePalsu(
            Balas("tool_use", Komputer("a", "left_click", Xy(kotak)), Komputer("b", "type", $$"""{"text":"{{teks}}"}"""), Komputer("c", "left_click", Xy(tandai))),
            Balas("tool_use", Komputer("d", "left_click", Xy(kirim))),
            Balas("tool_use", Komputer("e", "left_click", Xy(sandi)), Komputer("f", "type", """{"text":"rahasia"}""")),
            Balas("tool_use", Komputer("g", "left_click", Xy(kotak)), Komputer("h", "key", """{"text":"ctrl+a"}"""), Komputer("i", "key", """{"text":"ctrl+c"}"""), Komputer("j", "zoom", """{"region":[0,0,200,100]}""")),
            Balas("end_turn", Teks("Formulirnya sudah diisi dan dikirim. Kolom sandi gue biarkan kosong, isi sendiri ya.")));

        var widget = new Widget(simpanan, _ => claude.Klien);
        widget.Buka();
        await Task.Delay(300);
        Cek("panel dikecualikan dari tangkapan layar", Native.SembunyikanDariTangkapan(new WindowInteropHelper(widget).Handle));
        Foto(widget, "1-masukan");

        // Panel sengaja ditaruh menutupi tombol Tandai: klik Claude harus menembusnya.
        var tengah = tandai.PointToScreen(new(tandai.ActualWidth / 2, tandai.ActualHeight / 2));
        double dpi = VisualTreeHelper.GetDpi(widget).DpiScaleX;
        widget.Left = tengah.X / dpi - widget.ActualWidth / 2;
        widget.Top = tengah.Y / dpi - widget.ActualHeight / 2;

        Task kerja = widget.Mulai("isi formulir");
        var izin = (Border)widget.FindName("PanelIzin");
        for (int i = 0; i < 200 && !izin.IsVisible; i++) await Task.Delay(50);
        Cek("teks terketik", kotak.Text == teks, kotak.Text);
        Cek("klik menembus panel", nTandai == 1, nTandai);
        Cek("tombol Kirim ditanyakan dulu", izin.IsVisible && nKirim == 0);
        await Task.Delay(200);
        Foto(widget, "2-izin");

        // Izin diberikan lewat klik mouse asli, seperti pengguna.
        var boleh = (Button)widget.FindName("TombolIzinkan");
        var b = boleh.PointToScreen(new(boleh.ActualWidth / 2, boleh.ActualHeight / 2));
        Native.Kirim(Native.MouseKe((int)b.X, (int)b.Y));
        Native.GetCursorPos(out var kursor);
        Cek("kursor tepat di piksel tujuan", kursor.X == (int)b.X && kursor.Y == (int)b.Y, $"{kursor.X},{kursor.Y} vs {(int)b.X},{(int)b.Y}");
        await Task.Delay(100);
        Native.Kirim(Native.Mouse(Native.KIRI_TURUN), Native.Mouse(Native.KIRI_NAIK));
        await Task.Delay(300);
        if (widget.Bekerja) Foto(widget, "3-bekerja");
        await kerja;

        Cek("Kirim tertekan sesudah diizinkan", nKirim == 1, nKirim);
        Cek("kolom sandi tetap kosong", sandi.Password.Length == 0);
        Cek("penolakan sandi sampai ke Claude", claude.Jawaban(3).Any(j => (string?)j["tool_use_id"] == "f" && (bool?)j["is_error"] == true));
        Cek("Ctrl+A dan Ctrl+C", Clipboard.GetText() == teks);
        string jawab = ((TextBox)widget.FindName("TeksHasil")).Text;
        Cek("jawaban tampil", jawab.StartsWith("Formulirnya"), jawab);
        await Task.Delay(200);
        var hasil = (FrameworkElement)widget.FindName("TeksHasil");
        double atas = hasil.TransformToAncestor(widget).Transform(new(0, 0)).Y;
        Cek("jawaban tidak terpotong", atas >= 34 && widget.ActualHeight >= atas + hasil.ActualHeight + 60, $"atas {atas}, tinggi {widget.ActualHeight}");
        await FotoLayar(widget, "4-hasil");

        byte[] gambar = Convert.FromBase64String((string)claude.Permintaan[1]["messages"]!.AsArray()[^1]!["content"]!.AsArray()[^1]!["content"]!.AsArray()[^1]!["source"]!["data"]!);
        File.WriteAllBytes(Path.Combine(_folder, "5-yang-dilihat-claude.jpg"), gambar);
        using (var bmp = new System.Drawing.Bitmap(new MemoryStream(gambar)))
        {
            Cek("ukuran tangkapan sesuai", bmp.Width == skala.Lebar && bmp.Height == skala.Tinggi);
            // Tepi jendela target di samping tombol Tandai tertutup panel, tapi Claude tetap melihat magenta.
            var tepi = tandai.PointToScreen(new(-10, tandai.ActualHeight / 2));
            var t = skala.DariLayar(new((int)tepi.X - layar.X, (int)tepi.Y - layar.Y));
            var w = bmp.GetPixel(t.X, t.Y);
            Cek("panel tidak terlihat oleh Claude", w.R > 200 && w.G < 60 && w.B > 200, w);
        }

        // Stop di tengah jalan.
        var lama = new ClaudePalsu(Balas("tool_use", Komputer("a", "wait", """{"duration":60}""")));
        var widget2 = new Widget(simpanan, _ => lama.Klien);
        widget2.Buka();
        Task kerja2 = widget2.Mulai("tunggu");
        await Task.Delay(1200);
        Foto(widget2, "3-bekerja");
        widget2.Hentikan();
        await kerja2.WaitAsync(TimeSpan.FromSeconds(3));
        Cek("stop langsung berhenti", ((TextBox)widget2.FindName("TeksHasil")).Text == "Dihentikan.");

        var atur = new Pengaturan(new Simpanan());
        atur.Show();
        await Task.Delay(300);
        Foto(atur, "6-pengaturan");
        atur.Close();
        widget.Close();
        widget2.Close();
        target.Close();
    }

    /// <summary>Foto dari layar sungguhan, jadi panelnya dibuat bisa tertangkap dulu.</summary>
    static async Task FotoLayar(Window jendela, string nama)
    {
        nint h = new WindowInteropHelper(jendela).Handle;
        Native.SembunyikanDariTangkapan(h, false);
        await Task.Delay(300);
        var p = jendela.PointToScreen(new(0, 0));
        double dpi = VisualTreeHelper.GetDpi(jendela).DpiScaleX;
        using var bmp = new System.Drawing.Bitmap((int)(jendela.ActualWidth * dpi), (int)(jendela.ActualHeight * dpi));
        using (var g = System.Drawing.Graphics.FromImage(bmp)) g.CopyFromScreen((int)p.X, (int)p.Y, 0, 0, bmp.Size);
        bmp.Save(Path.Combine(_folder, nama + ".png"));
        Native.SembunyikanDariTangkapan(h);
    }

    static void Foto(Window jendela, string nama)
    {
        jendela.UpdateLayout();
        var isi = (FrameworkElement)jendela.Content;
        double l = isi.ActualWidth + isi.Margin.Left + isi.Margin.Right, t = isi.ActualHeight + isi.Margin.Top + isi.Margin.Bottom;
        var gambar = new DrawingVisual();
        using (var g = gambar.RenderOpen())
        {
            g.DrawRectangle(jendela.AllowsTransparency ? new SolidColorBrush(Color.FromRgb(0xEA, 0xEA, 0xE8)) : jendela.Background, null, new(0, 0, l, t));
            var kuas = new VisualBrush(isi) { Stretch = Stretch.None, AlignmentX = AlignmentX.Center, AlignmentY = AlignmentY.Center };
            g.DrawRectangle(kuas, null, new(0, 0, l, t));
        }
        var bmp = new RenderTargetBitmap((int)(l * 2), (int)(t * 2), 192, 192, PixelFormats.Pbgra32);
        bmp.Render(gambar);
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(bmp));
        using var f = File.Create(Path.Combine(_folder, nama + ".png"));
        png.Save(f);
    }
}

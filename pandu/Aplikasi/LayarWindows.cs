using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Automation;
using Pandu.Inti;

namespace Pandu;

/// <summary>Panel milik Pandu yang tidak boleh ikut terklik, terketik, atau terlihat oleh Claude.</summary>
interface IPanel
{
    nint Jendela { get; }
    /// <summary>Selama true, klik menembus panel ke aplikasi di belakangnya.</summary>
    void TembusKlik(bool nyala);
    /// <summary>Mengembalikan penutup yang membuat panel tidak ikut tertangkap.</summary>
    IDisposable Sembunyi();
}

/// <summary>Mengendalikan satu monitor.</summary>
sealed class LayarWindows(Rectangle monitor, IPanel panel) : IDesktop
{
    readonly Skala _skala = new(monitor.Width, monitor.Height);
    readonly HashSet<ushort> _tertahan = [];
    bool _kiriTertahan;

    public int Lebar => _skala.Lebar;
    public int Tinggi => _skala.Tinggi;

    Point KeLayar(Titik t)
    {
        Titik p = _skala.KeLayar(t);
        return new(monitor.X + p.X, monitor.Y + p.Y);
    }

    public byte[] TangkapLayar() => Tangkap(monitor, new(Lebar, Tinggi));

    public byte[] Perbesar(Titik a, Titik b)
    {
        double rx = (double)monitor.Width / Lebar, ry = (double)monitor.Height / Tinggi;
        var area = Rectangle.FromLTRB(
            monitor.X + (int)(a.X * rx), monitor.Y + (int)(a.Y * ry),
            monitor.X + Math.Max((int)(a.X * rx) + 1, (int)(b.X * rx)), monitor.Y + Math.Max((int)(a.Y * ry) + 1, (int)(b.Y * ry)));
        double skala = Math.Min((double)Lebar / area.Width, (double)Tinggi / area.Height);
        return Tangkap(area, new(Math.Max(1, (int)(area.Width * skala)), Math.Max(1, (int)(area.Height * skala))));
    }

    byte[] Tangkap(Rectangle area, Size ukuran)
    {
        using var asli = new Bitmap(area.Width, area.Height, PixelFormat.Format24bppRgb);
        using (panel.Sembunyi())
        using (var g = Graphics.FromImage(asli))
            g.CopyFromScreen(area.Location, Point.Empty, area.Size);

        using var hasil = new Bitmap(ukuran.Width, ukuran.Height, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(hasil))
        using (var tepi = new ImageAttributes())
        {
            tepi.SetWrapMode(WrapMode.TileFlipXY);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(asli, new Rectangle(Point.Empty, ukuran), 0, 0, area.Width, area.Height, GraphicsUnit.Pixel, tepi);
        }
        using var aliran = new MemoryStream();
        using var mutu = new EncoderParameters(1) { Param = [new EncoderParameter(Encoder.Quality, 82L)] };
        hasil.Save(aliran, ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid), mutu);
        return aliran.ToArray();
    }

    public Titik PosisiKursor()
    {
        Native.GetCursorPos(out var p);
        return _skala.DariLayar(new(p.X - monitor.X, p.Y - monitor.Y));
    }

    public void Gerak(Titik ke)
    {
        panel.TembusKlik(true);
        Point p = KeLayar(ke);
        Native.Kirim(Native.MouseKe(p.X, p.Y));
        Thread.Sleep(40);
    }

    public void Klik(TombolMouse tombol, int kali, IReadOnlyList<ushort> penyerta)
    {
        panel.TembusKlik(true);
        (uint turun, uint naik) = tombol switch
        {
            TombolMouse.Kanan => (Native.KANAN_TURUN, Native.KANAN_NAIK),
            TombolMouse.Tengah => (Native.TENGAH_TURUN, Native.TENGAH_NAIK),
            _ => (Native.KIRI_TURUN, Native.KIRI_NAIK),
        };
        Dengan(penyerta, () =>
        {
            for (int i = 0; i < kali; i++)
            {
                Native.Kirim(Native.Mouse(turun), Native.Mouse(naik));
                Thread.Sleep(40);
            }
        });
    }

    public void TombolKiri(bool turun)
    {
        panel.TembusKlik(true);
        Native.Kirim(Native.Mouse(turun ? Native.KIRI_TURUN : Native.KIRI_NAIK));
        _kiriTertahan = turun;
    }

    public async Task Seret(Titik dari, Titik ke, IReadOnlyList<ushort> penyerta, CancellationToken batal)
    {
        Gerak(dari);
        Tahan(penyerta, true);
        TombolKiri(true);
        Point a = KeLayar(dari), b = KeLayar(ke);
        const int langkah = 15;
        for (int i = 1; i <= langkah; i++)
        {
            await Task.Delay(15, batal);
            Native.Kirim(Native.MouseKe(a.X + (b.X - a.X) * i / langkah, a.Y + (b.Y - a.Y) * i / langkah));
        }
        await Task.Delay(80, batal);
        TombolKiri(false);
        Tahan(penyerta, false);
    }

    public void Gulir(int datar, int tegak, IReadOnlyList<ushort> penyerta)
    {
        panel.TembusKlik(true);
        Dengan(penyerta, () =>
        {
            for (int i = 0; i < Math.Max(Math.Abs(datar), Math.Abs(tegak)); i++)
            {
                if (tegak != 0) Native.Kirim(Native.Mouse(Native.RODA, 120 * Math.Sign(tegak)));
                if (datar != 0) Native.Kirim(Native.Mouse(Native.RODA_DATAR, 120 * Math.Sign(datar)));
                Thread.Sleep(15);
            }
        });
    }

    public async Task Ketik(string teks, CancellationToken batal)
    {
        int n = 0;
        foreach (char c in teks.ReplaceLineEndings("\n"))
        {
            batal.ThrowIfCancellationRequested();
            PastikanFokus();
            if (c == '\n') Native.Kirim(Native.Kunci(Tombol.Enter, true), Native.Kunci(Tombol.Enter, false));
            else if (c == '\t') Native.Kirim(Native.Kunci(0x09, true), Native.Kunci(0x09, false));
            else Native.Kirim(Native.Huruf(c, true), Native.Huruf(c, false));
            if (++n % 6 == 0) await Task.Delay(10, batal);
        }
        await Task.Delay(30, batal);
    }

    public void Tekan(IReadOnlyList<ushort> tombol)
    {
        PastikanFokus();
        Dengan(tombol, () => Thread.Sleep(20));
    }

    public async Task Tahan(IReadOnlyList<ushort> tombol, TimeSpan lama, CancellationToken batal)
    {
        PastikanFokus();
        Tahan(tombol, true);
        try { await Task.Delay(lama, batal); }
        finally { Tahan(tombol, false); }
    }

    void Dengan(IReadOnlyList<ushort> tombol, Action kerja)
    {
        Tahan(tombol, true);
        try { kerja(); }
        finally { Tahan(tombol, false); }
    }

    void Tahan(IReadOnlyList<ushort> tombol, bool turun)
    {
        foreach (ushort t in turun ? tombol : tombol.Reverse())
        {
            if (turun) _tertahan.Add(t); else _tertahan.Remove(t);
            Native.Kirim(Native.Kunci(t, turun));
        }
    }

    void PastikanFokus()
    {
        if (Native.GetForegroundWindow() == panel.Jendela)
            throw new AksiGagal("No app has keyboard focus. Click the target window first.");
    }

    public void LepasSemua()
    {
        if (_kiriTertahan) TombolKiri(false);
        if (_tertahan.Count > 0) Tahan(_tertahan.ToList(), false);
        panel.TembusKlik(false);
    }

    public Elemen? ElemenDi(Titik titik)
    {
        panel.TembusKlik(true);
        Point p = KeLayar(titik);
        return Cari(() => AutomationElement.FromPoint(new(p.X, p.Y)), klik: true);
    }

    public Elemen? ElemenFokus() => Cari(() => AutomationElement.FocusedElement, klik: false);

    static readonly HashSet<ControlType> Wadah = [ControlType.Window, ControlType.Pane, ControlType.Document];
    static readonly HashSet<ControlType> Kendali =
        [ControlType.Button, ControlType.SplitButton, ControlType.MenuItem, ControlType.Hyperlink, ControlType.ListItem, ControlType.TabItem];

    /// <summary>Beberapa aplikasi lambat atau tidak menjawab, jadi pencariannya dibatasi waktu.</summary>
    static Elemen? Cari(Func<AutomationElement?> ambil, bool klik)
    {
        var kerja = Task.Run(() =>
        {
            try
            {
                AutomationElement? e = ambil();
                if (e is null) return null;
                bool sandi = e.Current.IsPassword;
                // Ikon atau teks di dalam tombol: pakai nama tombolnya.
                if (klik)
                {
                    AutomationElement? atas = e;
                    for (int i = 0; i < 4 && atas is not null; i++, atas = TreeWalker.ControlViewWalker.GetParent(atas))
                        if (Kendali.Contains(atas.Current.ControlType)) { e = atas; break; }
                }
                ControlType jenis = e.Current.ControlType;
                bool abaikan = Wadah.Contains(jenis) || klik && jenis == ControlType.Edit;
                return new Elemen(abaikan ? "" : e.Current.Name ?? "", sandi);
            }
            catch (Exception) { return null; } // Elemennya keburu hilang, atau aplikasinya tidak mendukung.
        });
        return kerja.Wait(1000) ? kerja.Result : null;
    }
}

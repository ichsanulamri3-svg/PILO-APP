using System.Drawing;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Pandu;

/// <summary>Garis di tepi monitor sebagai tanda Claude sedang memegang kendali.</summary>
sealed class Bingkai : Window
{
    readonly nint _jendela;

    public Bingkai()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = System.Windows.Media.Brushes.Transparent;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        IsHitTestVisible = false;
        Title = "Pandu sedang bekerja";
        Content = new System.Windows.Controls.Border
        {
            BorderThickness = new Thickness(3),
            BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xFF, 0x9F, 0x0A)),
        };
        _jendela = new WindowInteropHelper(this).EnsureHandle();
        Native.Gaya(_jendela, Native.WS_EX_TRANSPARENT | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE, true);
        Native.SembunyikanDariTangkapan(_jendela);
    }

    public void Tampil(Rectangle m)
    {
        const uint tanpaAktif = 0x10;
        // Dua kali: yang pertama bisa memicu perubahan DPI kalau monitornya berbeda.
        Native.SetWindowPos(_jendela, -1, m.X, m.Y, m.Width, m.Height, tanpaAktif);
        Show();
        Native.SetWindowPos(_jendela, -1, m.X, m.Y, m.Width, m.Height, tanpaAktif);
    }
}

using System.Windows;
using Forms = System.Windows.Forms;

namespace Pandu;

public partial class App : Application
{
    Mutex? _satu;
    Forms.NotifyIcon? _baki;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _satu = new Mutex(true, @"Local\Pandu-aplikasi", out bool pertama);
        if (!pertama)
        {
            MessageBox.Show("Pandu sudah berjalan. Tekan Ctrl+Alt+Spasi untuk membukanya.", "Pandu");
            Shutdown();
            return;
        }

        var widget = new Widget(Simpanan.Muat());
        MainWindow = widget;

        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Buka", null, (_, _) => widget.Buka());
        menu.Items.Add("Pengaturan", null, (_, _) => widget.BukaPengaturan());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Keluar", null, (_, _) => Shutdown());
        using var ikon = GetResourceStream(new Uri("pack://application:,,,/Pandu;component/pandu.ico"))!.Stream;
        _baki = new() { Text = "Pandu (Ctrl+Alt+Spasi)", Icon = new(ikon, Forms.SystemInformation.SmallIconSize), ContextMenuStrip = menu, Visible = true };
        _baki.MouseClick += (_, k) => { if (k.Button == Forms.MouseButtons.Left) widget.Buka(); };

        widget.Buka();
        if (!widget.PintasanAktif)
            _baki.ShowBalloonTip(6000, "Pandu", "Ctrl+Alt+Spasi sudah dipakai aplikasi lain. Buka Pandu dari ikon ini.", Forms.ToolTipIcon.Info);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        (MainWindow as Widget)?.Hentikan();
        _baki?.Dispose();
        base.OnExit(e);
    }
}

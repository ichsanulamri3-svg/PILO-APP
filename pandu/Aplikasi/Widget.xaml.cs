using System.ComponentModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using Anthropic;
using Anthropic.Exceptions;
using Pandu.Inti;
using Forms = System.Windows.Forms;

namespace Pandu;

public partial class Widget : Window, IPengawas, IPanel
{
    readonly Simpanan _simpanan;
    readonly Func<string, IAnthropicClient> _buatKlien;
    readonly Bingkai _bingkai = new();
    Agen? _agen;
    CancellationTokenSource? _jalan;
    TaskCompletionSource<bool>? _izin;
    nint _jendela, _sebelumnya;
    bool _tersembunyi, _tembus;
    decimal _biaya;

    internal Widget(Simpanan simpanan, Func<string, IAnthropicClient>? buatKlien = null)
    {
        _simpanan = simpanan;
        _buatKlien = buatKlien ?? (kunci => new AnthropicClient { ApiKey = kunci });
        InitializeComponent();
        SizeChanged += (_, e) => { if (e.PreviousSize.Height > 0) Top -= e.NewSize.Height - e.PreviousSize.Height; };
        MouseLeftButtonDown += (_, e) => { if (e.ButtonState == MouseButtonState.Pressed) DragMove(); };
        new WindowInteropHelper(this).EnsureHandle();
    }

    internal bool PintasanAktif { get; private set; }
    internal bool Bekerja => _jalan is not null;
    nint IPanel.Jendela => _jendela;

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        _jendela = new WindowInteropHelper(this).Handle;
        Native.Gaya(_jendela, Native.WS_EX_TOOLWINDOW, true);
        _tersembunyi = Native.SembunyikanDariTangkapan(_jendela);
        PintasanAktif = Native.RegisterHotKey(_jendela, 1, Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT, Tombol.Spasi);
        HwndSource.FromHwnd(_jendela)!.AddHook((nint h, int pesan, nint w, nint l, ref bool beres) =>
        {
            if (pesan == Native.WM_HOTKEY)
            {
                beres = true;
                if (IsVisible && IsActive && !Bekerja) Hide(); else Buka();
            }
            return 0;
        });
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        Hentikan();
        _bingkai.Close();
        base.OnClosing(e);
    }

    internal void Buka()
    {
        nint depan = Native.GetForegroundWindow();
        if (depan != _jendela) _sebelumnya = depan;
        if (!IsVisible)
        {
            Show();
            UpdateLayout();
            var area = SystemParameters.WorkArea;
            Left = area.Left + (area.Width - ActualWidth) / 2;
            Top = area.Bottom - ActualHeight;
        }
        if (Bekerja) return;
        Activate();
        Masukan.Focus();
    }

    internal void Hentikan() => _jalan?.Cancel();

    internal void BukaPengaturan()
    {
        if (Bekerja) return;
        string lama = $"{_simpanan.Model}{_simpanan.Ketelitian}{_simpanan.BatasBiaya}{_simpanan.TanyaTiapAksi}{_simpanan.KunciTerkunci}";
        if (new Pengaturan(_simpanan).ShowDialog() == true
            && lama != $"{_simpanan.Model}{_simpanan.Ketelitian}{_simpanan.BatasBiaya}{_simpanan.TanyaTiapAksi}{_simpanan.KunciTerkunci}")
            Baru();
    }

    internal async Task Mulai(string tugas)
    {
        if (Bekerja || tugas.Length == 0) return;
        if (_simpanan.Kunci() is null || !_simpanan.Setuju)
        {
            BukaPengaturan();
            if (_simpanan.Kunci() is null || !_simpanan.Setuju) return;
        }

        _biaya = 0;
        string? pesan = null;
        using var jalan = _jalan = new CancellationTokenSource();
        try
        {
            if (_agen is null || _agen.Penuh)
                _agen = new Agen(_buatKlien(_simpanan.Kunci()!), new OpsiAgen
                {
                    Model = ModelClaude.Cari(_simpanan.Model),
                    Ketelitian = _simpanan.Ketelitian,
                    BatasBiaya = _simpanan.BatasBiaya,
                    TanyaTiapAksi = _simpanan.TanyaTiapAksi,
                }, this);

            // Fokus keyboard dikembalikan ke aplikasi yang dipakai sebelum Pandu dibuka.
            nint tujuan = Native.IsWindow(_sebelumnya) ? _sebelumnya : 0;
            var monitor = tujuan != 0 ? Forms.Screen.FromHandle(tujuan) : Forms.Screen.FromPoint(Forms.Cursor.Position);
            if (tujuan != 0) Native.SetForegroundWindow(tujuan);
            Native.Gaya(_jendela, Native.WS_EX_NOACTIVATE, true);

            Masukan.Clear();
            TeksSebelumnya.Text = tugas.ReplaceLineEndings(" ");
            TeksLangkah.Text = "Melihat layar";
            Tampil(PanelKerja);
            _bingkai.Tampil(monitor.Bounds);

            using var esc = new Native.PenangkapEsc(Hentikan);
            var layar = new LayarWindows(monitor.Bounds, this);
            var agen = _agen;
            Hasil hasil = await Task.Run(() => agen.Kerjakan(tugas, layar, jalan.Token));
            pesan = hasil.Pesan;
        }
        catch (OperationCanceledException) when (jalan.IsCancellationRequested) { pesan = "Dihentikan."; }
        catch (AnthropicUnauthorizedException) { pesan = "API key ditolak. Periksa lagi di Pengaturan."; }
        catch (AnthropicRateLimitException) { pesan = "Batas pemakaian API tercapai. Tunggu sebentar, lalu coba lagi."; }
        catch (AnthropicApiException e) { pesan = $"Claude API menolak permintaan.\n{e.Message}"; }
        catch (Exception e) when (e is AnthropicIOException or HttpRequestException) { pesan = "Tidak bisa terhubung ke Claude. Periksa internet, lalu coba lagi."; }
        catch (Exception e) { pesan = $"Pandu berhenti karena kesalahan: {e.Message}"; }
        finally
        {
            _jalan = null;
            _bingkai.Hide();
            TembusKlik(false);
            Native.Gaya(_jendela, Native.WS_EX_NOACTIVATE, false);
        }

        TeksHasil.Text = pesan;
        Petunjuk.Text = _biaya > 0 ? $"Lanjutkan, atau tugas baru   (${_biaya:0.000})" : "Lanjutkan, atau tugas baru";
        TombolBaru.Visibility = Visibility.Visible;
        Tampil(PanelHasil, PanelMasukan);
    }

    void Baru()
    {
        _agen = null;
        Petunjuk.Text = "Mau dikerjakan apa?";
        TombolBaru.Visibility = Visibility.Collapsed;
        Tampil(PanelMasukan);
        Masukan.Focus();
    }

    void Tampil(params UIElement[] panel)
    {
        foreach (var p in new UIElement[] { PanelKerja, PanelIzin, PanelHasil, PanelMasukan })
            p.Visibility = panel.Contains(p) ? Visibility.Visible : Visibility.Collapsed;
        bool denyut = panel.Contains(PanelKerja) && !panel.Contains(PanelIzin) && SystemParameters.ClientAreaAnimation;
        Titik.BeginAnimation(OpacityProperty, denyut
            ? new DoubleAnimation(1, 0.25, TimeSpan.FromSeconds(0.8)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = new SineEase() }
            : null);
    }

    // IPengawas, dipanggil dari utas agen.

    public void Langkah(string keterangan) => Dispatcher.BeginInvoke(() =>
    {
        TeksSebelumnya.Text = TeksLangkah.Text;
        TeksLangkah.Text = keterangan;
    });

    void IPengawas.Biaya(decimal total) => Dispatcher.BeginInvoke(() => _biaya = total);

    public async Task<bool> MintaIzin(string ringkasan, CancellationToken batal)
    {
        var izin = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var _ = batal.Register(() => izin.TrySetCanceled(batal));
        await Dispatcher.InvokeAsync(() =>
        {
            _izin = izin;
            TembusKlik(false);
            TeksIzin.Text = ringkasan;
            TeksLangkah.Text = "Menunggu izin";
            if (!IsVisible) Show();
            Tampil(PanelKerja, PanelIzin);
            System.Media.SystemSounds.Asterisk.Play();
        });
        try { return await izin.Task; }
        finally
        {
            await Dispatcher.InvokeAsync(() =>
            {
                _izin = null;
                if (Bekerja) Tampil(PanelKerja);
            });
        }
    }

    // IPanel

    public void TembusKlik(bool nyala)
    {
        if (_tembus == nyala) return;
        _tembus = nyala;
        Native.Gaya(_jendela, Native.WS_EX_TRANSPARENT, nyala);
    }

    public IDisposable Sembunyi()
    {
        if (_tersembunyi) return new Penutup(() => { });
        // Windows lama tidak bisa mengecualikan jendela dari tangkapan, jadi dibuat tak terlihat sesaat.
        Dispatcher.Invoke(() => { Opacity = 0; _bingkai.Opacity = 0; });
        Thread.Sleep(50);
        return new Penutup(() => Dispatcher.Invoke(() => { Opacity = 1; _bingkai.Opacity = 1; }));
    }

    sealed class Penutup(Action tutup) : IDisposable { public void Dispose() => tutup(); }

    // Masukan pengguna

    void Kirim_Click(object s, RoutedEventArgs e) => _ = Mulai(Masukan.Text.Trim());
    void Stop_Click(object s, RoutedEventArgs e) => Hentikan();
    void Izinkan_Click(object s, RoutedEventArgs e) => _izin?.TrySetResult(true);
    void Tolak_Click(object s, RoutedEventArgs e) => _izin?.TrySetResult(false);
    void Baru_Click(object s, RoutedEventArgs e) => Baru();
    void Pengaturan_Click(object s, RoutedEventArgs e) => BukaPengaturan();

    void Dikte_Click(object s, RoutedEventArgs e)
    {
        Activate();
        Masukan.Focus();
        Native.Kirim(Native.Kunci(Tombol.Win, true), Native.Kunci('H', true), Native.Kunci('H', false), Native.Kunci(Tombol.Win, false));
    }

    void Masukan_TextChanged(object s, System.Windows.Controls.TextChangedEventArgs e)
    {
        Petunjuk.Visibility = Masukan.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        TombolKirim.IsEnabled = !string.IsNullOrWhiteSpace(Masukan.Text);
    }

    void Masukan_PreviewKeyDown(object s, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { e.Handled = true; Hide(); }
        else if (e.Key == Key.Enter && Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) { e.Handled = true; Masukan.SelectedText = "\n"; Masukan.CaretIndex += Masukan.SelectionLength; Masukan.SelectionLength = 0; }
        else if (e.Key == Key.Enter) { e.Handled = true; _ = Mulai(Masukan.Text.Trim()); }
    }
}

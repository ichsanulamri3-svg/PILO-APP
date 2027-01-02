using System.Diagnostics;
using System.Globalization;
using System.Windows;
using Pandu.Inti;

namespace Pandu;

public partial class Pengaturan : Window
{
    readonly Simpanan _simpanan;

    internal Pengaturan(Simpanan simpanan)
    {
        _simpanan = simpanan;
        InitializeComponent();
        StatusKunci.Text = simpanan.Kunci() is null ? "Disimpan terenkripsi di PC ini." : "Sudah tersimpan. Isi hanya kalau mau mengganti.";
        PilihModel.ItemsSource = ModelClaude.Semua;
        PilihModel.SelectedItem = ModelClaude.Cari(simpanan.Model);
        PilihTeliti.SelectedIndex = (int)simpanan.Ketelitian;
        Batas.Text = simpanan.BatasBiaya.ToString("0.##", CultureInfo.InvariantCulture);
        TiapAksi.IsChecked = simpanan.TanyaTiapAksi;
        Setuju.IsChecked = simpanan.Setuju;
    }

    void Konsol_Click(object s, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo("https://platform.claude.com/settings/keys") { UseShellExecute = true });

    void Simpan_Click(object s, RoutedEventArgs e)
    {
        string? galat =
            Kunci.Password.Trim().Length == 0 && _simpanan.Kunci() is null ? "Isi API key dulu."
            : !decimal.TryParse(Batas.Text.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal batas) || batas <= 0
                ? "Batas biaya harus angka di atas 0, misalnya 0.50."
            : Setuju.IsChecked != true ? "Centang persetujuan dulu untuk memakai Pandu."
            : null;
        if (galat is not null)
        {
            Galat.Text = galat;
            Galat.Visibility = Visibility.Visible;
            return;
        }

        if (Kunci.Password.Trim().Length > 0) _simpanan.AturKunci(Kunci.Password);
        _simpanan.Model = ((ModelClaude)PilihModel.SelectedItem).Id;
        _simpanan.Ketelitian = (Ketelitian)PilihTeliti.SelectedIndex;
        _simpanan.BatasBiaya = decimal.Parse(Batas.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
        _simpanan.TanyaTiapAksi = TiapAksi.IsChecked == true;
        _simpanan.Setuju = true;
        try { _simpanan.Simpan(); }
        catch (Exception g)
        {
            Galat.Text = $"Pengaturan tidak bisa disimpan: {g.Message}";
            Galat.Visibility = Visibility.Visible;
            return;
        }
        DialogResult = true;
    }
}

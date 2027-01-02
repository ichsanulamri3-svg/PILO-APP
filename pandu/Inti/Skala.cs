namespace Pandu.Inti;

/// <summary>Mengecilkan layar ke ukuran gambar untuk Claude, dan memetakan koordinatnya kembali.</summary>
public sealed class Skala
{
    // Di bawah batas 2576 px / 4784 token gambar, dan cukup kecil supaya tiap langkah tetap cepat.
    public const int SisiTerpanjang = 1456;

    public int LebarLayar { get; }
    public int TinggiLayar { get; }
    public int Lebar { get; }
    public int Tinggi { get; }

    public Skala(int lebarLayar, int tinggiLayar)
    {
        LebarLayar = lebarLayar;
        TinggiLayar = tinggiLayar;
        double rasio = Math.Min(1.0, (double)SisiTerpanjang / Math.Max(lebarLayar, tinggiLayar));
        Lebar = Math.Max(1, (int)Math.Round(lebarLayar * rasio));
        Tinggi = Math.Max(1, (int)Math.Round(tinggiLayar * rasio));
    }

    /// <summary>Titik tengah piksel gambar, dalam piksel layar.</summary>
    public Titik KeLayar(Titik p) => new(
        Math.Clamp((int)((p.X + 0.5) * LebarLayar / Lebar), 0, LebarLayar - 1),
        Math.Clamp((int)((p.Y + 0.5) * TinggiLayar / Tinggi), 0, TinggiLayar - 1));

    public Titik DariLayar(Titik p) => new(
        Math.Clamp((int)((long)p.X * Lebar / LebarLayar), 0, Lebar - 1),
        Math.Clamp((int)((long)p.Y * Tinggi / TinggiLayar), 0, Tinggi - 1));
}

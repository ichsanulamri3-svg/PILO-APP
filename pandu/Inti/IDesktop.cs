namespace Pandu.Inti;

public enum TombolMouse { Kiri, Kanan, Tengah }

public readonly record struct Titik(int X, int Y);

/// <summary>Elemen UI di bawah kursor atau yang sedang fokus, menurut Windows.</summary>
public sealed record Elemen(string Nama, bool KolomSandi);

/// <summary>Semua koordinat di sini memakai piksel tangkapan layar, bukan piksel layar asli.</summary>
public interface IDesktop
{
    int Lebar { get; }
    int Tinggi { get; }

    byte[] TangkapLayar();
    byte[] Perbesar(Titik kiriAtas, Titik kananBawah);
    Titik PosisiKursor();

    void Gerak(Titik ke);
    void Klik(TombolMouse tombol, int kali, IReadOnlyList<ushort> penyerta);
    void TombolKiri(bool turun);
    Task Seret(Titik dari, Titik ke, IReadOnlyList<ushort> penyerta, CancellationToken batal);
    void Gulir(int datar, int tegak, IReadOnlyList<ushort> penyerta);

    Task Ketik(string teks, CancellationToken batal);
    void Tekan(IReadOnlyList<ushort> tombol);
    Task Tahan(IReadOnlyList<ushort> tombol, TimeSpan lama, CancellationToken batal);

    /// <summary>Melepas semua tombol mouse dan keyboard yang masih tertahan.</summary>
    void LepasSemua();

    Elemen? ElemenDi(Titik titik);
    Elemen? ElemenFokus();
}

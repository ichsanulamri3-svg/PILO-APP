<p align="center"><img src="gambar/utama.png" alt="Pilo di tepi atas layar, menampilkan lagu yang sedang diputar beserta liriknya"></p>

Pilo adalah pil kecil di tepi atas layar Windows. Klik untuk membukanya, dan yang sering dibutuhkan ada di sana: musik, timer, jadwal sholat, titipan file, dan pencarian.

**[Unduh Pilo-Setup.exe](../../releases/latest/download/Pilo-Setup.exe)** untuk Windows 10 dan 11. Gratis.

Tanpa pemasang: [Pilo-Portable.zip](../../releases/latest/download/Pilo-Portable.zip). Semua versi ada di [halaman rilis](../../releases).

## Isinya

| | |
| --- | --- |
| <img src="gambar/timer.png" alt="Halaman timer"> | <img src="gambar/sholat.png" alt="Halaman jadwal sholat"> |
| **Timer.** Atur dari pil, atau ketik "timer 10 menit" di pencarian. | **Jadwal sholat.** Kriteria Kemenag, dihitung di komputer sendiri, lengkap dengan pengingat. |
| <img src="gambar/rak.png" alt="Halaman rak file"> | <img src="gambar/cari.png" alt="Halaman pencarian"> |
| **Rak file.** Seret file ke pil untuk dititip, lalu seret keluar saat dibutuhkan. | **Pencarian.** Aplikasi, file, hitungan, web, atau tanya AI. |

Selain itu:

- Kontrol musik dari Spotify, browser, dan pemutar lain, dengan lirik berjalan untuk Spotify di aplikasi, Chrome, dan Edge
- Atur kecerahan layar laptop dan monitor luar yang mendukung DDC/CI
- Tampilan volume, kecerahan layar, baterai, dan perangkat audio
- Tanda saat kamera atau mikrofon sedang dipakai
- Bentuk pil atau notch, bahan hitam atau glass, empat ukuran, tiga posisi

### Tidak menutupi tab browser

<img src="gambar/garis.png" alt="Garis tipis di atas deretan tab browser">

Kalau ada browser di belakangnya, Pilo mengecil jadi garis tipis yang tembus klik. Diamkan kursor di garis itu untuk memunculkannya lagi. Di atas aplikasi lain, Pilo tetap jadi pil.

## Pasang

1. Unduh `Pilo-Setup.exe`, buka, lalu klik **Pasang**.
2. Kalau muncul "Windows melindungi PC Anda" (Windows protected your PC), klik **Info selengkapnya** (More info), lalu **Tetap jalankan** (Run anyway).

Peringatan itu muncul karena Pilo belum punya sertifikat penerbit berbayar. Kalau ingin memastikan filenya asli, cocokkan SHA-256 dengan yang tertulis di halaman rilis:

```powershell
Get-FileHash .\Pilo-Setup.exe
```

Di PC dengan **Smart App Control** aktif, Windows memblokir Pilo sepenuhnya dan tidak ada tombol untuk melanjutkan. Pilo belum bisa dipakai di sana.

## Cara pakai

| Lakukan | Hasilnya |
| --- | --- |
| Klik pil | Membuka Pilo |
| Gulir di atas pil | Mengatur volume |
| `Shift` + gulir di atas pil | Mengatur kecerahan layar |
| Diamkan kursor saat musik diputar | Melihat judul lagu |
| Seret file ke pil | Menitipkan file di rak |
| `Alt` + `Shift` + `Spasi` | Membuka pencarian |
| Klik kanan pil | Pengaturan dan Keluar |

Panduan lengkap dan solusi masalah umum ada di `BACA SAYA.txt` di dalam versi portable.

## Privasi

Pilo tidak mengumpulkan data. Pengaturan disimpan di `%AppData%\Pilo`.

Satu-satunya data yang dikirim adalah judul, artis, album, dan durasi lagu ke [lrclib.net](https://lrclib.net) untuk mencari lirik. Ini berlaku untuk Spotify, dan untuk lagu di browser yang situsnya mengirim nama album. Matikan di Pengaturan > Lirik. Browser hanya terbuka kalau hasil web atau "Tanya AI" dipilih.

## Masalah dan saran

Tulis di [Issues](../../issues). Sertakan versi Windows, versi Pilo, dan langkah sampai masalahnya muncul.

## Lisensi

Pilo gratis dipakai. Kode sumbernya tidak disertakan di sini. Ikon dari Phosphor (MIT) dan huruf Inter (OFL 1.1), teks lengkapnya di [LISENSI-PIHAK-KETIGA.txt](LISENSI-PIHAK-KETIGA.txt).

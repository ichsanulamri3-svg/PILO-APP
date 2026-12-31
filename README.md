<p align="center"><img src="gambar/utama.png" alt="Pilo di tepi atas layar, menampilkan lagu yang sedang diputar beserta liriknya"></p>

Pilo adalah pil kecil di tepi atas layar Windows. Klik untuk membukanya, dan yang sering dibutuhkan ada di sana: musik, cuaca, kalender, timer, jadwal sholat, titipan file, dan pencarian.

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

### Cuaca dari BMKG

<img src="gambar/cuaca.png" width="500" alt="Halaman cuaca untuk Kemayoran, Jakarta Pusat">

Pilih kelurahan sekali, lalu prakiraannya tampil per 3 jam sampai lusa. Kalau hujan diperkirakan mulai dalam satu jam, kabarnya muncul sebentar di pil. Klik "Sumber: BMKG" untuk membuka prakiraan aslinya.

### Kalender dengan tanggal merah

<img src="gambar/kalender.png" width="500" alt="Halaman kalender Maret 2027 dengan libur nasional, cuti bersama, dan tanda buatan sendiri">

Klik jam di Pilo untuk membukanya. Kotak merah penuh adalah libur nasional, garis merah saja adalah cuti bersama, sesuai SKB 3 Menteri untuk 2026 dan 2027.

Klik satu tanggal untuk menandainya: tulis catatan, lalu pilih warna, ulangan, dan pengingat. Pengingatnya muncul di pil mulai jam 8 pagi. Belum tersambung ke Google Calendar.

### Putar lagu Spotify dari pencarian

Ketik judulnya, pilih, lalu `Enter`. Awali dengan "lagu" kalau hanya mau lagu, misalnya "lagu yellow". Suaranya tetap keluar dari aplikasi Spotify.

Fitur ini perlu Spotify Premium dan disambungkan sekali:

1. Di Pilo, buka **Pengaturan > Cari lagu di Spotify**. Klik **Salin** di baris Redirect URI, lalu **Buka dashboard**.
2. Masuk dengan akun Premium, klik **Create app**, isi nama dan deskripsi, tempel Redirect URI, lalu **Save**. Kalau ditanya API yang dipakai, pilih **Web API**.
3. Salin **Client ID** ke Pilo. Client Secret tidak dipakai, jangan dibagikan ke siapa pun.
4. Klik **Hubungkan**, lalu setujui di browser. Izinnya berlaku 6 bulan.

Tanpa disambungkan, "lagu yellow" membuka hasil pencariannya di Spotify.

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

Pilo tidak mengumpulkan data. Pengaturan, tanda, dan catatan kalender disimpan di `%AppData%\Pilo`.

Data yang dikirim hanya ini:

- **Lirik.** Judul, artis, album, dan durasi lagu ke [lrclib.net](https://lrclib.net). Ini berlaku untuk Spotify, dan untuk lagu di browser yang situsnya mengirim nama album. Matikan di Pengaturan > Lirik.
- **Cuaca.** Kode kelurahan yang dipilih ke [bmkg.go.id](https://www.bmkg.go.id), tiap satu jam. Tidak ada yang dikirim sebelum kelurahan dipilih. Matikan di Pengaturan > Cuaca.
- **Spotify, hanya setelah disambungkan.** Teks pencarian dan perintah putar ke Spotify. Kalau "Lagu ikut di setiap pencarian" dimatikan, hanya teks yang diawali "lagu" atau "putar". Izin masuknya disimpan terkunci di komputer ini.

Sekali seminggu Pilo juga mengunduh [daftar tanggal merah](libur.txt) dari halaman ini. Isi kalender tidak ikut dikirim. Matikan di Pengaturan > Kalender.

Browser hanya terbuka kalau hasil web atau "Tanya AI" dipilih, saat sumber cuaca atau tanggal merah diklik, atau saat menyambungkan Spotify.

## Masalah dan saran

Tulis di [Issues](../../issues). Sertakan versi Windows, versi Pilo, dan langkah sampai masalahnya muncul.

## Lisensi

Pilo gratis dipakai. Kode sumbernya tidak disertakan di sini. Prakiraan cuaca dari BMKG. Ikon dari Phosphor (MIT), huruf Inter (OFL 1.1), dan daftar kode wilayah dari [cahyadsn/wilayah](https://github.com/cahyadsn/wilayah) (MIT), teks lengkapnya di [LISENSI-PIHAK-KETIGA.txt](LISENSI-PIHAK-KETIGA.txt).

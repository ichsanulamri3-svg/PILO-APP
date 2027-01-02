# Pandu

Panel kecil di Windows yang mengerjakan tugas di PC lewat Claude. Tulis atau ucapkan maunya, lalu Claude melihat layar, mengklik, dan mengetik sendiri.

Butuh Windows 10 versi 2004 atau lebih baru (64-bit), atau Windows 11, dan API key dari [Claude Console](https://platform.claude.com/settings/keys). Pemakaian API ditagih terpisah dari langganan Claude.

## Pakai

1. Buka `Pandu.exe`. Kalau muncul "Windows melindungi PC Anda", klik **Info selengkapnya**, lalu **Tetap jalankan**.
2. Isi API key di **Pengaturan**, baca peringatannya, centang setuju, lalu **Simpan**.
3. Tulis tugasnya, lalu tekan `Enter`.

| Tekan | Hasilnya |
| --- | --- |
| `Ctrl+Alt+Spasi` | Membuka atau menutup Pandu |
| `Enter` / `Shift+Enter` | Memulai tugas / baris baru |
| `Esc` saat bekerja | Menghentikan Claude saat itu juga |

Ikon mikrofon membuka dikte bawaan Windows (`Win+H`). Bahasa yang bisa dipakai mengikuti bahasa dikte di Windows.

Garis oranye di tepi layar berarti Claude sedang memegang kendali. Jangan pakai mouse atau keyboard dulu, supaya kliknya tidak meleset.

## Pengaman

- Sebelum langkah yang susah dibatalkan, Claude diminta bertanya dulu. Di luar itu, tombol bernama seperti Kirim, Hapus, atau Bayar selalu dicegat oleh Pandu sendiri.
- Pandu menolak mengetik di kolom sandi.
- Tiap tugas berhenti di batas biaya (bawaan $1) atau 50 langkah.
- **Tanya dulu sebelum tiap klik dan ketikan** bisa dinyalakan di Pengaturan.
- API key disimpan terenkripsi dengan akun Windows yang dipakai.

Pengaman ini mengurangi risiko, bukan menghilangkannya. Pencegat tombol membaca nama dari Windows, jadi tombol tanpa nama bisa lolos. Claude juga bisa salah klik atau terpengaruh tulisan di halaman web. Awasi selama bekerja, dan jangan dipakai saat internet banking atau file rahasia terbuka.

Selama tugas berjalan, tangkapan layar monitor itu dikirim ke Anthropic. Opus 5.6 mewajibkan penyimpanan data 30 hari.

## Batasan

- Satu tugas hanya mengendalikan satu monitor, yaitu monitor tempat aplikasi terakhir dipakai.
- Aplikasi yang dijalankan sebagai administrator tidak bisa dikendalikan.

## Kembangkan

Butuh .NET SDK 10.

```powershell
dotnet run --project Aplikasi
dotnet test Uji
dotnet run --project UjiWindows -- hasil
```

`Inti` berisi percakapan dengan Claude dan pengaman, tanpa bergantung pada Windows. `Aplikasi` berisi panel dan kendali mouse, keyboard, serta layar. `UjiWindows` menjalankan semuanya di desktop sungguhan dengan Claude tiruan, jadi tidak memakai API.

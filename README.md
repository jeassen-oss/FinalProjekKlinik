# Klinik Sehat (Aplikasi Reservasi Klinik)

Klinik Sehat adalah aplikasi web buat bikin janji ketemu dokter dari rumah. Jadi pasien nggak perlu datang atau telepon ke klinik dulu cuma buat daftar.

Pasien tinggal lihat jadwal dokter, pilih tanggal yang masih ada tempatnya, tulis keluhan, lalu kirim. Admin klinik nanti yang cek dan setujui janjinya.

Yang bikin aplikasi ini beda: aplikasinya sendiri yang ngecek. Kalau dokternya nggak praktik di hari itu, tanggalnya sudah lewat, kuotanya sudah penuh, atau pasien sudah punya janji yang sama, janjinya langsung ditolak. Jadi nggak ada jadwal yang bentrok.

## Dibuat oleh

| Nama | NIM | GitHub |
|---|---|---|
| Christoper Hiero Barus | 2481036 | christoperbarus24-ai |
| Jeassen Andrew Silitonga | 2481037 | jeassen-oss |

Tugas akhir mata kuliah Pemrograman Framework .NET, Fakultas Teknologi Informasi, Universitas Advent Indonesia, 2026.

## Dibuat pakai apa

- ASP.NET Core MVC (.NET 8) dan bahasa C#
- Razor Views (file .cshtml) untuk tampilan
- MySQL untuk database, disambungkan lewat Entity Framework Core
- Swagger untuk coba-coba REST API

## Akun untuk mencoba

| Username | Peran |
|---|---|
| admin | Admin klinik |
| christoper | Pasien |
| jeassen | Pasien |

Password-nya nggak ditulis di sini supaya aman. Tanya ke anggota kelompok. Kalau mau, kamu juga bisa bikin akun pasien sendiri lewat menu **Daftar pasien**.

## Apa saja yang bisa dilakukan

**Tanpa login**
- Lihat dokter yang praktik hari ini di halaman Beranda.
- Lihat semua jadwal dokter, bisa dipilah per spesialisasi atau per hari.
- Daftar jadi pasien.

**Sebagai pasien**
- Bikin janji temu. Yang ditampilkan cuma tanggal yang cocok dengan hari praktik dokter, lengkap dengan sisa kuotanya.
- Lihat status janji: menunggu, disetujui, ditolak, selesai, atau dibatalkan.
- Batalkan janji sendiri.
- Ubah data diri.

**Sebagai admin**
- Lihat ringkasan dan janji yang perlu disetujui di Dashboard.
- Setujui, tolak, atau tandai janji yang sudah selesai.
- Tambah, lihat, ubah, dan hapus data dokter, spesialisasi, jadwal praktik, dan pasien.

## REST API

Selain tampilan web, data janji temu juga bisa diakses lewat API di alamat `/api/appointments`.

| Method | Alamat | Gunanya |
|---|---|---|
| GET | /api/appointments | Lihat daftar janji |
| GET | /api/appointments/{id} | Lihat satu janji |
| POST | /api/appointments | Pasien bikin janji baru |
| PUT | /api/appointments/{id} | Admin ganti status, pasien ganti tanggal atau keluhan |
| DELETE | /api/appointments/{id} | Admin hapus, pasien batalkan janji |

Cara mencobanya:
1. Login dulu di aplikasi.
2. Buka tab baru ke https://localhost:61463/swagger
3. Klik salah satu baris API, klik **Try it out**, isi datanya, lalu klik **Execute**.

Kalau keluar kode 401 berarti belum login. Kalau keluar 403 berarti akunnya nggak punya izin, misalnya admin mencoba bikin janji.

## Pembagian tugas

| Nama | Yang dikerjakan |
|---|---|
| Jeassen Andrew Silitonga | Menyiapkan proyek, model, dan sambungan database; halaman spesialisasi; login, daftar pasien, beranda, dan dashboard; janji temu dan persetujuan admin; file database klinik.sql; README ini |
| Christoper Hiero Barus | Tampilan dan tema; halaman dokter; jadwal dokter; data pasien dan data diri; REST API dan Swagger; uji coba seluruh aplikasi dan perbaikannya; rilis versi 1.0 |

## Cara kami bekerja bareng di GitHub

Setiap fitur dikerjakan di branch sendiri, misalnya `feature/dokter` atau `feature/rest-api`. Setelah selesai, kami buat Pull Request, lalu teman yang satunya mengecek dan menggabungkannya (merge) ke `main`. Sebelum mulai kerja, kami selalu `git pull` dulu supaya kodenya nggak ketinggalan dan nggak bentrok.

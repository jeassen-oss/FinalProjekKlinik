-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Waktu pembuatan: 05 Des 2026 pada 13.04
-- Versi server: 10.4.32-MariaDB
-- Versi PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `klinik`
--

-- --------------------------------------------------------

--
-- Struktur dari tabel `appointments`
--

CREATE TABLE `appointments` (
  `id` int(11) NOT NULL,
  `patientId` int(11) NOT NULL,
  `doctorId` int(11) NOT NULL,
  `appointmentDate` date NOT NULL,
  `appointmentTime` time DEFAULT NULL,
  `complaint` text DEFAULT NULL,
  `status` varchar(20) NOT NULL DEFAULT 'Pending',
  `scheduleId` int(11) DEFAULT NULL,
  `queueNumber` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data untuk tabel `appointments`
--

INSERT INTO `appointments` (`id`, `patientId`, `doctorId`, `appointmentDate`, `appointmentTime`, `complaint`, `status`, `scheduleId`, `queueNumber`) VALUES
(5, 3, 2, '2026-11-27', NULL, 'gigi saya sakit', 'Completed', 9, 1),
(7, 3, 1, '2026-11-30', NULL, NULL, 'Completed', 1, 2),
(8, 4, 1, '2026-11-30', NULL, NULL, 'Completed', 1, 3),
(9, 4, 1, '2026-12-02', NULL, 'sakit hati ', 'Completed', 3, 1),
(10, 4, 1, '2026-12-09', NULL, 'kantong kering', 'Completed', 3, 1);

-- --------------------------------------------------------

--
-- Struktur dari tabel `doctors`
--

CREATE TABLE `doctors` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `specialtyId` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data untuk tabel `doctors`
--

INSERT INTO `doctors` (`id`, `name`, `phone`, `specialtyId`) VALUES
(1, 'dr. Anita Wijaya', '0811-2222-3333', 1),
(2, 'drg. Rudi Hartono', '0812-4444-5555', 5),
(3, 'dr. Maya Sari, Sp.A', '0813-6666-7777', 2),
(4, 'dr. Bambang Susilo, Sp.PD', '0856-1234-5678', 4),
(6, 'dr. Andi Pratama', '081200000001', 7),
(7, 'dr. Siti Rahmawati', '081200000002', 7),
(8, 'dr. Budi Santoso, Sp.PD', '081200000003', 8),
(9, 'dr. Rina Wulandari, Sp.A', '081200000004', 9),
(10, 'dr. Maya Kusuma, Sp.OG', '081200000005', 10),
(11, 'drg. Dimas Aditya', '081200000006', 11),
(12, 'dr. Hendra Wijaya, Sp.M', '081200000007', 12),
(13, 'dr. Lestari Putri, Sp.THT', '081200000008', 13),
(14, 'dr. Fajar Nugroho, Sp.KK', '081200000009', 14),
(15, 'dr. Agus Salim, Sp.S', '081200000010', 15),
(16, 'dr. Nadia Permata, Sp.JP', '081200000011', 16);

-- --------------------------------------------------------

--
-- Struktur dari tabel `patients`
--

CREATE TABLE `patients` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `birthDate` date DEFAULT NULL,
  `gender` varchar(20) DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `address` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data untuk tabel `patients`
--

INSERT INTO `patients` (`id`, `name`, `birthDate`, `gender`, `phone`, `address`) VALUES
(3, 'christoper', '2006-11-27', 'Laki-laki', '081260928861', 'UNAI'),
(4, 'jeassen silitonga', '2006-12-13', 'Laki-laki', '081260928861', 'SUMATERA UTARA');

-- --------------------------------------------------------

--
-- Struktur dari tabel `schedules`
--

CREATE TABLE `schedules` (
  `id` int(11) NOT NULL,
  `doctorId` int(11) NOT NULL,
  `day` varchar(20) DEFAULT NULL,
  `startTime` time DEFAULT NULL,
  `endTime` time DEFAULT NULL,
  `quota` int(11) NOT NULL DEFAULT 10
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data untuk tabel `schedules`
--

INSERT INTO `schedules` (`id`, `doctorId`, `day`, `startTime`, `endTime`, `quota`) VALUES
(1, 1, 'Senin', '10:00:00', '12:00:00', 4),
(2, 1, 'Selasa', '09:00:00', '12:00:00', 5),
(3, 1, 'Rabu', '13:00:00', '17:00:00', 5),
(5, 1, 'Kamis', '13:00:00', '13:00:00', 5),
(6, 1, 'Jumat', '08:00:00', '10:00:00', 3),
(7, 2, 'Rabu', '08:00:00', '11:00:00', 4),
(8, 2, 'Kamis', '13:00:00', '16:00:00', 4),
(9, 2, 'Jumat', '13:00:00', '16:00:00', 5),
(10, 3, 'Senin', '10:00:00', '12:00:00', 3),
(11, 3, 'Selasa', '13:00:00', '17:00:00', 5),
(12, 3, 'Jumat', '13:00:00', '16:30:00', 5),
(13, 4, 'Senin', '13:00:00', '17:00:00', 5),
(14, 4, 'Rabu', '08:00:00', '12:00:00', 5),
(15, 4, 'Jumat', '08:00:00', '11:30:00', 5),
(16, 6, 'Senin', '08:00:00', '12:00:00', 15),
(17, 6, 'Rabu', '08:00:00', '12:00:00', 15),
(18, 6, 'Jumat', '08:00:00', '11:00:00', 15),
(19, 7, 'Selasa', '13:00:00', '17:00:00', 15),
(20, 7, 'Kamis', '13:00:00', '17:00:00', 15),
(21, 7, 'Sabtu', '08:00:00', '12:00:00', 15),
(22, 8, 'Senin', '13:00:00', '16:00:00', 10),
(23, 8, 'Kamis', '09:00:00', '12:00:00', 10),
(24, 9, 'Selasa', '09:00:00', '12:00:00', 12),
(25, 9, 'Jumat', '13:00:00', '16:00:00', 12),
(26, 10, 'Rabu', '13:00:00', '17:00:00', 10),
(27, 10, 'Sabtu', '09:00:00', '12:00:00', 10),
(28, 11, 'Senin', '09:00:00', '15:00:00', 8),
(29, 11, 'Kamis', '09:00:00', '15:00:00', 8),
(30, 12, 'Rabu', '09:00:00', '12:00:00', 8),
(31, 12, 'Sabtu', '13:00:00', '16:00:00', 8),
(32, 13, 'Selasa', '13:00:00', '16:00:00', 10),
(33, 13, 'Jumat', '09:00:00', '12:00:00', 10),
(34, 14, 'Senin', '15:00:00', '18:00:00', 10),
(35, 14, 'Kamis', '15:00:00', '18:00:00', 10),
(36, 15, 'Rabu', '15:00:00', '18:00:00', 8),
(37, 15, 'Sabtu', '09:00:00', '12:00:00', 8),
(38, 16, 'Selasa', '15:00:00', '18:00:00', 8),
(39, 16, 'Jumat', '14:00:00', '17:00:00', 8);

-- --------------------------------------------------------

--
-- Struktur dari tabel `specialties`
--

CREATE TABLE `specialties` (
  `id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `description` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data untuk tabel `specialties`
--

INSERT INTO `specialties` (`id`, `name`, `description`) VALUES
(1, 'Dokter Umum', NULL),
(2, 'Dokter Anak', NULL),
(4, 'Dokter Penyakit Dalam', NULL),
(5, 'Dokter Gigi', NULL),
(7, 'Umum', 'Pemeriksaan dan pengobatan keluhan umum sehari-hari.'),
(8, 'Penyakit Dalam', 'Penyakit organ dalam dewasa seperti diabetes, hipertensi, dan lambung.'),
(9, 'Anak', 'Kesehatan bayi, anak, dan remaja termasuk imunisasi.'),
(10, 'Kandungan dan Kebidanan', 'Pemeriksaan kehamilan dan kesehatan reproduksi wanita.'),
(11, 'Gigi dan Mulut', 'Perawatan gigi, gusi, dan kesehatan mulut.'),
(12, 'Mata', 'Pemeriksaan penglihatan dan penyakit mata.'),
(13, 'THT', 'Penyakit telinga, hidung, dan tenggorokan.'),
(14, 'Kulit dan Kelamin', 'Penyakit kulit, rambut, dan kuku.'),
(15, 'Saraf', 'Gangguan sistem saraf seperti sakit kepala kronis dan vertigo.'),
(16, 'Jantung', 'Pemeriksaan dan penanganan penyakit jantung dan pembuluh darah.');

-- --------------------------------------------------------

--
-- Struktur dari tabel `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `role` varchar(20) NOT NULL DEFAULT 'Staff',
  `token` varchar(64) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `patientId` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data untuk tabel `users`
--

INSERT INTO `users` (`id`, `username`, `password`, `role`, `token`, `created_at`, `patientId`) VALUES
(1, 'admin', '$2y$10$5ihc2SRFpZRmcskzH9UF.uIMH/T.7pOnZh1.R/ZR.zzxbUvTpEEvG', 'Admin', '2b57d406c68c03151f37510db92eb4ee5a8bea445f020a5e5abf4dd46e9f8fc2', '2026-11-25 03:22:01', NULL),
(4, 'christoper', '$2y$10$vvbCZLCvIzBmwDeXHSUOROovfYVvNVVfWDokjRwM5uWujZZ/grkVG', 'Pasien', '083729fe7cac2032791458eeeb155915105de2fcdb34ce9bc91012d1f54300c4', '2026-11-27 05:54:31', 3),
(5, 'jeassen', '$2y$10$t8YNRQdMm6JyIfdxTNVVTuqIE/kxjI1l0BJfwSpGyr7Ai53eSwCQO', 'Pasien', '8e743b4ced4b262685efd5f3748568290f827d7a75bc51d97922fba7663217a2', '2026-11-27 13:29:11', 4);

--
-- Indexes for dumped tables
--

--
-- Indeks untuk tabel `appointments`
--
ALTER TABLE `appointments`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `uq_appointments_queue` (`doctorId`,`appointmentDate`,`queueNumber`),
  ADD KEY `patientId` (`patientId`),
  ADD KEY `fk_app_schedule` (`scheduleId`);

--
-- Indeks untuk tabel `doctors`
--
ALTER TABLE `doctors`
  ADD PRIMARY KEY (`id`),
  ADD KEY `specialtyId` (`specialtyId`);

--
-- Indeks untuk tabel `patients`
--
ALTER TABLE `patients`
  ADD PRIMARY KEY (`id`);

--
-- Indeks untuk tabel `schedules`
--
ALTER TABLE `schedules`
  ADD PRIMARY KEY (`id`),
  ADD KEY `doctorId` (`doctorId`);

--
-- Indeks untuk tabel `specialties`
--
ALTER TABLE `specialties`
  ADD PRIMARY KEY (`id`);

--
-- Indeks untuk tabel `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD KEY `fk_user_patient` (`patientId`);

--
-- AUTO_INCREMENT untuk tabel yang dibuang
--

--
-- AUTO_INCREMENT untuk tabel `appointments`
--
ALTER TABLE `appointments`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT untuk tabel `doctors`
--
ALTER TABLE `doctors`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT untuk tabel `patients`
--
ALTER TABLE `patients`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT untuk tabel `schedules`
--
ALTER TABLE `schedules`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=40;

--
-- AUTO_INCREMENT untuk tabel `specialties`
--
ALTER TABLE `specialties`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT untuk tabel `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Ketidakleluasaan untuk tabel pelimpahan (Dumped Tables)
--

--
-- Ketidakleluasaan untuk tabel `appointments`
--
ALTER TABLE `appointments`
  ADD CONSTRAINT `appointments_ibfk_1` FOREIGN KEY (`patientId`) REFERENCES `patients` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `appointments_ibfk_2` FOREIGN KEY (`doctorId`) REFERENCES `doctors` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_app_schedule` FOREIGN KEY (`scheduleId`) REFERENCES `schedules` (`id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Ketidakleluasaan untuk tabel `doctors`
--
ALTER TABLE `doctors`
  ADD CONSTRAINT `doctors_ibfk_1` FOREIGN KEY (`specialtyId`) REFERENCES `specialties` (`id`) ON UPDATE CASCADE;

--
-- Ketidakleluasaan untuk tabel `schedules`
--
ALTER TABLE `schedules`
  ADD CONSTRAINT `schedules_ibfk_1` FOREIGN KEY (`doctorId`) REFERENCES `doctors` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ketidakleluasaan untuk tabel `users`
--
ALTER TABLE `users`
  ADD CONSTRAINT `fk_user_patient` FOREIGN KEY (`patientId`) REFERENCES `patients` (`id`) ON DELETE SET NULL ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

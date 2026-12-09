using System;
using System.Collections.Generic;
using System.Linq;
using TugasPertemuan13.Models;

namespace TugasPertemuan13.Services
{
    public static class DataSeedService
    {
        public static List<Barang> BuatDataBarang()
        {
            return new List<Barang>
            {
                new Barang("BRG001", "Laptop ThinkPad E14", "Elektronik", 11500000m, 7),
                new Barang("BRG002", "Monitor IPS 24 Inci", "Elektronik", 2150000m, 12),
                new Barang("BRG003", "Keyboard Mekanikal TKL", "Aksesoris", 680000m, 18),
                new Barang("BRG004", "Mouse Wireless Ergonomis", "Aksesoris", 320000m, 25),
                new Barang("BRG005", "SSD NVMe 1TB Gen4", "Penyimpanan", 1450000m, 14),
                new Barang("BRG006", "Flashdisk USB 3.2 64GB", "Penyimpanan", 125000m, 40),
                new Barang("BRG007", "Router Wi-Fi 6 Dual Band", "Jaringan", 890000m, 9),
                new Barang("BRG008", "Kabel LAN Cat6 10 Meter", "Jaringan", 85000m, 30),
                new Barang("BRG009", "Webcam Full HD 1080p", "Aksesoris", 540000m, 11),
                new Barang("BRG010", "Headset USB Noise Cancelling", "Aksesoris", 475000m, 15),
                new Barang("BRG011", "Printer Inkjet Multifungsi", "Elektronik", 2450000m, 5),
                new Barang("BRG012", "Hub USB-C 7 Port", "Aksesoris", 390000m, 20),
                new Barang("BRG013", "Harddisk Eksternal 2TB", "Penyimpanan", 1120000m, 8),
                new Barang("BRG014", "Switch Gigabit 8 Port", "Jaringan", 430000m, 13),
                new Barang("BRG015", "Speaker Desktop Stereo", "Elektronik", 310000m, 16),
                new Barang("BRG016", "Cooling Pad Laptop 15 Inci", "Aksesoris", 215000m, 22)
            };
        }

        public static List<Produk> BuatDataProduk()
        {
            return new List<Produk>
            {
                new Produk("PRD001", "Laptop Asus Vivobook 14", "Elektronik", 8750000m, 6),
                new Produk("PRD002", "Monitor LED 27 Inci QHD", "Elektronik", 3650000m, 9),
                new Produk("PRD003", "Proyektor Mini HD", "Elektronik", 2950000m, 0),
                new Produk("PRD004", "Printer Laser Monokrom", "Elektronik", 2100000m, 4),
                new Produk("PRD005", "Scanner Dokumen Portable", "Elektronik", 1750000m, 3),
                new Produk("PRD006", "Tas Laptop O'Neil 15 Inci", "Aksesoris", 425000m, 14),
                new Produk("PRD007", "Mouse Wireless Silent", "Aksesoris", 245000m, 28),
                new Produk("PRD008", "Keyboard Bluetooth Slim", "Aksesoris", 385000m, 15),
                new Produk("PRD009", "Deskmat Kulit Sintetis", "Aksesoris", 145000m, 0),
                new Produk("PRD010", "Adaptor USB-C GaN 65W", "Aksesoris", 360000m, 19),
                new Produk("PRD011", "Kursi Kerja Jaring Sandaran Tinggi", "Perabot Kantor", 1650000m, 5),
                new Produk("PRD012", "Meja Komputer Minimalis 120cm", "Perabot Kantor", 1250000m, 7),
                new Produk("PRD013", "Lampu Meja LED Lipat", "Perabot Kantor", 215000m, 18),
                new Produk("PRD014", "Rak Monitor Kayu", "Perabot Kantor", 190000m, 0),
                new Produk("PRD015", "Laci Dokumen 3 Susun", "Perabot Kantor", 480000m, 10),
                new Produk("PRD016", "Buku Catatan Hardcover A5", "Alat Tulis", 48000m, 45),
                new Produk("PRD017", "Pulpen Gel Hitam (Box 12)", "Alat Tulis", 55000m, 60),
                new Produk("PRD018", "Papan Tulis Magnetik 60x90", "Alat Tulis", 275000m, 8),
                new Produk("PRD019", "Spidol Whiteboard (Set 4)", "Alat Tulis", 38000m, 0),
                new Produk("PRD020", "Kertas HVS A4 80gsm (Rim)", "Alat Tulis", 62000m, 35),
                new Produk("PRD021", "Router Mesh Dual Band", "Jaringan", 1350000m, 11),
                new Produk("PRD022", "Access Point Indoor AC1200", "Jaringan", 790000m, 6),
                new Produk("PRD023", "Kabel Patch Cord Cat6 5m", "Jaringan", 65000m, 32),
                new Produk("PRD024", "USB Wi-Fi Adapter AC1300", "Jaringan", 265000m, 0)
            };
        }

        public static List<Barang> BuatDataBarang10000()
        {
            string[] awalan = { "Sensor", "Modul", "Kabel", "Adaptor", "Baterai", "Switch", "Hub", "SSD", "RAM", "Router" };
            string[] kategori = { "Elektronik", "Aksesoris", "Jaringan", "Penyimpanan", "Komponen" };
            var acak = new Random(13);
            var daftar = new List<Barang>(10000);

            for (int i = 1; i <= 10000; i++)
            {
                string kode = $"BRG{i:D5}";
                string nama = $"{awalan[acak.Next(awalan.Length)]} Seri-{acak.Next(100, 999)}";
                string kat = kategori[acak.Next(kategori.Length)];
                decimal harga = acak.Next(25, 2500) * 1000m;
                int stok = acak.Next(0, 100);
                daftar.Add(new Barang(kode, nama, kat, harga, stok));
            }

            // Pastikan urutan mengikuti StringComparer.Ordinal agar valid untuk binary search.
            return daftar.OrderBy(b => b.Kode, StringComparer.Ordinal).ToList();
        }

        public static List<KatalogItem> BuatDataKatalog()
        {
            return new List<KatalogItem>
            {
                new KatalogItem("BK-001", "Algoritma, Struktur Data, dan Pemrograman", "Rinaldi Munir", "Pemrograman", 145000m, 12, new DateTime(2023, 3, 14)),
                new KatalogItem("BK-002", "Pemrograman C# Modern untuk Desktop", "Budi Raharjo", "Pemrograman", 168000m, 8, new DateTime(2024, 1, 20)),
                new KatalogItem("BK-003", "Panduan \"Clean Code\" Terapan", "Robert C. Martin", "Pemrograman", 235000m, 5, new DateTime(2024, 6, 11)),
                new KatalogItem("BK-004", "Dasar Pemrograman Web dengan ASP.NET", "Hendra Wijaya", "Pemrograman", 132000m, 10, new DateTime(2025, 2, 3)),
                new KatalogItem("BK-005", "Perancangan Basis Data Relasional", "Fathansyah", "Basis Data", 128000m, 15, new DateTime(2023, 5, 22)),
                new KatalogItem("BK-006", "Optimasi Query SQL Server dan PostgreSQL", "Dian Pratama", "Basis Data", 175000m, 7, new DateTime(2024, 8, 9)),
                new KatalogItem("BK-007", "Arsitektur Data Warehouse dan ETL", "Siti Nurhaliza", "Basis Data", 195000m, 4, new DateTime(2025, 4, 18)),
                new KatalogItem("BK-008", "Jaringan Komputer: Teori dan Praktik", "Iwan Sofana", "Jaringan", 140000m, 11, new DateTime(2023, 9, 5)),
                new KatalogItem("BK-009", "Keamanan Jaringan dan Firewall", "Onno W. Purbo", "Jaringan", 155000m, 9, new DateTime(2024, 3, 27)),
                new KatalogItem("BK-010", "Administrasi Routing dan Switching", "Agus Setiawan", "Jaringan", 162000m, 6, new DateTime(2025, 7, 12)),
                new KatalogItem("BK-011", "Konsep Sistem Operasi Modern", "Abraham Silberschatz", "Sistem Operasi", 265000m, 3, new DateTime(2023, 11, 1)),
                new KatalogItem("BK-012", "Administrasi Linux Server Harian", "Teguh Wahyono", "Sistem Operasi", 118000m, 14, new DateTime(2024, 10, 15)),
                new KatalogItem("BK-013", "Manajemen Memori dan Proses Kernel", "Nugroho Adi", "Sistem Operasi", 184000m, 5, new DateTime(2025, 9, 21)),
                new KatalogItem("BK-014", "Pengantar Pembelajaran Mesin", "Suyanto", "Kecerdasan Buatan", 172000m, 9, new DateTime(2024, 2, 14)),
                new KatalogItem("BK-015", "Pemrosesan Bahasa Alami dengan Python", "Rina Kusuma", "Kecerdasan Buatan", 189000m, 7, new DateTime(2025, 1, 30)),
                new KatalogItem("BK-016", "Jaringan Saraf Tiruan dan Visi Komputer", "Bagus Santoso", "Kecerdasan Buatan", 210000m, 4, new DateTime(2025, 11, 8)),
                new KatalogItem("BK-017", "Refactoring Aplikasi Legacy", "Martin Fowler", "Pemrograman", 248000m, 6, new DateTime(2026, 1, 16)),
                new KatalogItem("BK-018", "NoSQL untuk Aplikasi Skala Besar", "Yusuf Hidayat", "Basis Data", 149000m, 10, new DateTime(2026, 3, 2))
            };
        }
    }
}

# Laporan Tugas Pertemuan 13: Pencarian dan Penyaringan Data (C# Windows Forms .NET 8)

## Arsitektur Proyek

Solusi `TugasPertemuan13` memisahkan model data, logika pencarian/penyaringan, tema antarmuka, dan form ke folder masing-masing:

- `Models/`: kelas `Barang`, `Produk`, dan `KatalogItem`.
- `Services/`: `DataSeedService`, `PencarianService`, `FilterService`, dan `CsvExportService` yang tidak mengakses kontrol UI.
- `UI/`: `ThemeHelper` untuk konsistensi font, warna kontras, tombol, fokus keyboard, dan `DataGridView`.
- `Forms/`: `FrmMain` sebagai menu utama serta `FrmTugas1` sampai `FrmTugas6` untuk tiap tugas.

![Menu Utama FrmMain](screenshots/00_frm_main.png)

---

## Alur Program Tiap Tugas

### Tugas 1: Pencarian Barang (Linear Search)
Form `FrmTugas1` memuat 16 data `Barang` dari `DataSeedService.BuatDataBarang()`. Saat tombol `Cari Barang` ditekan, input `txtKode` dirapikan dengan `Trim()`. Jika kosong, `ErrorProvider` menandai `txtKode` dan pencarian dihentikan. Jika terisi, form memanggil metode statis `CariLinear(List<Barang> data, string kode)` pada `PencarianService` yang menelusuri elemen satu per satu dengan perulangan `for` dan membandingkan `Kode` memakai `string.Equals(..., StringComparison.OrdinalIgnoreCase)` tanpa LINQ maupun `List.Find`. Bila ditemukan (`indeks >= 0`), detail kode, nama, kategori, harga berformat Rupiah (`CultureInfo("id-ID")`), dan stok ditampilkan; bila `-1`, form menampilkan pesan bahwa kode tidak ditemukan.

![Tampilan Uji Tugas 1](screenshots/01_tugas1_linear_search.png)

### Tugas 2: Pencarian Nama Real-time dengan Debounce
Form `FrmTugas2` menampilkan 16 data `Barang` ke `DataGridView` dalam mode `ReadOnly` dan `FullRowSelect`. Perubahan teks pada `txtCari` (`TextChanged`) tidak langsung menyaring data, melainkan me-reset `System.Windows.Forms.Timer` berinterval 300 ms (`Stop()` lalu `Start()`). Ketika pengguna berhenti mengetik selama 300 ms, `timerCari_Tick` menghentikan timer lalu memanggil `FilterService.CariNamaBarang` yang memakai LINQ `Where` dan `Contains(..., StringComparison.OrdinalIgnoreCase)`. Kata kunci kosong menampilkan seluruh data, hasil 0 mengubah warna `lblHasil` menjadi `Color.Firebrick` serta memunculkan banner reset di bawah tabel, dan tombol `Reset` mengosongkan input serta memulihkan daftar penuh.

![Tampilan Uji Tugas 2](screenshots/02_tugas2_realtime_filter.png)

### Tugas 3: Filter Multi-Kriteria
Form `FrmTugas3` memakai 24 data `Produk` yang tersebar di 5 kategori (`Elektronik`, `Aksesoris`, `Perabot Kantor`, `Alat Tulis`, `Jaringan`). Flag `siap` menahan pemanggilan filter selama inisialisasi awal dan proses reset. Setiap perubahan kriteria memanggil `TampilkanData()`, yang terlebih dahulu mengecek `nudHargaMin.Value > nudHargaMaks.Value`. Jika tidak valid, `ErrorProvider` muncul pada `nudHargaMin` dan proses filter berhenti. Jika valid, form memanggil `FilterProduk(kategori, min, maks, hanyaTersedia)` yang menggabungkan syarat bertahap (AND) tanpa menyentuh kontrol UI, lalu mengurutkannya sesuai `ComboBox` urutan (`Harga Termurah`, `Harga Termahal`, atau `Nama A-Z`).

![Tampilan Uji Tugas 3](screenshots/03_tugas3_multi_kriteria.png)

### Tugas 4: Filter dengan DataTable dan RowFilter
Form `FrmTugas4` memindahkan 24 data `Produk` ke objek `DataTable` lalu mengikatnya ke `DataGridView` melalui `BindingSource`. Pencarian teks membangun ekspresi `LIKE` pada kolom `Nama` dan `Kategori` setelah melewati `EscapeLike(string s)`, sedangkan angka `Harga` diformat memakai `CultureInfo.InvariantCulture` agar pemisah desimal selalu berupa titik. Pengurutan dijalankan dengan mengubah `tabelProduk.DefaultView.Sort` (`Harga ASC`, `Harga DESC`, `Nama ASC`, atau `Kode ASC`).

![Tampilan Uji Tugas 4](screenshots/04_tugas4_datatable_rowfilter.png)

#### Mengapa Input Pengguna Wajib Di-escape pada RowFilter
`DataView.RowFilter` dan `BindingSource.Filter` menafsirkan ekspresi sebagai teks query, bukan parameter terpisah seperti prepared statement pada SQL. Jika input pengguna langsung disisipkan ke dalam klausa `LIKE '%...%'`, karakter tanda kutip tunggal (`'`) akan menutup string lebih awal dan memicu `SyntaxErrorException`, sementara karakter wildcard (`*`, `%`) dan kelas karakter (`[`, `]`) akan dibaca sebagai operator pola pencarian atau melempar `EvaluateException` ketika tanda kurung siku tidak berpasangan. Menggandakan apostrof menjadi `''` dan membungkus `*`, `%`, `[`, `]` ke dalam kurung siku (`[*]`, `[%]`, `[[]`, `[]]`) memastikan seluruh input diperlakukan sebagai karakter literal sehingga aplikasi tetap aman untuk input apa pun.

#### Tabel Uji Karakter Khusus (Tugas 4)

| Input Uji | Hasil `EscapeLike` | Ekspresi `RowFilter` Teks | Hasil Pengamatan Terukur |
|---|---|---|---|
| `O'Neil` | `O''Neil` | `(Nama LIKE '%O''Neil%' OR Kategori LIKE '%O''Neil%')` | Tidak error; cocok dengan `Tas Laptop O'Neil 15 Inci` (`1` baris). |
| `[abc]` | `[[]abc[]]` | `(Nama LIKE '%[[]abc[]]%' OR Kategori LIKE '%[[]abc[]]%')` | Tidak melempar `EvaluateException`; mencari teks literal `[abc]` (`0` baris). |
| `%` | `[%]` | `(Nama LIKE '%[%]%' OR Kategori LIKE '%[%]%')` | Tidak menjadi wildcard semua baris; mencari literal `%` (`0` baris). |
| `*` | `[*]` | `(Nama LIKE '%[*]%' OR Kategori LIKE '%[*]%')` | Tidak menjadi wildcard semua baris; mencari literal `*` (`0` baris). |
| *(kosong)* | `""` | *(syarat `LIKE` tidak ditambahkan)* | Menampilkan seluruh data sesuai filter lain (`24` baris). |

### Tugas 5: Binary Search dan Perbandingan
Form `FrmTugas5` membangkitkan 10.000 data `Barang` (`BRG00001` sampai `BRG10000`) dengan nama dan harga acak (seed tetap `13`), lalu mengurutkannya memakai `StringComparer.Ordinal`. Saat pencarian dijalankan, `CariLinear` dan `CariBiner` sama-sama menghitung jumlah perbandingan lewat parameter `ref int langkah`. Tombol `Benchmark 100.000x` menjalankan kedua algoritma sebanyak 100.000 kali secara asinkron (`Task.Run`) agar UI tetap responsif saat menghitung waktu eksekusi.

![Tampilan Uji Tugas 5](screenshots/05_tugas5_binary_vs_linear.png)

#### Tabel Perbandingan Hasil Uji (Tugas 5)
Pengukuran dijalankan memakai `PencarianService.JalankanBenchmark` (konfigurasi Release, 100.000 kali pencarian berulang per skenario pada 10.000 data terurut `BRG00001` sampai `BRG10000`):

| Kasus Uji | Kode Target | Indeks Hasil | Perbandingan Linear Search | Perbandingan Binary Search | Waktu Linear 100.000x (ms) | Waktu Binary 100.000x (ms) |
|---|---|---|---|---|---|---|
| Data awal | `BRG00001` | `0` | `1` | `13` | `3,19` | `42,46` |
| Data tengah | `BRG05000` | `4999` | `5.000` | `1` | `4.906,24` | `4,70` |
| Data akhir | `BRG10000` | `9999` | `10.000` | `14` | `9.386,85` | `12,10` |
| Tidak ditemukan | `BRG99999` | `-1` | `10.000` | `14` | `9.397,93` | `13,50` |

#### Analisis Perbedaan Efisiensi Linear vs Binary Search
Linear Search memeriksa elemen satu per satu dari indeks `0` hingga elemen ditemukan atau habis, sehingga pada 10.000 data jumlah perbandingannya tumbuh linier ($O(n)$) hingga 10.000 langkah pada kasus akhir dan tidak ditemukan (`9.386,85 ms` dan `9.397,93 ms` untuk 100.000 iterasi). Sebaliknya, Binary Search membagi ruang pencarian menjadi dua di setiap langkah sehingga pada 10.000 data paling banyak membutuhkan $\lceil \log_2(10.000) \rceil = 14$ perbandingan ($O(\log n)$) dengan waktu eksekusi hanya `12,10 ms` hingga `13,50 ms`. Pada kasus khusus `BRG00001` di indeks `0`, Linear Search lebih cepat (`1` langkah, `3,19 ms`) karena langsung cocok di elemen pertama sementara Binary Search harus membelah rentang `13` kali, sedangkan untuk posisi tengah, akhir, dan data tidak ada Binary Search ratusan hingga ribuan kali lebih cepat. Keunggulan ini berlaku selama data sudah terurut dengan pembanding yang sama (`StringComparer.Ordinal`).

### Tugas 6: Mini Proyek Katalog Buku dengan Ekspor CSV
Form `FrmTugas6` mengelola 18 data `KatalogItem` bertema Katalog Buku Perpustakaan dengan 7 kolom (`Kode`, `Judul`, `Penulis`, `Kategori`, `Harga`, `Stok`, `TanggalMasuk`). Pengguna dapat menyaring berdasarkan kata kunci (judul/penulis/kode dengan debounce 300 ms), kategori, rentang harga, rentang tanggal masuk (`DateTimePicker`), dan urutan. Sebelum menyaring, rentang harga dan rentang tanggal divalidasi dengan `ErrorProvider`. Tombol `Ekspor CSV` membuka `SaveFileDialog` dan menulis hanya baris yang sedang tampil (`dataTampil`) memakai `Encoding.UTF8`, membungkus nilai yang mengandung koma, tanda kutip ganda, atau baris baru melalui `CsvAman`, serta menangani `IOException` dan `UnauthorizedAccessException` lewat `try-catch`.

![Tampilan Uji Tugas 6](screenshots/06_tugas6_katalog_csv.png)

---

## Tabel Hasil Pengujian (Tugas 1 sampai 6)

| Tugas | Skenario Uji | Hasil yang Diharapkan | Hasil Pengamatan & Status |
|---|---|---|---|
| Tugas 1 | Klik `Cari Barang` saat `txtKode` kosong | Muncul `ErrorProvider` di `txtKode` dan pesan validasi | `[ ]` (Uji interaktif desktop) |
| Tugas 1 | Cari `brg005` (huruf kecil) | Ditemukan pada indeks 4 dengan format `Rp 1.450.000` | `[x]` Terverifikasi: indeks `4`, `Rp 1.450.000` |
| Tugas 1 | Cari `BRG999` (tidak ada) | Tampil pesan tidak ditemukan dan detail bernilai `-` | `[x]` Terverifikasi: mengembalikan `-1` |
| Tugas 2 | Ketik `usb` pada `txtCari` | Tampil barang mengandung `usb` dan jumlahnya | `[x]` Terverifikasi: `3` dari `16` data |
| Tugas 2 | Ketik `zzzzz` lalu klik `Reset` | Label merah `"Menampilkan 0 dari 16 data..."`, kembali ke `16` saat `Reset` | `[x]` Terverifikasi: `0` data saat `zzzzz`, `16` saat kosong |
| Tugas 3 | Pilih kategori `Aksesoris` + centang stok tersedia | Hanya aksesoris dengan `Stok > 0` yang tampil | `[x]` Terverifikasi: `4` dari `24` data |
| Tugas 3 | Set `Harga Min` > `Harga Maks` | `ErrorProvider` muncul di `nudHargaMin`, isi grid tidak rusak | `[ ]` (Uji interaktif desktop) |
| Tugas 3 | Ubah urutan ke `Harga Termurah`, `Harga Termahal`, `Nama A-Z` | Baris pada `DataGridView` tersusun sesuai urutan pilihan | `[x]` Terverifikasi (`Mouse Wireless Silent` Rp 245.000 terawal) |
| Tugas 4 | Masukkan `O'Neil`, `[abc]`, `%`, `*`, dan kosong | Tidak ada error/crash; hanya `O'Neil` yang cocok 1 baris | `[x]` Terverifikasi pada `DataTable.DefaultView` (`1, 0, 0, 0, 24`) |
| Tugas 4 | Ubah `ComboBox` urutan | `DefaultView.Sort` mengubah urutan tampilan pada grid | `[x]` Terverifikasi (`Harga ASC, Nama ASC`) |
| Tugas 5 | Jalankan uji `BRG00001`, `BRG05000`, `BRG10000`, `BRG99999` | Indeks dan jumlah perbandingan Linear vs Binary tampil akurat | `[x]` Terverifikasi seluruh 4 kasus (`1/13`, `5000/1`, `10000/14`, `10000/14`) |
| Tugas 5 | Klik `Benchmark 100.000x` | Waktu `Stopwatch` 100.000 iterasi kedua metode terukur | `[x]` Terverifikasi di `PencarianService.JalankanBenchmark` |
| Tugas 6 | Kombinasi filter teks + kategori + rentang harga + rentang tanggal | Data tersaring sesuai semua kriteria (AND) | `[x]` Terverifikasi (`Pemrograman` = `5` dari `18` data) |
| Tugas 6 | Set tanggal awal > tanggal akhir | `ErrorProvider` muncul di `dtpDari` dan filter tidak berjalan | `[ ]` (Uji interaktif desktop) |
| Tugas 6 | Klik `Ekspor CSV` saat terfilter (judul mengandung koma/kutip) | File `.csv` UTF-8 hanya berisi baris tampil dan kolom di-quote aman | `[x]` Terverifikasi: 6 baris CSV, `BK-001` & `BK-003` ter-escape |
| Tugas 6 | Simpan CSV ke file terkunci / folder tanpa izin tulis | Muncul `MessageBox` ramah dari blok `catch`, aplikasi tidak crash | `[ ]` (Uji interaktif desktop) |

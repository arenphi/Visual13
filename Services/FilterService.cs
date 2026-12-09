using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using TugasPertemuan13.Models;

namespace TugasPertemuan13.Services
{
    public static class FilterService
    {
        public static List<Barang> CariNamaBarang(IEnumerable<Barang> sumber, string kataKunci)
        {
            string kata = (kataKunci ?? string.Empty).Trim();
            if (kata.Length == 0)
            {
                return sumber.ToList();
            }

            return sumber
                .Where(b => b.Nama.Contains(kata, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public static List<Produk> FilterProduk(
            IEnumerable<Produk> sumber,
            string kategori,
            decimal hargaMin,
            decimal hargaMaks,
            bool hanyaTersedia)
        {
            IEnumerable<Produk> hasil = sumber;

            if (!string.IsNullOrWhiteSpace(kategori) &&
                !string.Equals(kategori, "Semua", StringComparison.Ordinal))
            {
                hasil = hasil.Where(p => string.Equals(p.Kategori, kategori, StringComparison.Ordinal));
            }

            hasil = hasil.Where(p => p.Harga >= hargaMin && p.Harga <= hargaMaks);

            if (hanyaTersedia)
            {
                hasil = hasil.Where(p => p.Stok > 0);
            }

            return hasil.ToList();
        }

        public static List<Produk> UrutkanProduk(IEnumerable<Produk> sumber, string pilihanUrut)
        {
            return pilihanUrut switch
            {
                "Harga Termurah" => sumber.OrderBy(p => p.Harga).ThenBy(p => p.Nama).ToList(),
                "Harga Termahal" => sumber.OrderByDescending(p => p.Harga).ThenBy(p => p.Nama).ToList(),
                "Nama A-Z" => sumber.OrderBy(p => p.Nama, StringComparer.OrdinalIgnoreCase).ToList(),
                _ => sumber.OrderBy(p => p.Kode, StringComparer.OrdinalIgnoreCase).ToList()
            };
        }

        public static DataTable BuatDataTableProduk(IEnumerable<Produk> sumber)
        {
            var tabel = new DataTable("Produk");
            tabel.Columns.Add("Kode", typeof(string));
            tabel.Columns.Add("Nama", typeof(string));
            tabel.Columns.Add("Kategori", typeof(string));
            tabel.Columns.Add("Harga", typeof(decimal));
            tabel.Columns.Add("Stok", typeof(int));

            foreach (Produk item in sumber)
            {
                tabel.Rows.Add(item.Kode, item.Nama, item.Kategori, item.Harga, item.Stok);
            }

            return tabel;
        }

        // Karakter khusus LIKE (*, %, [, ]) dan apostrof (') harus di-escape agar RowFilter tidak melempar SyntaxErrorException.
        public static string EscapeLike(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }

            var sb = new StringBuilder(s.Length);
            foreach (char ch in s)
            {
                if (ch == '*' || ch == '%' || ch == '[' || ch == ']')
                {
                    sb.Append('[').Append(ch).Append(']');
                }
                else if (ch == '\'')
                {
                    sb.Append("''");
                }
                else
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }

        public static string BangunRowFilter(
            string kataKunci,
            string kategori,
            decimal hargaMin,
            decimal hargaMaks,
            bool hanyaTersedia)
        {
            var syarat = new List<string>();
            string kata = EscapeLike((kataKunci ?? string.Empty).Trim());

            if (kata.Length > 0)
            {
                syarat.Add($"(Nama LIKE '%{kata}%' OR Kategori LIKE '%{kata}%')");
            }

            if (!string.IsNullOrWhiteSpace(kategori) &&
                !string.Equals(kategori, "Semua", StringComparison.Ordinal))
            {
                string kategoriAman = kategori.Replace("'", "''");
                syarat.Add($"Kategori = '{kategoriAman}'");
            }

            string minStr = hargaMin.ToString(CultureInfo.InvariantCulture);
            string maksStr = hargaMaks.ToString(CultureInfo.InvariantCulture);
            syarat.Add($"Harga >= {minStr} AND Harga <= {maksStr}");

            if (hanyaTersedia)
            {
                syarat.Add("Stok > 0");
            }

            return string.Join(" AND ", syarat);
        }

        public static string MapSortExpression(string pilihanUrut)
        {
            return pilihanUrut switch
            {
                "Harga Termurah" => "Harga ASC, Nama ASC",
                "Harga Termahal" => "Harga DESC, Nama ASC",
                "Nama A-Z" => "Nama ASC",
                _ => "Kode ASC"
            };
        }

        public static List<KatalogItem> FilterKatalog(
            IEnumerable<KatalogItem> sumber,
            string kataKunci,
            string kategori,
            decimal hargaMin,
            decimal hargaMaks,
            DateTime tanggalDari,
            DateTime tanggalSampai,
            string pilihanUrut)
        {
            IEnumerable<KatalogItem> hasil = sumber;
            string kata = (kataKunci ?? string.Empty).Trim();

            if (kata.Length > 0)
            {
                hasil = hasil.Where(item =>
                    item.Judul.Contains(kata, StringComparison.OrdinalIgnoreCase) ||
                    item.Penulis.Contains(kata, StringComparison.OrdinalIgnoreCase) ||
                    item.Kode.Contains(kata, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(kategori) &&
                !string.Equals(kategori, "Semua", StringComparison.Ordinal))
            {
                hasil = hasil.Where(item => string.Equals(item.Kategori, kategori, StringComparison.Ordinal));
            }

            hasil = hasil.Where(item => item.Harga >= hargaMin && item.Harga <= hargaMaks);

            DateTime dari = tanggalDari.Date;
            DateTime sampai = tanggalSampai.Date;
            hasil = hasil.Where(item => item.TanggalMasuk.Date >= dari && item.TanggalMasuk.Date <= sampai);

            hasil = pilihanUrut switch
            {
                "Judul A-Z" => hasil.OrderBy(item => item.Judul, StringComparer.OrdinalIgnoreCase),
                "Harga Termurah" => hasil.OrderBy(item => item.Harga).ThenBy(item => item.Judul),
                "Harga Termahal" => hasil.OrderByDescending(item => item.Harga).ThenBy(item => item.Judul),
                "Tanggal Terbaru" => hasil.OrderByDescending(item => item.TanggalMasuk).ThenBy(item => item.Kode),
                _ => hasil.OrderBy(item => item.Kode, StringComparer.OrdinalIgnoreCase)
            };

            return hasil.ToList();
        }
    }
}

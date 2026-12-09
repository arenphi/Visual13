using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using TugasPertemuan13.Models;

namespace TugasPertemuan13.Services
{
    public static class CsvExportService
    {
        public static string CsvAman(string? nilai)
        {
            string aman = nilai ?? string.Empty;
            if (aman.Contains(',') || aman.Contains('"') || aman.Contains('\n') || aman.Contains('\r'))
            {
                return "\"" + aman.Replace("\"", "\"\"") + "\"";
            }

            return aman;
        }

        public static void EksporKatalogCsv(string filePath, IEnumerable<KatalogItem> items)
        {
            var baris = new List<string>
            {
                "Kode,Judul,Penulis,Kategori,Harga,Stok,TanggalMasuk"
            };

            foreach (KatalogItem item in items)
            {
                string line = string.Join(",",
                    CsvAman(item.Kode),
                    CsvAman(item.Judul),
                    CsvAman(item.Penulis),
                    CsvAman(item.Kategori),
                    item.Harga.ToString(CultureInfo.InvariantCulture),
                    item.Stok.ToString(CultureInfo.InvariantCulture),
                    item.TanggalMasuk.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                baris.Add(line);
            }

            File.WriteAllLines(filePath, baris, Encoding.UTF8);
        }
    }
}

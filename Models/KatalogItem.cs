using System;

namespace TugasPertemuan13.Models
{
    public class KatalogItem
    {
        public string Kode { get; set; } = string.Empty;
        public string Judul { get; set; } = string.Empty;
        public string Penulis { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Stok { get; set; }
        public DateTime TanggalMasuk { get; set; }

        public KatalogItem()
        {
        }

        public KatalogItem(
            string kode,
            string judul,
            string penulis,
            string kategori,
            decimal harga,
            int stok,
            DateTime tanggalMasuk)
        {
            Kode = kode;
            Judul = judul;
            Penulis = penulis;
            Kategori = kategori;
            Harga = harga;
            Stok = stok;
            TanggalMasuk = tanggalMasuk;
        }
    }
}

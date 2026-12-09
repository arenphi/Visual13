namespace TugasPertemuan13.Models
{
    public class Produk
    {
        public string Kode { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Stok { get; set; }

        public Produk()
        {
        }

        public Produk(string kode, string nama, string kategori, decimal harga, int stok)
        {
            Kode = kode;
            Nama = nama;
            Kategori = kategori;
            Harga = harga;
            Stok = stok;
        }
    }
}

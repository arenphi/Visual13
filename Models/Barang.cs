namespace TugasPertemuan13.Models
{
    public class Barang
    {
        public string Kode { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public int Stok { get; set; }

        public Barang()
        {
        }

        public Barang(string kode, string nama, string kategori, decimal harga, int stok)
        {
            Kode = kode;
            Nama = nama;
            Kategori = kategori;
            Harga = harga;
            Stok = stok;
        }
    }
}

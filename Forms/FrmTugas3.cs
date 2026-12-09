using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TugasPertemuan13.Models;
using TugasPertemuan13.Services;
using TugasPertemuan13.UI;

namespace TugasPertemuan13.Forms
{
    public class FrmTugas3 : Form
    {
        private readonly List<Produk> semuaData;
        private bool siap;

        private ComboBox cmbKategori = null!;
        private NumericUpDown nudHargaMin = null!;
        private NumericUpDown nudHargaMaks = null!;
        private CheckBox chkStokTersedia = null!;
        private ComboBox cmbUrut = null!;
        private Button btnReset = null!;
        private Label lblHasil = null!;
        private DataGridView dgvProduk = null!;
        private Panel emptyBanner = null!;
        private ErrorProvider errorProvider1 = null!;

        public FrmTugas3()
        {
            semuaData = DataSeedService.BuatDataProduk();
            InitializeLayout();
        }

        // Metode terpisah dari kontrol UI sesuai spesifikasi Tugas 3.
        private List<Produk> FilterProduk(string kategori, decimal min, decimal maks, bool hanyaTersedia)
        {
            return FilterService.FilterProduk(semuaData, kategori, min, maks, hanyaTersedia);
        }

        private void InitializeLayout()
        {
            ThemeHelper.StyleChildForm(
                this,
                "Tugas 3: Filter Multi-Kriteria",
                new Size(960, 640),
                new Size(840, 540));

            errorProvider1 = new ErrorProvider { ContainerControl = this };

            var header = ThemeHelper.CreateHeaderBar(
                "TUGAS 03",
                "Filter Multi-Kriteria (Kategori, Rentang Harga, Stok, Urutan)",
                "Seluruh syarat digabung bertahap (AND) lewat metode FilterProduk terpisah dari kontrol UI.");

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 16, 20, 16)
            };

            var cardFilter = ThemeHelper.CreateCardPanel(accentTopEdge: true);
            cardFilter.Dock = DockStyle.Top;
            cardFilter.Height = 148;

            var gridFilter = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 3
            };
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112f));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblKategori = new Label { Text = "Kategori", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblMin = new Label { Text = "Harga Min (Rp)", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblMaks = new Label { Text = "Harga Maks (Rp)", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblUrut = new Label { Text = "Urutkan", Font = ThemeHelper.BodyBoldFont, AutoSize = true };

            cmbKategori = new ComboBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 12, 8) };
            ThemeHelper.StyleComboBox(cmbKategori);
            cmbKategori.Items.AddRange(new object[]
            {
                "Semua", "Elektronik", "Aksesoris", "Perabot Kantor", "Alat Tulis", "Jaringan"
            });

            nudHargaMin = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 12, 8),
                Minimum = 0,
                Maximum = 20000000,
                Increment = 50000,
                ThousandsSeparator = true
            };

            nudHargaMaks = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 12, 8),
                Minimum = 0,
                Maximum = 20000000,
                Increment = 50000,
                ThousandsSeparator = true
            };

            cmbUrut = new ComboBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 12, 8) };
            ThemeHelper.StyleComboBox(cmbUrut);
            cmbUrut.Items.AddRange(new object[] { "Harga Termurah", "Harga Termahal", "Nama A-Z" });

            btnReset = new Button { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 0, 8) };
            ThemeHelper.StyleSecondaryButton(btnReset, "Reset");
            btnReset.Click += btnReset_Click;

            var bottomRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 0),
                WrapContents = true
            };

            chkStokTersedia = new CheckBox
            {
                Text = "Hanya yang stoknya tersedia",
                AutoSize = true,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 24, 0)
            };

            lblHasil = new Label
            {
                AutoSize = true,
                Margin = new Padding(0, 3, 0, 0)
            };

            bottomRow.Controls.Add(chkStokTersedia);
            bottomRow.Controls.Add(lblHasil);

            gridFilter.Controls.Add(lblKategori, 0, 0);
            gridFilter.Controls.Add(lblMin, 1, 0);
            gridFilter.Controls.Add(lblMaks, 2, 0);
            gridFilter.Controls.Add(lblUrut, 3, 0);
            gridFilter.Controls.Add(cmbKategori, 0, 1);
            gridFilter.Controls.Add(nudHargaMin, 1, 1);
            gridFilter.Controls.Add(nudHargaMaks, 2, 1);
            gridFilter.Controls.Add(cmbUrut, 3, 1);
            gridFilter.Controls.Add(btnReset, 4, 1);
            gridFilter.Controls.Add(bottomRow, 0, 2);
            gridFilter.SetColumnSpan(bottomRow, 5);

            cardFilter.Controls.Add(gridFilter);

            cmbKategori.SelectedIndexChanged += KriteriaBerubah;
            nudHargaMin.ValueChanged += KriteriaBerubah;
            nudHargaMaks.ValueChanged += KriteriaBerubah;
            chkStokTersedia.CheckedChanged += KriteriaBerubah;
            cmbUrut.SelectedIndexChanged += KriteriaBerubah;

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12 };

            var cardTable = ThemeHelper.CreateCardPanel();
            cardTable.Dock = DockStyle.Fill;
            cardTable.Padding = new Padding(1);

            dgvProduk = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleDataGridView(dgvProduk);

            emptyBanner = ThemeHelper.CreateEmptyBanner(
                "Tidak ada produk yang memenuhi seluruh kriteria filter saat ini.",
                ResetSemuaKriteria);

            cardTable.Controls.Add(dgvProduk);
            cardTable.Controls.Add(emptyBanner);

            body.Controls.Add(cardTable);
            body.Controls.Add(spacer);
            body.Controls.Add(cardFilter);

            Controls.Add(body);
            Controls.Add(header);

            Load += FrmTugas3_Load;
        }

        private void FrmTugas3_Load(object? sender, EventArgs e)
        {
            ResetSemuaKriteria();
        }

        private void KriteriaBerubah(object? sender, EventArgs e)
        {
            TampilkanData();
        }

        private void TampilkanData()
        {
            if (!siap)
            {
                return;
            }

            decimal min = nudHargaMin.Value;
            decimal maks = nudHargaMaks.Value;

            if (min > maks)
            {
                errorProvider1.SetError(nudHargaMin, "Harga minimum tidak boleh melebihi harga maksimum.");
                return;
            }

            errorProvider1.SetError(nudHargaMin, string.Empty);

            string kategori = cmbKategori.SelectedItem?.ToString() ?? "Semua";
            string pilihanUrut = cmbUrut.SelectedItem?.ToString() ?? "Harga Termurah";

            List<Produk> hasilFilter = FilterProduk(kategori, min, maks, chkStokTersedia.Checked);
            List<Produk> hasilUrut = FilterService.UrutkanProduk(hasilFilter, pilihanUrut);

            dgvProduk.DataSource = hasilUrut;
            ThemeHelper.FormatKolomKode(dgvProduk, nameof(Produk.Kode));
            ThemeHelper.FormatKolomRupiah(dgvProduk, nameof(Produk.Harga));
            ThemeHelper.FormatKolomAngka(dgvProduk, nameof(Produk.Stok));
            ThemeHelper.UpdateLabelHasil(lblHasil, hasilUrut.Count, semuaData.Count, emptyBanner);
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            ResetSemuaKriteria();
        }

        private void ResetSemuaKriteria()
        {
            siap = false;
            cmbKategori.SelectedIndex = 0;
            cmbUrut.SelectedIndex = 0;
            nudHargaMin.Value = 0;
            nudHargaMaks.Value = 10000000;
            chkStokTersedia.Checked = false;
            errorProvider1.Clear();
            siap = true;

            TampilkanData();
            cmbKategori.Focus();
        }
    }
}

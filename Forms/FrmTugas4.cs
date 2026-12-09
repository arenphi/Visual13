using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using TugasPertemuan13.Models;
using TugasPertemuan13.Services;
using TugasPertemuan13.UI;

namespace TugasPertemuan13.Forms
{
    public class FrmTugas4 : Form
    {
        private readonly DataTable tabelProduk;
        private readonly BindingSource bindingSource1 = new BindingSource();
        private bool siap;

        private TextBox txtCari = null!;
        private ComboBox cmbKategori = null!;
        private NumericUpDown nudHargaMin = null!;
        private NumericUpDown nudHargaMaks = null!;
        private CheckBox chkStokTersedia = null!;
        private ComboBox cmbUrut = null!;
        private Button btnReset = null!;
        private Label lblHasil = null!;
        private Label lblFilterAktif = null!;
        private DataGridView dgvProduk = null!;
        private Panel emptyBanner = null!;
        private ErrorProvider errorProvider1 = null!;

        public FrmTugas4()
        {
            List<Produk> sumber = DataSeedService.BuatDataProduk();
            tabelProduk = FilterService.BuatDataTableProduk(sumber);
            InitializeLayout();
        }

        // Metode lokal mengikuti pola Kode 12 pada materi dengan implementasi di FilterService.
        private static string EscapeLike(string s)
        {
            return FilterService.EscapeLike(s);
        }

        private void InitializeLayout()
        {
            ThemeHelper.StyleChildForm(
                this,
                "Tugas 4: Filter dengan DataTable dan RowFilter",
                new Size(980, 660),
                new Size(860, 580));

            errorProvider1 = new ErrorProvider { ContainerControl = this };

            var header = ThemeHelper.CreateHeaderBar(
                "TUGAS 04",
                "Filter DataTable dan BindingSource.Filter",
                "Pencarian dua kolom (Nama atau Kategori) dengan EscapeLike, CultureInfo.InvariantCulture, dan DefaultView.Sort.");

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 16, 20, 16)
            };

            var cardFilter = ThemeHelper.CreateCardPanel(accentTopEdge: true);
            cardFilter.Dock = DockStyle.Top;
            cardFilter.AutoSize = true;
            cardFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardFilter.Padding = new Padding(16, 14, 16, 12);

            var gridFilter = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 4,
                RowCount = 6
            };
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112f));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));

            var lblCari = new Label { Text = "Cari Nama atau Kategori (uji: O'Neil, [abc], %, *, kosong)", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblKategori = new Label { Text = "Kategori", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblUrut = new Label { Text = "Urutkan (DefaultView.Sort)", Font = ThemeHelper.BodyBoldFont, AutoSize = true };

            txtCari = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 12, 8),
                PlaceholderText = "Ketik kata kunci atau karakter khusus..."
            };
            ThemeHelper.StyleInputControl(txtCari);

            cmbKategori = new ComboBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 12, 8) };
            ThemeHelper.StyleComboBox(cmbKategori);
            cmbKategori.Items.AddRange(new object[]
            {
                "Semua", "Elektronik", "Aksesoris", "Perabot Kantor", "Alat Tulis", "Jaringan"
            });

            cmbUrut = new ComboBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 12, 8) };
            ThemeHelper.StyleComboBox(cmbUrut);
            cmbUrut.Items.AddRange(new object[] { "Kode A-Z", "Harga Termurah", "Harga Termahal", "Nama A-Z" });

            btnReset = new Button { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 0, 8) };
            ThemeHelper.StyleSecondaryButton(btnReset, "Reset");
            btnReset.Click += btnReset_Click;

            var lblMin = new Label { Text = "Harga Min (Rp)", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblMaks = new Label { Text = "Harga Maks (Rp)", Font = ThemeHelper.BodyBoldFont, AutoSize = true };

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

            chkStokTersedia = new CheckBox
            {
                Text = "Hanya yang stoknya tersedia",
                AutoSize = true,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 6, 0, 8)
            };

            lblHasil = new Label
            {
                AutoSize = true,
                Margin = new Padding(0, 2, 0, 4)
            };

            lblFilterAktif = new Label
            {
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                Font = ThemeHelper.MonoFont,
                ForeColor = ThemeHelper.TextSecondary,
                BackColor = ThemeHelper.SubtleSurfaceBg,
                Padding = new Padding(8, 5, 8, 5),
                TextAlign = ContentAlignment.MiddleLeft
            };

            gridFilter.Controls.Add(lblCari, 0, 0);
            gridFilter.Controls.Add(lblKategori, 1, 0);
            gridFilter.Controls.Add(lblUrut, 2, 0);
            gridFilter.Controls.Add(txtCari, 0, 1);
            gridFilter.Controls.Add(cmbKategori, 1, 1);
            gridFilter.Controls.Add(cmbUrut, 2, 1);
            gridFilter.Controls.Add(btnReset, 3, 1);

            gridFilter.Controls.Add(lblMin, 0, 2);
            gridFilter.Controls.Add(lblMaks, 1, 2);
            gridFilter.Controls.Add(nudHargaMin, 0, 3);
            gridFilter.Controls.Add(nudHargaMaks, 1, 3);
            gridFilter.Controls.Add(chkStokTersedia, 2, 3);
            gridFilter.SetColumnSpan(chkStokTersedia, 2);

            gridFilter.Controls.Add(lblHasil, 0, 4);
            gridFilter.SetColumnSpan(lblHasil, 4);

            gridFilter.Controls.Add(lblFilterAktif, 0, 5);
            gridFilter.SetColumnSpan(lblFilterAktif, 4);

            cardFilter.Controls.Add(gridFilter);

            txtCari.TextChanged += KriteriaBerubah;
            cmbKategori.SelectedIndexChanged += KriteriaBerubah;
            cmbUrut.SelectedIndexChanged += KriteriaBerubah;
            nudHargaMin.ValueChanged += KriteriaBerubah;
            nudHargaMaks.ValueChanged += KriteriaBerubah;
            chkStokTersedia.CheckedChanged += KriteriaBerubah;

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12 };

            var cardTable = ThemeHelper.CreateCardPanel();
            cardTable.Dock = DockStyle.Fill;
            cardTable.Padding = new Padding(1);

            dgvProduk = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleDataGridView(dgvProduk);

            emptyBanner = ThemeHelper.CreateEmptyBanner(
                "Tidak ada baris DataTable yang cocok dengan ekspresi RowFilter.",
                ResetSemuaKriteria);

            cardTable.Controls.Add(dgvProduk);
            cardTable.Controls.Add(emptyBanner);

            body.Controls.Add(cardTable);
            body.Controls.Add(spacer);
            body.Controls.Add(cardFilter);

            Controls.Add(body);
            Controls.Add(header);

            Load += FrmTugas4_Load;
        }

        private void FrmTugas4_Load(object? sender, EventArgs e)
        {
            siap = false;
            bindingSource1.DataSource = tabelProduk;
            dgvProduk.DataSource = bindingSource1;
            ThemeHelper.FormatKolomKode(dgvProduk, "Kode");
            ThemeHelper.FormatKolomRupiah(dgvProduk, "Harga");
            ThemeHelper.FormatKolomAngka(dgvProduk, "Stok");

            ResetSemuaKriteria();
        }

        private void KriteriaBerubah(object? sender, EventArgs e)
        {
            TerapkanFilter();
        }

        private void TerapkanFilter()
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

            string kataEscaped = EscapeLike(txtCari.Text.Trim());
            string kategori = cmbKategori.SelectedItem?.ToString() ?? "Semua";
            string pilihanUrut = cmbUrut.SelectedItem?.ToString() ?? "Kode A-Z";

            string ekspresi = FilterService.BangunRowFilter(
                txtCari.Text,
                kategori,
                min,
                maks,
                chkStokTersedia.Checked);

            try
            {
                bindingSource1.Filter = ekspresi;
                tabelProduk.DefaultView.Sort = FilterService.MapSortExpression(pilihanUrut);

                lblFilterAktif.Text = string.IsNullOrEmpty(kataEscaped)
                    ? $"RowFilter: {ekspresi}"
                    : $"EscapeLike: \"{kataEscaped}\" | RowFilter: {ekspresi}";

                ThemeHelper.UpdateLabelHasil(lblHasil, bindingSource1.Count, tabelProduk.Rows.Count, emptyBanner);
            }
            catch (EvaluateException ex)
            {
                lblHasil.ForeColor = ThemeHelper.ErrorFg;
                lblHasil.Text = $"Ekspresi filter tidak valid: {ex.Message}";
            }
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            ResetSemuaKriteria();
        }

        private void ResetSemuaKriteria()
        {
            siap = false;
            txtCari.Clear();
            cmbKategori.SelectedIndex = 0;
            cmbUrut.SelectedIndex = 0;
            nudHargaMin.Value = 0;
            nudHargaMaks.Value = 10000000;
            chkStokTersedia.Checked = false;
            errorProvider1.Clear();
            siap = true;

            TerapkanFilter();
            txtCari.Focus();
        }
    }
}

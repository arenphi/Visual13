using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using TugasPertemuan13.Models;
using TugasPertemuan13.Services;
using TugasPertemuan13.UI;

namespace TugasPertemuan13.Forms
{
    public class FrmTugas6 : Form
    {
        private readonly List<KatalogItem> semuaData;
        private List<KatalogItem> dataTampil = new List<KatalogItem>();
        private bool siap;

        private TextBox txtCari = null!;
        private ComboBox cmbKategori = null!;
        private NumericUpDown nudHargaMin = null!;
        private NumericUpDown nudHargaMaks = null!;
        private DateTimePicker dtpDari = null!;
        private DateTimePicker dtpSampai = null!;
        private ComboBox cmbUrut = null!;
        private Button btnReset = null!;
        private Button btnEksporCsv = null!;
        private Label lblHasil = null!;
        private DataGridView dgvKatalog = null!;
        private Panel emptyBanner = null!;
        private ErrorProvider errorProvider1 = null!;
        private System.Windows.Forms.Timer timerCari = null!;

        public FrmTugas6()
        {
            semuaData = DataSeedService.BuatDataKatalog();
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            ThemeHelper.StyleChildForm(
                this,
                "Tugas 6: Mini Proyek Katalog Buku + Ekspor CSV",
                new Size(1040, 690),
                new Size(920, 600));

            errorProvider1 = new ErrorProvider { ContainerControl = this };
            timerCari = new System.Windows.Forms.Timer { Interval = 300 };
            timerCari.Tick += timerCari_Tick;

            var header = ThemeHelper.CreateHeaderBar(
                "TUGAS 06",
                "Katalog Buku Perpustakaan dan Ekspor CSV",
                "Pencarian teks, kategori, rentang harga, rentang tanggal, urutan, validasi ErrorProvider, dan ekspor CSV UTF-8.");

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 16, 20, 16)
            };

            var cardFilter = ThemeHelper.CreateCardPanel(accentTopEdge: true);
            cardFilter.Dock = DockStyle.Top;
            cardFilter.Height = 192;

            var gridFilter = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 5
            };
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112f));
            gridFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148f));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            gridFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblCari = new Label { Text = "Cari Judul, Penulis, atau Kode", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblKategori = new Label { Text = "Kategori", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblUrut = new Label { Text = "Urutkan", Font = ThemeHelper.BodyBoldFont, AutoSize = true };

            txtCari = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 12, 8),
                PlaceholderText = "Misal: Algoritma, Clean Code, BK-005..."
            };
            ThemeHelper.StyleInputControl(txtCari);

            cmbKategori = new ComboBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 12, 8) };
            ThemeHelper.StyleComboBox(cmbKategori);
            cmbKategori.Items.AddRange(new object[]
            {
                "Semua", "Pemrograman", "Basis Data", "Jaringan", "Sistem Operasi", "Kecerdasan Buatan"
            });

            cmbUrut = new ComboBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 12, 8) };
            ThemeHelper.StyleComboBox(cmbUrut);
            cmbUrut.Items.AddRange(new object[]
            {
                "Kode A-Z", "Judul A-Z", "Harga Termurah", "Harga Termahal", "Tanggal Terbaru"
            });

            btnReset = new Button { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 8, 8) };
            ThemeHelper.StyleSecondaryButton(btnReset, "Reset");
            btnReset.Click += btnReset_Click;

            btnEksporCsv = new Button { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 0, 8) };
            ThemeHelper.StylePrimaryButton(btnEksporCsv, "Ekspor CSV");
            btnEksporCsv.Click += btnEksporCsv_Click;

            var lblMin = new Label { Text = "Harga Min (Rp)", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblMaks = new Label { Text = "Harga Maks (Rp)", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblDari = new Label { Text = "Tanggal Masuk Dari", Font = ThemeHelper.BodyBoldFont, AutoSize = true };
            var lblSampai = new Label { Text = "Tanggal Masuk Sampai", Font = ThemeHelper.BodyBoldFont, AutoSize = true };

            nudHargaMin = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 12, 8),
                Minimum = 0,
                Maximum = 1000000,
                Increment = 10000,
                ThousandsSeparator = true
            };

            nudHargaMaks = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 12, 8),
                Minimum = 0,
                Maximum = 1000000,
                Increment = 10000,
                ThousandsSeparator = true
            };

            dtpDari = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 12, 8),
                Format = DateTimePickerFormat.Short
            };

            dtpSampai = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 8),
                Format = DateTimePickerFormat.Short
            };

            lblHasil = new Label { AutoSize = true, Margin = new Padding(0, 4, 0, 0) };

            gridFilter.Controls.Add(lblCari, 0, 0);
            gridFilter.Controls.Add(lblKategori, 1, 0);
            gridFilter.Controls.Add(lblUrut, 2, 0);
            gridFilter.Controls.Add(txtCari, 0, 1);
            gridFilter.Controls.Add(cmbKategori, 1, 1);
            gridFilter.Controls.Add(cmbUrut, 2, 1);
            gridFilter.Controls.Add(btnReset, 3, 1);
            gridFilter.Controls.Add(btnEksporCsv, 4, 1);

            gridFilter.Controls.Add(lblMin, 0, 2);
            gridFilter.Controls.Add(lblMaks, 1, 2);
            gridFilter.Controls.Add(lblDari, 2, 2);
            gridFilter.Controls.Add(lblSampai, 3, 2);
            gridFilter.SetColumnSpan(lblSampai, 2);

            gridFilter.Controls.Add(nudHargaMin, 0, 3);
            gridFilter.Controls.Add(nudHargaMaks, 1, 3);
            gridFilter.Controls.Add(dtpDari, 2, 3);
            gridFilter.Controls.Add(dtpSampai, 3, 3);
            gridFilter.SetColumnSpan(dtpSampai, 2);

            gridFilter.Controls.Add(lblHasil, 0, 4);
            gridFilter.SetColumnSpan(lblHasil, 5);

            cardFilter.Controls.Add(gridFilter);

            txtCari.TextChanged += txtCari_TextChanged;
            cmbKategori.SelectedIndexChanged += KriteriaBerubah;
            cmbUrut.SelectedIndexChanged += KriteriaBerubah;
            nudHargaMin.ValueChanged += KriteriaBerubah;
            nudHargaMaks.ValueChanged += KriteriaBerubah;
            dtpDari.ValueChanged += KriteriaBerubah;
            dtpSampai.ValueChanged += KriteriaBerubah;

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12 };

            var cardTable = ThemeHelper.CreateCardPanel();
            cardTable.Dock = DockStyle.Fill;
            cardTable.Padding = new Padding(1);

            dgvKatalog = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleDataGridView(dgvKatalog);

            emptyBanner = ThemeHelper.CreateEmptyBanner(
                "Tidak ada buku di katalog yang sesuai dengan filter yang aktif.",
                ResetSemuaKriteria);

            cardTable.Controls.Add(dgvKatalog);
            cardTable.Controls.Add(emptyBanner);

            body.Controls.Add(cardTable);
            body.Controls.Add(spacer);
            body.Controls.Add(cardFilter);

            Controls.Add(body);
            Controls.Add(header);

            Load += FrmTugas6_Load;
            FormClosed += (_, _) => timerCari.Dispose();
        }

        private void FrmTugas6_Load(object? sender, EventArgs e)
        {
            AturNilaiAwal();
            TampilkanData();
            txtCari.Focus();
        }

        private void AturNilaiAwal()
        {
            siap = false;
            txtCari.Clear();
            cmbKategori.SelectedIndex = 0;
            cmbUrut.SelectedIndex = 0;
            nudHargaMin.Value = 0;
            nudHargaMaks.Value = 500000;
            dtpDari.Value = new DateTime(2023, 1, 1);
            dtpSampai.Value = new DateTime(2026, 12, 31);
            errorProvider1.Clear();
            siap = true;
        }

        private void txtCari_TextChanged(object? sender, EventArgs e)
        {
            if (!siap)
            {
                return;
            }

            timerCari.Stop();
            timerCari.Start();
        }

        private void timerCari_Tick(object? sender, EventArgs e)
        {
            timerCari.Stop();
            TampilkanData();
        }

        private void KriteriaBerubah(object? sender, EventArgs e)
        {
            TampilkanData();
        }

        private bool ValidasiRentang()
        {
            bool valid = true;

            if (nudHargaMin.Value > nudHargaMaks.Value)
            {
                errorProvider1.SetError(nudHargaMin, "Harga minimum tidak boleh melebihi harga maksimum.");
                valid = false;
            }
            else
            {
                errorProvider1.SetError(nudHargaMin, string.Empty);
            }

            if (dtpDari.Value.Date > dtpSampai.Value.Date)
            {
                errorProvider1.SetError(dtpDari, "Tanggal awal tidak boleh melebihi tanggal akhir.");
                valid = false;
            }
            else
            {
                errorProvider1.SetError(dtpDari, string.Empty);
            }

            return valid;
        }

        private void TampilkanData()
        {
            if (!siap)
            {
                return;
            }

            if (!ValidasiRentang())
            {
                return;
            }

            string kategori = cmbKategori.SelectedItem?.ToString() ?? "Semua";
            string pilihanUrut = cmbUrut.SelectedItem?.ToString() ?? "Kode A-Z";

            dataTampil = FilterService.FilterKatalog(
                semuaData,
                txtCari.Text,
                kategori,
                nudHargaMin.Value,
                nudHargaMaks.Value,
                dtpDari.Value,
                dtpSampai.Value,
                pilihanUrut);

            dgvKatalog.DataSource = dataTampil;
            ThemeHelper.FormatKolomKode(dgvKatalog, nameof(KatalogItem.Kode));
            ThemeHelper.FormatKolomRupiah(dgvKatalog, nameof(KatalogItem.Harga));
            ThemeHelper.FormatKolomAngka(dgvKatalog, nameof(KatalogItem.Stok));
            ThemeHelper.FormatKolomTanggal(dgvKatalog, nameof(KatalogItem.TanggalMasuk));
            ThemeHelper.UpdateLabelHasil(lblHasil, dataTampil.Count, semuaData.Count, emptyBanner);
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            ResetSemuaKriteria();
        }

        private void ResetSemuaKriteria()
        {
            timerCari.Stop();
            AturNilaiAwal();
            TampilkanData();
            txtCari.Focus();
        }

        private void btnEksporCsv_Click(object? sender, EventArgs e)
        {
            if (!ValidasiRentang())
            {
                MessageBox.Show(
                    "Perbaiki rentang harga atau rentang tanggal yang tidak valid sebelum mengekspor.",
                    "Validasi Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dataTampil.Count == 0)
            {
                MessageBox.Show(
                    "Tidak ada data yang sedang tampil untuk diekspor ke CSV.",
                    "Data Kosong",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Simpan Data Katalog ke CSV",
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                DefaultExt = "csv",
                FileName = "katalog-buku.csv"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                CsvExportService.EksporKatalogCsv(dialog.FileName, dataTampil);
                MessageBox.Show(
                    $"Berhasil mengekspor {dataTampil.Count} baris data ke:\n{dialog.FileName}",
                    "Ekspor CSV Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Akses ke lokasi penyimpanan ditolak. Pilih folder lain atau tutup aplikasi yang mengunci berkas.",
                    "Gagal Menyimpan Berkas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show(
                    $"Terjadi gangguan saat menulis berkas CSV: {ex.Message}",
                    "Gagal Menyimpan Berkas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Terjadi kesalahan tak terduga saat mengekspor CSV: {ex.Message}",
                    "Kesalahan Ekspor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

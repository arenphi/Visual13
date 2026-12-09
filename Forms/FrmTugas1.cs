using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TugasPertemuan13.Models;
using TugasPertemuan13.Services;
using TugasPertemuan13.UI;

namespace TugasPertemuan13.Forms
{
    public class FrmTugas1 : Form
    {
        private readonly List<Barang> semuaData;
        private TextBox txtKode = null!;
        private Button btnCari = null!;
        private Button btnReset = null!;
        private ErrorProvider errorProvider1 = null!;
        private Label lblStatus = null!;
        private Label lblNilaiKode = null!;
        private Label lblNilaiNama = null!;
        private Label lblNilaiKategori = null!;
        private Label lblNilaiHarga = null!;
        private Label lblNilaiStok = null!;
        private DataGridView dgvRef = null!;

        public FrmTugas1()
        {
            semuaData = DataSeedService.BuatDataBarang();
            InitializeLayout();
        }

        // Wrapper statis sesuai kerangka Tugas 1; implementasi for manual tanpa LINQ berada di PencarianService.
        private static int CariLinear(List<Barang> data, string kode)
        {
            return PencarianService.CariLinear(data, kode);
        }

        private void InitializeLayout()
        {
            ThemeHelper.StyleChildForm(
                this,
                "Tugas 1: Pencarian Barang (Linear Search)",
                new Size(1100, 620),
                new Size(960, 540));

            errorProvider1 = new ErrorProvider { ContainerControl = this };

            var header = ThemeHelper.CreateHeaderBar(
                "TUGAS 01",
                "Pencarian Barang dengan Linear Search",
                "Perulangan for manual tanpa LINQ/Find, perbandingan case-insensitive, dan validasi ErrorProvider.");

            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20, 16, 20, 16)
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var leftStack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 12, 0)
            };
            leftStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            leftStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            leftStack.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var cardCari = ThemeHelper.CreateCardPanel(accentTopEdge: true);
            cardCari.Dock = DockStyle.Top;
            cardCari.AutoSize = true;
            cardCari.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardCari.Padding = new Padding(16, 14, 16, 12);
            cardCari.Margin = new Padding(0, 0, 0, 12);

            var cariLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 4
            };
            cariLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            cariLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            cariLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            cariLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            cariLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblKode = new Label
            {
                Text = "Kode Barang",
                Font = ThemeHelper.BodyBoldFont,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            txtKode = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8),
                PlaceholderText = "Contoh: BRG001, brg005, BRG016"
            };
            ThemeHelper.StyleInputControl(txtKode);

            var btnBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6),
                WrapContents = false
            };

            btnCari = new Button { Width = 136, Margin = new Padding(0, 0, 8, 0) };
            ThemeHelper.StylePrimaryButton(btnCari, "Cari Barang");
            btnCari.Click += btnCari_Click;

            btnReset = new Button { Width = 92, Margin = new Padding(0) };
            ThemeHelper.StyleSecondaryButton(btnReset, "Reset");
            btnReset.Click += btnReset_Click;

            btnBar.Controls.Add(btnCari);
            btnBar.Controls.Add(btnReset);

            var lblHint = new Label
            {
                Text = "Klik baris di tabel kanan untuk menyalin kode ke kolom pencarian.",
                Font = ThemeHelper.CaptionFont,
                ForeColor = ThemeHelper.TextSecondary,
                AutoSize = true,
                MaximumSize = new Size(320, 0)
            };

            cariLayout.Controls.Add(lblKode, 0, 0);
            cariLayout.Controls.Add(txtKode, 0, 1);
            cariLayout.Controls.Add(btnBar, 0, 2);
            cariLayout.Controls.Add(lblHint, 0, 3);
            cardCari.Controls.Add(cariLayout);

            var cardHasil = ThemeHelper.CreateCardPanel();
            cardHasil.Dock = DockStyle.Fill;

            var lblJudulHasil = new Label
            {
                Text = "Detail Hasil Pencarian",
                Font = ThemeHelper.SectionFont,
                AutoSize = true,
                Location = new Point(16, 14)
            };

            lblStatus = new Label
            {
                Text = "Masukkan kode barang lalu klik Cari Barang.",
                ForeColor = ThemeHelper.TextSecondary,
                AutoSize = true,
                MaximumSize = new Size(320, 0),
                Location = new Point(16, 42)
            };

            var detailGrid = new TableLayoutPanel
            {
                Location = new Point(16, 84),
                Size = new Size(320, 150),
                ColumnCount = 2,
                RowCount = 5,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            detailGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118f));
            detailGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            lblNilaiKode = AddDetailRow(detailGrid, 0, "Kode Barang", isMono: true);
            lblNilaiNama = AddDetailRow(detailGrid, 1, "Nama Barang", isMono: false);
            lblNilaiKategori = AddDetailRow(detailGrid, 2, "Kategori", isMono: false);
            lblNilaiHarga = AddDetailRow(detailGrid, 3, "Harga Satuan", isMono: true);
            lblNilaiStok = AddDetailRow(detailGrid, 4, "Stok Tersedia", isMono: true);

            cardHasil.Controls.AddRange(new Control[] { lblJudulHasil, lblStatus, detailGrid });

            leftStack.Controls.Add(cardCari, 0, 0);
            leftStack.Controls.Add(cardHasil, 0, 1);

            var cardRef = ThemeHelper.CreateCardPanel();
            cardRef.Dock = DockStyle.Fill;
            cardRef.Padding = new Padding(1);

            var lblRefHeader = new Label
            {
                Text = $"Daftar Referensi Barang ({semuaData.Count} data di memori)",
                Font = ThemeHelper.BodyBoldFont,
                ForeColor = ThemeHelper.TextSecondary,
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(12, 8, 12, 0),
                BackColor = ThemeHelper.SubtleSurfaceBg
            };

            dgvRef = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = semuaData
            };
            ThemeHelper.StyleDataGridView(dgvRef);
            dgvRef.CellClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < semuaData.Count)
                {
                    txtKode.Text = semuaData[e.RowIndex].Kode;
                    errorProvider1.SetError(txtKode, string.Empty);
                }
            };

            cardRef.Controls.Add(dgvRef);
            cardRef.Controls.Add(lblRefHeader);

            split.Controls.Add(leftStack, 0, 0);
            split.Controls.Add(cardRef, 1, 0);

            Controls.Add(split);
            Controls.Add(header);

            AcceptButton = btnCari;

            Load += (_, _) =>
            {
                ThemeHelper.FormatKolomKode(dgvRef, nameof(Barang.Kode));
                ThemeHelper.FormatKolomRupiah(dgvRef, nameof(Barang.Harga));
                ThemeHelper.FormatKolomAngka(dgvRef, nameof(Barang.Stok));
                if (dgvRef.Columns[nameof(Barang.Kode)] is DataGridViewColumn colKode) colKode.MinimumWidth = 76;
                if (dgvRef.Columns[nameof(Barang.Nama)] is DataGridViewColumn colNama) colNama.FillWeight = 160f;
                if (dgvRef.Columns[nameof(Barang.Kategori)] is DataGridViewColumn colKat) colKat.FillWeight = 95f;
                if (dgvRef.Columns[nameof(Barang.Harga)] is DataGridViewColumn colHarga) colHarga.MinimumWidth = 108;
                if (dgvRef.Columns[nameof(Barang.Stok)] is DataGridViewColumn colStok) colStok.MinimumWidth = 56;
                KosongkanHasil();
                txtKode.Focus();
            };
        }

        private static Label AddDetailRow(TableLayoutPanel grid, int row, string label, bool isMono)
        {
            var lblKey = new Label
            {
                Text = label,
                ForeColor = ThemeHelper.TextSecondary,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 4, 0, 4)
            };

            var lblVal = new Label
            {
                Text = "-",
                Font = isMono ? ThemeHelper.MonoBoldFont : ThemeHelper.BodyBoldFont,
                ForeColor = ThemeHelper.TextPrimary,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 4, 0, 4)
            };

            grid.Controls.Add(lblKey, 0, row);
            grid.Controls.Add(lblVal, 1, row);
            return lblVal;
        }

        private void btnCari_Click(object? sender, EventArgs e)
        {
            string kode = txtKode.Text.Trim();

            if (string.IsNullOrEmpty(kode))
            {
                errorProvider1.SetError(txtKode, "Kode barang tidak boleh kosong.");
                lblStatus.ForeColor = ThemeHelper.ErrorFg;
                lblStatus.Text = "Validasi gagal: masukkan kode barang terlebih dahulu.";
                KosongkanNilaiDetail();
                txtKode.Focus();
                return;
            }

            errorProvider1.SetError(txtKode, string.Empty);

            int idx = CariLinear(semuaData, kode);
            if (idx >= 0)
            {
                Barang barang = semuaData[idx];
                lblStatus.ForeColor = ThemeHelper.SuccessFg;
                lblStatus.Text = $"Barang ditemukan pada indeks ke-{idx}.";
                lblNilaiKode.Text = barang.Kode;
                lblNilaiNama.Text = barang.Nama;
                lblNilaiKategori.Text = barang.Kategori;
                lblNilaiHarga.Text = PencarianService.FormatRupiah(barang.Harga);
                lblNilaiStok.Text = $"{barang.Stok} unit";

                dgvRef.ClearSelection();
                if (idx < dgvRef.Rows.Count)
                {
                    dgvRef.Rows[idx].Selected = true;
                    dgvRef.FirstDisplayedScrollingRowIndex = idx;
                }
            }
            else
            {
                lblStatus.ForeColor = ThemeHelper.ErrorFg;
                lblStatus.Text = $"Barang dengan kode \"{kode}\" tidak ditemukan.";
                KosongkanNilaiDetail();
                dgvRef.ClearSelection();
            }
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtKode.Clear();
            KosongkanHasil();
            dgvRef.ClearSelection();
            txtKode.Focus();
        }

        private void KosongkanHasil()
        {
            lblStatus.ForeColor = ThemeHelper.TextSecondary;
            lblStatus.Text = "Masukkan kode barang lalu klik Cari Barang.";
            KosongkanNilaiDetail();
        }

        private void KosongkanNilaiDetail()
        {
            lblNilaiKode.Text = "-";
            lblNilaiNama.Text = "-";
            lblNilaiKategori.Text = "-";
            lblNilaiHarga.Text = "-";
            lblNilaiStok.Text = "-";
        }
    }
}

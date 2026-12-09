using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TugasPertemuan13.Models;
using TugasPertemuan13.Services;
using TugasPertemuan13.UI;

namespace TugasPertemuan13.Forms
{
    public class FrmTugas2 : Form
    {
        private readonly List<Barang> semuaData;
        private TextBox txtCari = null!;
        private Button btnReset = null!;
        private Label lblHasil = null!;
        private DataGridView dgvBarang = null!;
        private Panel emptyBanner = null!;
        private System.Windows.Forms.Timer timerCari = null!;

        public FrmTugas2()
        {
            semuaData = DataSeedService.BuatDataBarang();
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            ThemeHelper.StyleChildForm(
                this,
                "Tugas 2: Pencarian Nama Real-time + Debounce",
                new Size(880, 580),
                new Size(740, 500));

            timerCari = new System.Windows.Forms.Timer
            {
                Interval = 300
            };
            timerCari.Tick += timerCari_Tick;

            var header = ThemeHelper.CreateHeaderBar(
                "TUGAS 02",
                "Pencarian Nama Real-time dengan Debounce (300 ms)",
                "Filter LINQ Where dan Contains (OrdinalIgnoreCase) dipicu Timer 300 ms agar mengetik tetap responsif.");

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

            var filterLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 3
            };
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116f));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblCari = new Label
            {
                Text = "Kata Kunci Nama Barang",
                Font = ThemeHelper.BodyBoldFont,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            txtCari = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 10, 4),
                PlaceholderText = "Ketik sebagian nama barang (misal: usb, laptop, wifi)..."
            };
            ThemeHelper.StyleInputControl(txtCari);
            txtCari.TextChanged += txtCari_TextChanged;

            btnReset = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 4)
            };
            ThemeHelper.StyleSecondaryButton(btnReset, "Reset");
            btnReset.Click += btnReset_Click;

            lblHasil = new Label
            {
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 0)
            };

            filterLayout.Controls.Add(lblCari, 0, 0);
            filterLayout.Controls.Add(txtCari, 0, 1);
            filterLayout.Controls.Add(btnReset, 1, 1);
            filterLayout.Controls.Add(lblHasil, 0, 2);
            filterLayout.SetColumnSpan(lblHasil, 2);
            cardFilter.Controls.Add(filterLayout);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12 };

            var cardTable = ThemeHelper.CreateCardPanel();
            cardTable.Dock = DockStyle.Fill;
            cardTable.Padding = new Padding(1);

            dgvBarang = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleDataGridView(dgvBarang);

            emptyBanner = ThemeHelper.CreateEmptyBanner(
                "Tidak ada nama barang yang cocok dengan kata kunci.",
                ResetPencarian);

            cardTable.Controls.Add(dgvBarang);
            cardTable.Controls.Add(emptyBanner);

            body.Controls.Add(cardTable);
            body.Controls.Add(spacer);
            body.Controls.Add(cardFilter);

            Controls.Add(body);
            Controls.Add(header);

            Load += (_, _) =>
            {
                TampilkanData();
                txtCari.Focus();
            };

            FormClosed += (_, _) => timerCari.Dispose();
        }

        private void txtCari_TextChanged(object? sender, EventArgs e)
        {
            timerCari.Stop();
            timerCari.Start();
        }

        private void timerCari_Tick(object? sender, EventArgs e)
        {
            timerCari.Stop();
            TampilkanData();
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            ResetPencarian();
        }

        private void ResetPencarian()
        {
            timerCari.Stop();
            txtCari.Clear();
            TampilkanData();
            txtCari.Focus();
        }

        private void TampilkanData()
        {
            List<Barang> hasil = FilterService.CariNamaBarang(semuaData, txtCari.Text);
            dgvBarang.DataSource = hasil;
            ThemeHelper.FormatKolomKode(dgvBarang, nameof(Barang.Kode));
            ThemeHelper.FormatKolomRupiah(dgvBarang, nameof(Barang.Harga));
            ThemeHelper.FormatKolomAngka(dgvBarang, nameof(Barang.Stok));
            ThemeHelper.UpdateLabelHasil(lblHasil, hasil.Count, semuaData.Count, emptyBanner, "tidak ada nama barang yang cocok");
        }
    }
}

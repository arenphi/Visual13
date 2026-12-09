using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using TugasPertemuan13.Models;
using TugasPertemuan13.Services;
using TugasPertemuan13.UI;

namespace TugasPertemuan13.Forms
{
    public class FrmTugas5 : Form
    {
        private readonly List<Barang> dataTerurut;
        private TextBox txtKode = null!;
        private Button btnCari = null!;
        private Button btnBenchmark = null!;
        private ErrorProvider errorProvider1 = null!;

        private Label lblStatus = null!;
        private Label lblIndeks = null!;
        private Label lblLangkahLinear = null!;
        private Label lblLangkahBiner = null!;
        private Label lblBenchmarkLinear = null!;
        private Label lblBenchmarkBiner = null!;
        private Label lblDetailBarang = null!;
        private Panel pnlBarLinear = null!;
        private Panel pnlBarBiner = null!;
        private DataGridView dgvData = null!;

        public FrmTugas5()
        {
            dataTerurut = DataSeedService.BuatDataBarang10000();
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            ThemeHelper.StyleChildForm(
                this,
                "Tugas 5: Binary Search dan Perbandingan",
                new Size(1060, 720),
                new Size(920, 620));

            errorProvider1 = new ErrorProvider { ContainerControl = this };

            var header = ThemeHelper.CreateHeaderBar(
                "TUGAS 05",
                "Binary Search vs Linear Search (10.000 Data Terurut)",
                "Diurutkan memakai StringComparer.Ordinal, dengan penghitung langkah perbandingan dan benchmark Stopwatch.");

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 16, 20, 16)
            };

            var cardInput = ThemeHelper.CreateCardPanel(accentTopEdge: true);
            cardInput.Dock = DockStyle.Top;
            cardInput.AutoSize = true;
            cardInput.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardInput.Padding = new Padding(16, 14, 16, 12);

            var topLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 3,
                RowCount = 3
            };
            topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 196f));
            topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245f));
            topLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            topLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            topLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblKode = new Label
            {
                Text = "Kode Barang Target (BRG00001 sampai BRG10000)",
                Font = ThemeHelper.BodyBoldFont,
                AutoSize = true
            };

            txtKode = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 10, 6),
                Text = "BRG05000",
                PlaceholderText = "Misal: BRG00001"
            };
            ThemeHelper.StyleInputControl(txtKode);

            btnCari = new Button { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 10, 6) };
            ThemeHelper.StylePrimaryButton(btnCari, "Cari & Bandingkan");
            btnCari.Click += btnCari_Click;

            btnBenchmark = new Button { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 0, 6) };
            ThemeHelper.StyleSecondaryButton(btnBenchmark, "Benchmark 100.000x");
            btnBenchmark.Click += btnBenchmark_Click;

            var quickFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 0)
            };

            var lblUjiCepat = new Label
            {
                Text = "Skenario uji:",
                ForeColor = ThemeHelper.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 6, 8, 0)
            };
            quickFlow.Controls.Add(lblUjiCepat);

            AddQuickButton(quickFlow, "Awal (BRG00001)", "BRG00001");
            AddQuickButton(quickFlow, "Tengah (BRG05000)", "BRG05000");
            AddQuickButton(quickFlow, "Akhir (BRG10000)", "BRG10000");
            AddQuickButton(quickFlow, "Tidak Ada (BRG99999)", "BRG99999");

            topLayout.Controls.Add(lblKode, 0, 0);
            topLayout.Controls.Add(txtKode, 0, 1);
            topLayout.Controls.Add(btnCari, 1, 1);
            topLayout.Controls.Add(btnBenchmark, 2, 1);
            topLayout.Controls.Add(quickFlow, 0, 2);
            topLayout.SetColumnSpan(quickFlow, 3);
            cardInput.Controls.Add(topLayout);

            var spacer1 = new Panel { Dock = DockStyle.Top, Height = 12 };

            var cardMetrik = ThemeHelper.CreateCardPanel();
            cardMetrik.Dock = DockStyle.Top;
            cardMetrik.AutoSize = true;
            cardMetrik.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardMetrik.Padding = new Padding(16, 12, 16, 12);

            var metrikHost = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 3
            };
            metrikHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            metrikHost.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            metrikHost.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            metrikHost.RowStyles.Add(new RowStyle(SizeType.Absolute, 124f));

            lblStatus = new Label
            {
                Text = "Pilih skenario uji atau ketik kode target untuk membandingkan langkah pencarian.",
                Font = ThemeHelper.BodyBoldFont,
                ForeColor = ThemeHelper.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            lblDetailBarang = new Label
            {
                Text = "Detail barang: -",
                ForeColor = ThemeHelper.TextPrimary,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };

            var metricsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2
            };
            metricsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));
            metricsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
            metricsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
            metricsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 56f));
            metricsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 44f));

            lblIndeks = AddMetricCell(metricsGrid, 0, 0, "Indeks Hasil", "-", isAccent: false, out _);
            lblLangkahLinear = AddMetricCell(metricsGrid, 1, 0, "Perbandingan Linear Search", "-", isAccent: false, out pnlBarLinear);
            lblLangkahBiner = AddMetricCell(metricsGrid, 2, 0, "Perbandingan Binary Search", "-", isAccent: true, out pnlBarBiner);

            AddMetricCell(metricsGrid, 0, 1, "Populasi Data Terurut", "10.000 barang (Ordinal)", isAccent: false, out _);
            lblBenchmarkLinear = AddMetricCell(metricsGrid, 1, 1, "Stopwatch Linear (100.000x)", "Belum dijalankan", isAccent: false, out _);
            lblBenchmarkBiner = AddMetricCell(metricsGrid, 2, 1, "Stopwatch Binary (100.000x)", "Belum dijalankan", isAccent: true, out _);

            metrikHost.Controls.Add(lblStatus, 0, 0);
            metrikHost.Controls.Add(lblDetailBarang, 0, 1);
            metrikHost.Controls.Add(metricsGrid, 0, 2);
            cardMetrik.Controls.Add(metrikHost);

            var spacer2 = new Panel { Dock = DockStyle.Top, Height = 12 };

            var cardTable = ThemeHelper.CreateCardPanel();
            cardTable.Dock = DockStyle.Fill;
            cardTable.Padding = new Padding(1);

            dgvData = new DataGridView { Dock = DockStyle.Fill };
            ThemeHelper.StyleDataGridView(dgvData);
            cardTable.Controls.Add(dgvData);

            body.Controls.Add(cardTable);
            body.Controls.Add(spacer2);
            body.Controls.Add(cardMetrik);
            body.Controls.Add(spacer1);
            body.Controls.Add(cardInput);

            Controls.Add(body);
            Controls.Add(header);

            AcceptButton = btnCari;

            Load += (_, _) =>
            {
                dgvData.DataSource = dataTerurut;
                ThemeHelper.FormatKolomKode(dgvData, nameof(Barang.Kode));
                ThemeHelper.FormatKolomRupiah(dgvData, nameof(Barang.Harga));
                ThemeHelper.FormatKolomAngka(dgvData, nameof(Barang.Stok));
                JalankanPencarianTunggal();
            };
        }

        private void AddQuickButton(FlowLayoutPanel parent, string text, string kodeTarget)
        {
            var btn = new Button
            {
                AutoSize = true,
                Margin = new Padding(0, 0, 8, 0)
            };
            ThemeHelper.StyleSecondaryButton(btn, text);
            btn.Height = 28;
            btn.Font = ThemeHelper.CaptionFont;
            btn.Click += (_, _) =>
            {
                txtKode.Text = kodeTarget;
                JalankanPencarianTunggal();
            };
            parent.Controls.Add(btn);
        }

        private static Label AddMetricCell(
            TableLayoutPanel grid,
            int col,
            int row,
            string caption,
            string initialValue,
            bool isAccent,
            out Panel ratioBar)
        {
            var cell = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = isAccent ? ThemeHelper.AccentTintBg : ThemeHelper.SubtleSurfaceBg,
                Margin = new Padding(0, 0, 8, 6),
                Padding = new Padding(10, 4, 10, 4)
            };

            var lblCap = new Label
            {
                Text = caption,
                Font = ThemeHelper.CaptionFont,
                ForeColor = isAccent ? ThemeHelper.AccentBg : ThemeHelper.TextSecondary,
                AutoSize = true,
                Location = new Point(10, 4)
            };

            var lblVal = new Label
            {
                Text = initialValue,
                Font = ThemeHelper.MonoBoldFont,
                ForeColor = ThemeHelper.TextPrimary,
                AutoSize = true,
                Location = new Point(10, 22)
            };

            ratioBar = new Panel
            {
                Location = new Point(10, 44),
                Size = new Size(0, 4),
                BackColor = isAccent ? ThemeHelper.AccentBg : ThemeHelper.HeaderBg
            };

            cell.Controls.Add(lblCap);
            cell.Controls.Add(lblVal);
            if (row == 0 && col > 0)
            {
                cell.Controls.Add(ratioBar);
            }

            grid.Controls.Add(cell, col, row);
            return lblVal;
        }

        private void btnCari_Click(object? sender, EventArgs e)
        {
            JalankanPencarianTunggal();
        }

        private bool ValidasiKode(out string kode)
        {
            kode = txtKode.Text.Trim();
            if (string.IsNullOrEmpty(kode))
            {
                errorProvider1.SetError(txtKode, "Kode barang harus diisi.");
                lblStatus.ForeColor = ThemeHelper.ErrorFg;
                lblStatus.Text = "Validasi gagal: masukkan kode barang terlebih dahulu.";
                txtKode.Focus();
                return false;
            }

            errorProvider1.SetError(txtKode, string.Empty);
            return true;
        }

        private void JalankanPencarianTunggal()
        {
            if (!ValidasiKode(out string kode))
            {
                return;
            }

            int langkahLinear = 0;
            int langkahBiner = 0;

            int idxLinear = PencarianService.CariLinear(dataTerurut, kode, ref langkahLinear);
            int idxBiner = PencarianService.CariBiner(dataTerurut, kode, ref langkahBiner);

            UpdateBarPerbandingan(langkahLinear, langkahBiner);

            lblIndeks.Text = idxBiner >= 0 ? $"Indeks {idxBiner}" : "-1 (tidak ada)";
            lblLangkahLinear.Text = $"{langkahLinear:N0} langkah";
            lblLangkahBiner.Text = $"{langkahBiner:N0} langkah";

            if (idxBiner >= 0 && idxBiner == idxLinear)
            {
                Barang item = dataTerurut[idxBiner];
                lblStatus.ForeColor = ThemeHelper.SuccessFg;
                lblStatus.Text = $"Data \"{kode}\" ditemukan pada indeks ke-{idxBiner}.";
                lblDetailBarang.Text = $"Detail: {item.Kode} | {item.Nama} | {item.Kategori} | {PencarianService.FormatRupiah(item.Harga)} | Stok {item.Stok}";
                SorotBarisGrid(idxBiner);
            }
            else
            {
                lblStatus.ForeColor = ThemeHelper.ErrorFg;
                lblStatus.Text = $"Data dengan kode \"{kode}\" tidak ditemukan (kedua metode mengembalikan -1).";
                lblDetailBarang.Text = "Detail barang: -";
                dgvData.ClearSelection();
            }
        }

        private void UpdateBarPerbandingan(int langkahLinear, int langkahBiner)
        {
            const int maxWidth = 260;
            int maks = Math.Max(1, Math.Max(langkahLinear, langkahBiner));
            pnlBarLinear.Width = Math.Max(4, (int)Math.Round((double)langkahLinear / maks * maxWidth));
            pnlBarBiner.Width = Math.Max(4, (int)Math.Round((double)langkahBiner / maks * maxWidth));
        }

        private void SorotBarisGrid(int index)
        {
            if (index >= 0 && index < dgvData.Rows.Count)
            {
                dgvData.ClearSelection();
                dgvData.Rows[index].Selected = true;
                dgvData.FirstDisplayedScrollingRowIndex = index;
            }
        }

        private async void btnBenchmark_Click(object? sender, EventArgs e)
        {
            if (!ValidasiKode(out string kode))
            {
                return;
            }

            btnBenchmark.Enabled = false;
            btnCari.Enabled = false;
            lblBenchmarkLinear.Text = "Mengukur 100.000x...";
            lblBenchmarkBiner.Text = "Mengukur 100.000x...";
            lblStatus.ForeColor = ThemeHelper.TextSecondary;
            lblStatus.Text = $"Menjalankan benchmark 100.000 pencarian untuk kode \"{kode}\"...";

            try
            {
                BenchmarkResult hasil = await Task.Run(() =>
                    PencarianService.JalankanBenchmark(dataTerurut, kode, 100_000));

                UpdateBarPerbandingan(hasil.LangkahLinear, hasil.LangkahBiner);

                lblIndeks.Text = hasil.IndeksBiner >= 0 ? $"Indeks {hasil.IndeksBiner}" : "-1 (tidak ada)";
                lblLangkahLinear.Text = $"{hasil.LangkahLinear:N0} langkah";
                lblLangkahBiner.Text = $"{hasil.LangkahBiner:N0} langkah";
                lblBenchmarkLinear.Text = $"{hasil.WaktuLinearMs:F2} ms";

                double rasio = hasil.WaktuBinerMs > 0.0001
                    ? hasil.WaktuLinearMs / hasil.WaktuBinerMs
                    : 0;
                lblBenchmarkBiner.Text = rasio > 1
                    ? $"{hasil.WaktuBinerMs:F2} ms ({rasio:F1}x cepat)"
                    : $"{hasil.WaktuBinerMs:F2} ms";

                if (hasil.IndeksBiner >= 0)
                {
                    Barang item = dataTerurut[hasil.IndeksBiner];
                    lblStatus.ForeColor = ThemeHelper.SuccessFg;
                    lblStatus.Text = $"Benchmark selesai untuk \"{kode}\" (indeks {hasil.IndeksBiner}).";
                    lblDetailBarang.Text = $"Detail: {item.Kode} | {item.Nama} | {item.Kategori} | {PencarianService.FormatRupiah(item.Harga)} | Stok {item.Stok}";
                    SorotBarisGrid(hasil.IndeksBiner);
                }
                else
                {
                    lblStatus.ForeColor = ThemeHelper.ErrorFg;
                    lblStatus.Text = $"Benchmark selesai: \"{kode}\" tidak ditemukan (kasus terburuk kedua algoritma).";
                    lblDetailBarang.Text = "Detail barang: -";
                    dgvData.ClearSelection();
                }
            }
            finally
            {
                btnBenchmark.Enabled = true;
                btnCari.Enabled = true;
            }
        }
    }
}

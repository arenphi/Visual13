using System;
using System.Drawing;
using System.Windows.Forms;
using TugasPertemuan13.UI;

namespace TugasPertemuan13.Forms
{
    public class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            Text = "Pertemuan 13: Pencarian dan Penyaringan Data";
            Size = new Size(1100, 700);
            MinimumSize = new Size(980, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ThemeHelper.CanvasBg;
            ForeColor = ThemeHelper.TextPrimary;
            Font = ThemeHelper.BodyFont;
            AutoScaleMode = AutoScaleMode.Font;

            var header = ThemeHelper.CreateHeaderBar(
                "BAB 13",
                "Pencarian dan Penyaringan Data (Windows Forms .NET 8)",
                "Pilih modul latihan dari daftar indeks di kanan atau buka Proyek Mini Katalog di panel kiri.");

            // Komposisi asimetris (RHYTHM 3): panel kiri fokus proyek mini terpadu, kanan indeks terstruktur 01-05.
            var mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(24, 20, 24, 16)
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
            mainSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var leftPanel = BuildSpotlightPanel();
            leftPanel.Margin = new Padding(0, 0, 14, 0);

            var rightPanel = BuildLedgerIndexPanel();
            rightPanel.Margin = new Padding(10, 0, 0, 0);

            mainSplit.Controls.Add(leftPanel, 0, 0);
            mainSplit.Controls.Add(rightPanel, 1, 0);

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                BackColor = ThemeHelper.SubtleSurfaceBg,
                Padding = new Padding(24, 0, 24, 0)
            };
            footer.Paint += (_, e) =>
            {
                using var pen = new Pen(ThemeHelper.BorderColor, 1f);
                e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            var lblFooter = new Label
            {
                Text = "Navigasi keyboard: Tab berpindah kontrol, Enter membuka modul terpilih, Esc menutup form tugas.",
                ForeColor = ThemeHelper.TextSecondary,
                Font = ThemeHelper.CaptionFont,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            footer.Controls.Add(lblFooter);

            Controls.Add(mainSplit);
            Controls.Add(footer);
            Controls.Add(header);
        }

        private Panel BuildSpotlightPanel()
        {
            var container = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            container.RowStyles.Add(new RowStyle(SizeType.Percent, 68f));
            container.RowStyles.Add(new RowStyle(SizeType.Percent, 32f));

            // Satu focal point utama: Tugas 6 (Mini Proyek Katalog + Ekspor CSV).
            var cardCapstone = ThemeHelper.CreateCardPanel(accentTopEdge: true);
            cardCapstone.Dock = DockStyle.Fill;
            cardCapstone.Margin = new Padding(0, 0, 0, 12);

            var layoutCap = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5
            };
            layoutCap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layoutCap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutCap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutCap.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            layoutCap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutCap.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblNum = new Label
            {
                Text = "06 / PROYEK MINI",
                Font = ThemeHelper.MonoBoldFont,
                ForeColor = ThemeHelper.AccentBg,
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 6)
            };

            var lblTitle = new Label
            {
                Text = "Katalog Buku Perpustakaan dan Ekspor CSV",
                Font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold),
                ForeColor = ThemeHelper.TextPrimary,
                Dock = DockStyle.Fill,
                AutoSize = true,
                MaximumSize = new Size(340, 0),
                Margin = new Padding(0, 0, 0, 8)
            };

            var lblDesc = new Label
            {
                Text = "Pencarian teks dengan debounce, filter kategori, rentang harga, rentang tanggal, pengurutan, validasi ErrorProvider, dan ekspor CSV UTF-8.",
                Font = ThemeHelper.BodyFont,
                ForeColor = ThemeHelper.TextSecondary,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8)
            };

            var lblSpec = new Label
            {
                Text = "Cakupan: 18 data, 7 kolom, CsvAman, try-catch IO",
                Font = ThemeHelper.MonoFont,
                ForeColor = ThemeHelper.TextPrimary,
                BackColor = ThemeHelper.SubtleSurfaceBg,
                Padding = new Padding(8, 6, 8, 6),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 14)
            };

            var btnOpenCapstone = new Button
            {
                Width = 210,
                Margin = new Padding(0)
            };
            ThemeHelper.StylePrimaryButton(btnOpenCapstone, "Buka Proyek Mini (Tugas 6)");
            btnOpenCapstone.Click += (_, _) => OpenTask(() => new FrmTugas6());

            layoutCap.Controls.Add(lblNum, 0, 0);
            layoutCap.Controls.Add(lblTitle, 0, 1);
            layoutCap.Controls.Add(lblDesc, 0, 2);
            layoutCap.Controls.Add(lblSpec, 0, 3);
            layoutCap.Controls.Add(btnOpenCapstone, 0, 4);
            cardCapstone.Controls.Add(layoutCap);

            // Panel panduan ringkas di bawah focal point agar ruang seimbang tanpa filler cards.
            var cardNotes = ThemeHelper.CreateCardPanel();
            cardNotes.Dock = DockStyle.Fill;
            cardNotes.BackColor = ThemeHelper.SubtleSurfaceBg;

            var lblNotesTitle = new Label
            {
                Text = "Catatan Pengujian Cepat",
                Font = ThemeHelper.BodyBoldFont,
                ForeColor = ThemeHelper.TextPrimary,
                Dock = DockStyle.Top,
                Height = 24
            };

            var lblNotesBody = new Label
            {
                Text = "- Tugas 1 wajib tanpa LINQ dan tanpa List.Find.\n- Tugas 4 uji input: O'Neil, [abc], %, *, kosong.\n- Tugas 5 uji BRG00001, BRG05000, BRG10000, BRG99999.",
                Font = ThemeHelper.CaptionFont,
                ForeColor = ThemeHelper.TextSecondary,
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 4, 0, 0)
            };

            cardNotes.Controls.Add(lblNotesBody);
            cardNotes.Controls.Add(lblNotesTitle);

            container.Controls.Add(cardCapstone, 0, 0);
            container.Controls.Add(cardNotes, 0, 1);
            return container;
        }

        private Panel BuildLedgerIndexPanel()
        {
            var card = ThemeHelper.CreateCardPanel();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(20, 16, 20, 16);

            var ledger = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                AutoScroll = false
            };
            ledger.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            AddGroupHeader(ledger, "DASAR: PENCARIAN MANUAL & REAL-TIME");
            AddLedgerRow(
                ledger,
                "01",
                "Pencarian Barang (Linear Search)",
                "Perulangan for manual case-insensitive, ErrorProvider, format Rupiah.",
                () => OpenTask(() => new FrmTugas1()));
            AddLedgerRow(
                ledger,
                "02",
                "Pencarian Nama Real-time + Debounce",
                "LINQ Where/Contains, Timer 300 ms, indikator Firebrick saat 0 data.",
                () => OpenTask(() => new FrmTugas2()));

            AddGroupHeader(ledger, "MENENGAH: MULTI-KRITERIA & DATATABLE");
            AddLedgerRow(
                ledger,
                "03",
                "Filter Multi-Kriteria",
                "FilterProduk terpisah dari UI, rentang harga, stok, dan pengurutan.",
                () => OpenTask(() => new FrmTugas3()));
            AddLedgerRow(
                ledger,
                "04",
                "Filter DataTable dan RowFilter",
                "BindingSource.Filter dua kolom (Nama/Kategori), EscapeLike, InvariantCulture.",
                () => OpenTask(() => new FrmTugas4()));

            AddGroupHeader(ledger, "LANJUTAN: ALGORITMA & BENCHMARK");
            AddLedgerRow(
                ledger,
                "05",
                "Binary Search dan Perbandingan",
                "10.000 data terurut Ordinal, hitung langkah, Stopwatch 100.000 iterasi.",
                () => OpenTask(() => new FrmTugas5()),
                isLast: true);

            card.Controls.Add(ledger);
            return card;
        }

        private static void AddGroupHeader(TableLayoutPanel parent, string text)
        {
            var lbl = new Label
            {
                Text = text,
                Font = ThemeHelper.CaptionFont,
                ForeColor = ThemeHelper.AccentBg,
                AutoSize = true,
                UseMnemonic = false,
                Margin = new Padding(0, 8, 0, 2)
            };
            int row = parent.RowCount++;
            parent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            parent.Controls.Add(lbl, 0, row);
        }

        private static void AddLedgerRow(
            TableLayoutPanel parent,
            string nomor,
            string judul,
            string deskripsi,
            Action onOpen,
            bool isLast = false)
        {
            var rowPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 62,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 2),
                Padding = new Padding(4, 6, 4, 6)
            };
            rowPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40f));
            rowPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            rowPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96f));
            rowPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            if (!isLast)
            {
                rowPanel.Paint += (_, e) =>
                {
                    using var pen = new Pen(ThemeHelper.BorderColor, 1f);
                    e.Graphics.DrawLine(pen, 0, rowPanel.Height - 1, rowPanel.Width, rowPanel.Height - 1);
                };
            }

            var lblNo = new Label
            {
                Text = nomor,
                Font = ThemeHelper.MonoBoldFont,
                ForeColor = ThemeHelper.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var textStack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(4, 2, 10, 0)
            };
            textStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            textStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            textStack.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var lblJudul = new Label
            {
                Text = judul,
                Font = ThemeHelper.BodyBoldFont,
                ForeColor = ThemeHelper.TextPrimary,
                AutoSize = true,
                UseMnemonic = false
            };
            var lblDesk = new Label
            {
                Text = deskripsi,
                Font = ThemeHelper.CaptionFont,
                ForeColor = ThemeHelper.TextSecondary,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                UseMnemonic = false
            };
            textStack.Controls.Add(lblJudul, 0, 0);
            textStack.Controls.Add(lblDesk, 0, 1);

            var btn = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 5, 0, 5)
            };
            ThemeHelper.StyleSecondaryButton(btn, "Buka");
            btn.Click += (_, _) => onOpen();

            rowPanel.Controls.Add(lblNo, 0, 0);
            rowPanel.Controls.Add(textStack, 1, 0);
            rowPanel.Controls.Add(btn, 2, 0);

            int row = parent.RowCount++;
            parent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            parent.Controls.Add(rowPanel, 0, row);
        }

        private void OpenTask(Func<Form> factory)
        {
            using Form form = factory();
            form.ShowDialog(this);
        }
    }
}

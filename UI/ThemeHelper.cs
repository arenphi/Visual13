using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace TugasPertemuan13.UI
{
    public static class ThemeHelper
    {
        // Design Read: Warm Ledger / Precision Desktop Workbench (Dial: ENERGY 2 / RHYTHM 3 / MOTION 1).
        // Palette lock (R-29): 2 warna inti (Warm Paper + Charcoal Ink) dan 1 aksen Terracotta (#B4431E).
        public static readonly Color CanvasBg = Color.FromArgb(246, 245, 240);        // #F6F5F0
        public static readonly Color SurfaceBg = Color.FromArgb(255, 255, 255);       // #FFFFFF
        public static readonly Color SubtleSurfaceBg = Color.FromArgb(239, 236, 228); // #EFECE4
        public static readonly Color BorderColor = Color.FromArgb(216, 212, 200);     // #D8D4C8
        public static readonly Color HeaderBg = Color.FromArgb(27, 30, 35);           // #1B1E23
        public static readonly Color HeaderFg = Color.FromArgb(250, 249, 246);        // #FAF9F6
        public static readonly Color HeaderSubFg = Color.FromArgb(209, 205, 195);     // #D1CDC3

        public static readonly Color TextPrimary = Color.FromArgb(27, 30, 35);        // #1B1E23
        public static readonly Color TextSecondary = Color.FromArgb(75, 82, 94);      // #4B525E

        public static readonly Color AccentBg = Color.FromArgb(180, 67, 30);          // #B4431E
        public static readonly Color AccentHoverBg = Color.FromArgb(150, 54, 22);     // #963616
        public static readonly Color AccentTintBg = Color.FromArgb(251, 234, 227);    // #FBEAE3

        public static readonly Color SecondaryBtnBg = Color.FromArgb(239, 236, 228);
        public static readonly Color SecondaryBtnHoverBg = Color.FromArgb(224, 219, 207);

        public static readonly Color SuccessBg = Color.FromArgb(220, 252, 231);
        public static readonly Color SuccessFg = Color.FromArgb(22, 101, 52);
        public static readonly Color ErrorBg = Color.FromArgb(254, 226, 226);
        public static readonly Color ErrorFg = Color.Firebrick;

        // Skala tipografi 8pt/Segoe UI dengan Consolas khusus kode dan angka tabular (ui-ux-pro-max §6).
        public static readonly Font TitleFont = new Font("Segoe UI Semibold", 13.5f, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 9.25f, FontStyle.Regular);
        public static readonly Font SectionFont = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font BodyBoldFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
        public static readonly Font CaptionFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font MonoFont = new Font("Consolas", 9.5f, FontStyle.Regular);
        public static readonly Font MonoBoldFont = new Font("Consolas", 10f, FontStyle.Bold);

        public static void StyleChildForm(Form form, string title, Size size, Size minimumSize)
        {
            form.Text = title;
            form.Size = size;
            form.MinimumSize = minimumSize;
            form.StartPosition = FormStartPosition.CenterParent;
            form.BackColor = CanvasBg;
            form.ForeColor = TextPrimary;
            form.Font = BodyFont;
            form.AutoScaleMode = AutoScaleMode.Font;
            form.KeyPreview = true;
            form.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    form.Close();
                }
            };
        }

        public static Panel CreateHeaderBar(string nomorModul, string judul, string subjudul)
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = HeaderBg,
                Padding = new Padding(24, 12, 24, 12)
            };

            // Motif identitas: garis aksen terracotta 3px di bawah header dan tag nomor monospaced.
            header.Paint += (_, e) =>
            {
                using var accentPen = new Pen(AccentBg, 3f);
                e.Graphics.DrawLine(accentPen, 0, header.Height - 2, header.Width, header.Height - 2);
            };
            header.Resize += (_, _) => header.Invalidate();

            var lblTag = new Label
            {
                Text = nomorModul,
                Font = MonoBoldFont,
                ForeColor = AccentTintBg,
                BackColor = AccentBg,
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2),
                Location = new Point(24, 14)
            };

            var lblJudul = new Label
            {
                Text = judul,
                Font = TitleFont,
                ForeColor = HeaderFg,
                AutoSize = true,
                UseMnemonic = false,
                Location = new Point(118, 11)
            };

            var lblSubjudul = new Label
            {
                Text = subjudul,
                Font = SubtitleFont,
                ForeColor = HeaderSubFg,
                AutoSize = true,
                Location = new Point(24, 44)
            };

            header.Controls.Add(lblTag);
            header.Controls.Add(lblJudul);
            header.Controls.Add(lblSubjudul);
            return header;
        }

        public static Panel CreateCardPanel(bool accentTopEdge = false)
        {
            var panel = new Panel
            {
                BackColor = SurfaceBg,
                Padding = new Padding(16)
            };

            panel.Paint += (_, e) =>
            {
                using var pen = new Pen(BorderColor, 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);

                if (accentTopEdge)
                {
                    using var topPen = new Pen(AccentBg, 3f);
                    e.Graphics.DrawLine(topPen, 0, 1, panel.Width - 1, 1);
                }
            };

            panel.Resize += (_, _) => panel.Invalidate();
            return panel;
        }

        public static void StylePrimaryButton(Button btn, string text)
        {
            btn.Text = text;
            btn.Font = BodyBoldFont;
            btn.BackColor = AccentBg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = AccentHoverBg;
            btn.FlatAppearance.MouseDownBackColor = HeaderBg;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;
            btn.UseMnemonic = false;
            btn.Padding = new Padding(14, 0, 14, 0);
            AttachFocusIndicator(btn, AccentTintBg);
        }

        public static void StyleSecondaryButton(Button btn, string text)
        {
            btn.Text = text;
            btn.Font = BodyFont;
            btn.BackColor = SecondaryBtnBg;
            btn.ForeColor = TextPrimary;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = SecondaryBtnHoverBg;
            btn.FlatAppearance.MouseDownBackColor = BorderColor;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;
            btn.UseMnemonic = false;
            btn.Padding = new Padding(12, 0, 12, 0);
            AttachFocusIndicator(btn, HeaderBg);
        }

        private static void AttachFocusIndicator(Button btn, Color ringColor)
        {
            // R-32: Indikator fokus keyboard jelas tanpa menghilangkan status hover/pressed.
            btn.Paint += (_, e) =>
            {
                if (!btn.Focused)
                {
                    return;
                }

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(ringColor, 2f);
                var rect = new Rectangle(2, 2, btn.Width - 5, btn.Height - 5);
                e.Graphics.DrawRectangle(pen, rect);
            };
            btn.GotFocus += (_, _) => btn.Invalidate();
            btn.LostFocus += (_, _) => btn.Invalidate();
        }

        public static void StyleInputControl(TextBox tb)
        {
            tb.Font = BodyFont;
            tb.BackColor = SurfaceBg;
            tb.ForeColor = TextPrimary;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.GotFocus += (_, _) => tb.BackColor = Color.FromArgb(255, 253, 249);
            tb.LostFocus += (_, _) => tb.BackColor = SurfaceBg;
        }

        public static void StyleComboBox(ComboBox cmb)
        {
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Font = BodyFont;
            cmb.BackColor = SurfaceBg;
            cmb.ForeColor = TextPrimary;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.BackgroundColor = SurfaceBg;
            dgv.GridColor = Color.FromArgb(230, 226, 216);

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = HeaderBg,
                ForeColor = HeaderFg,
                Font = BodyBoldFont,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0),
                SelectionBackColor = HeaderBg,
                SelectionForeColor = HeaderFg
            };

            dgv.RowTemplate.Height = 34;
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SurfaceBg,
                ForeColor = TextPrimary,
                Font = BodyFont,
                Padding = new Padding(10, 4, 10, 4),
                SelectionBackColor = AccentTintBg,
                SelectionForeColor = TextPrimary
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 249, 246),
                ForeColor = TextPrimary,
                Font = BodyFont,
                Padding = new Padding(10, 4, 10, 4),
                SelectionBackColor = AccentTintBg,
                SelectionForeColor = TextPrimary
            };

            typeof(DataGridView)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(dgv, true, null);
        }

        public static Panel CreateEmptyBanner(string pesan, Action onReset)
        {
            var banner = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                BackColor = ErrorBg,
                Padding = new Padding(12, 6, 12, 6),
                Visible = false
            };

            banner.Paint += (_, e) =>
            {
                using var pen = new Pen(ErrorFg, 1f);
                e.Graphics.DrawLine(pen, 0, 0, banner.Width, 0);
            };

            var lbl = new Label
            {
                Text = pesan,
                ForeColor = ErrorFg,
                Font = BodyBoldFont,
                AutoSize = true,
                Location = new Point(12, 13)
            };

            var btn = new Button
            {
                Dock = DockStyle.Right,
                Width = 116
            };
            StyleSecondaryButton(btn, "Reset Filter");
            btn.Height = 30;
            btn.Click += (_, _) => onReset();

            banner.Controls.Add(lbl);
            banner.Controls.Add(btn);
            return banner;
        }

        public static void FormatKolomKode(DataGridView dgv, string namaKolom)
        {
            if (dgv.Columns[namaKolom] is DataGridViewColumn col)
            {
                col.DefaultCellStyle.Font = MonoFont;
                col.FillWeight = 70f;
            }
        }

        public static void FormatKolomRupiah(DataGridView dgv, string namaKolom)
        {
            if (dgv.Columns[namaKolom] is DataGridViewColumn col)
            {
                col.DefaultCellStyle.Format = "C0";
                col.DefaultCellStyle.FormatProvider = new CultureInfo("id-ID");
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Font = MonoFont;
            }
        }

        public static void FormatKolomAngka(DataGridView dgv, string namaKolom)
        {
            if (dgv.Columns[namaKolom] is DataGridViewColumn col)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Font = MonoFont;
                col.FillWeight = 55f;
            }
        }

        public static void FormatKolomTanggal(DataGridView dgv, string namaKolom)
        {
            if (dgv.Columns[namaKolom] is DataGridViewColumn col)
            {
                col.DefaultCellStyle.Format = "dd MMM yyyy";
                col.DefaultCellStyle.FormatProvider = new CultureInfo("id-ID");
                col.DefaultCellStyle.Font = MonoFont;
            }
        }

        public static void UpdateLabelHasil(
            Label lbl,
            int tampil,
            int total,
            Panel? emptyBanner = null,
            string pesanKosong = "Tidak ada data yang cocok.")
        {
            if (tampil == 0)
            {
                lbl.ForeColor = ErrorFg;
                lbl.Text = $"Menampilkan 0 dari {total} data ({pesanKosong})";
                if (emptyBanner != null)
                {
                    emptyBanner.Visible = true;
                }
            }
            else
            {
                lbl.ForeColor = TextSecondary;
                lbl.Text = $"Menampilkan {tampil} dari {total} data";
                if (emptyBanner != null)
                {
                    emptyBanner.Visible = false;
                }
            }
        }
    }
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public class AdminHomePanel : UserControl
    {
        private DataGridView dgv;
        private Panel pCards;

        public AdminHomePanel()
        {
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Dock = DockStyle.Fill;
            this.Padding = new Padding(10);
            Build();
        }

        private void Build()
        {
            var lblHead = new Label();
            lblHead.Text = "Dashboard Overview";
            lblHead.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            lblHead.ForeColor = Color.White;
            lblHead.AutoSize = true;
            lblHead.Location = new Point(0, 10);
            this.Controls.Add(lblHead);

            var lblSub = new Label();
            lblSub.Text = "আজকের store summary দেখুন";
            lblSub.Font = new Font("Segoe UI", 10f);
            lblSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(0, 42);
            this.Controls.Add(lblSub);

            // ── Stat Cards row (horizontal, anchored left+right) ──────────────
            pCards = new Panel();
            pCards.Location = new Point(0, 72);
            pCards.Height = 115;
            pCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pCards.BackColor = Color.Transparent;
            this.Controls.Add(pCards);

            string[] titles  = { "Total Products", "Total Sales", "Employees", "Today Revenue", "Low Stock" };
            string[] icons   = { "📦", "🧾", "👥", "💰", "⚠" };
            Color[]  colors  = {
                Color.FromArgb(59,130,246),
                Color.FromArgb(16,185,129),
                Color.FromArgb(245,158,11),
                Color.FromArgb(139,92,246),
                Color.FromArgb(239,68,68)
            };

            string[] values;
            try
            {
                values = new[]
                {
                    DatabaseHelper.GetTotalProducts().ToString(),
                    DatabaseHelper.GetTotalSales().ToString(),
                    DatabaseHelper.GetTotalEmployees().ToString(),
                    "Tk " + DatabaseHelper.GetTodayRevenue().ToString("N2"),
                    DatabaseHelper.GetLowStockCount().ToString()
                };
            }
            catch
            {
                values = new[] { "--", "--", "--", "Tk 0.00", "--" };
            }

            for (int i = 0; i < titles.Length; i++)
                AddCard(pCards, titles[i], values[i], icons[i], colors[i], i);

            // ── Quick Actions ─────────────────────────────────────────────────
            var lblAct = new Label();
            lblAct.Text = "Quick Actions";
            lblAct.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            lblAct.ForeColor = Color.White;
            lblAct.AutoSize = true;
            lblAct.Location = new Point(0, 205);
            this.Controls.Add(lblAct);

            string[] acts = { "➕ Add Product", "👤 Add Employee", "📋 View Sales", "🖨 Report" };
            Color[] aclrs = {
                Color.FromArgb(59,130,246),
                Color.FromArgb(16,185,129),
                Color.FromArgb(245,158,11),
                Color.FromArgb(139,92,246)
            };
            for (int i = 0; i < acts.Length; i++)
            {
                var ab = new Button();
                ab.Text = acts[i];
                ab.Size = new Size(155, 46);
                ab.Location = new Point(i * 168, 232);
                ab.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                ab.FlatStyle = FlatStyle.Flat;
                ab.BackColor = aclrs[i];
                ab.ForeColor = Color.White;
                ab.Cursor = Cursors.Hand;
                ab.FlatAppearance.BorderSize = 0;
                this.Controls.Add(ab);
            }

            // ── Recent Sales label ────────────────────────────────────────────
            var lblRec = new Label();
            lblRec.Text = "Recent Sales (Last 7 Days)";
            lblRec.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            lblRec.ForeColor = Color.White;
            lblRec.AutoSize = true;
            lblRec.Location = new Point(0, 298);
            this.Controls.Add(lblRec);

            // ── DataGridView — anchored all sides so it fills remaining space ─
            dgv = new DataGridView();
            dgv.Location = new Point(0, 328);
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right;
            dgv.BackgroundColor = Color.FromArgb(30, 41, 59);
            dgv.BorderStyle = BorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 53);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.GridColor = Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 32;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            try
            {
                dgv.DataSource = DatabaseHelper.GetSalesReport(
                    DateTime.Today.AddDays(-7), DateTime.Today);
            }
            catch { }

            this.Controls.Add(dgv);

            // Resize: reflow cards evenly, grid auto-handles via Anchor
            this.Resize += (s, e) => ReflowCards();
        }

        private void ReflowCards()
        {
            if (pCards == null) return;
            int count = pCards.Controls.Count;
            if (count == 0) return;
            int gap = 14;
            int totalGap = gap * (count - 1);
            int cardW = (pCards.Width - totalGap) / count;
            if (cardW < 120) cardW = 120;
            for (int i = 0; i < count; i++)
                pCards.Controls[i].SetBounds(i * (cardW + gap), 0, cardW, 110);
        }

        private void AddCard(Panel parent, string title, string value, string icon, Color accent, int index)
        {
            var card = new Panel();
            card.Size = new Size(190, 110);
            card.Location = new Point(index * (190 + 14), 0);
            card.BackColor = Color.FromArgb(30, 41, 59);
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new SolidBrush(accent))
                    e.Graphics.FillRectangle(b, 0, 0, 5, card.Height);
                using (var pen = new Pen(Color.FromArgb(51, 65, 85), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var lIcon = new Label();
            lIcon.Text = icon;
            lIcon.Font = new Font("Segoe UI Emoji", 22f);
            lIcon.ForeColor = accent;
            lIcon.AutoSize = true;
            lIcon.Location = new Point(14, 13);
            card.Controls.Add(lIcon);

            var lTitle = new Label();
            lTitle.Text = title;
            lTitle.Font = new Font("Segoe UI", 8f);
            lTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lTitle.AutoSize = true;
            lTitle.Location = new Point(14, 60);
            card.Controls.Add(lTitle);

            var lVal = new Label();
            lVal.Text = value;
            lVal.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            lVal.ForeColor = Color.White;
            lVal.AutoSize = true;
            lVal.Location = new Point(14, 78);
            card.Controls.Add(lVal);

            parent.Controls.Add(card);
        }
    }
}

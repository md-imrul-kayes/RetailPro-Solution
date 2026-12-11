using System;
using System.Drawing;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public class ProductViewForm : UserControl
    {
        private TextBox txtSearch;
        private DataGridView dgv;
        private Label lblCount;
        private Panel pTop, pSum;

        public ProductViewForm()
        {
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Dock = DockStyle.Fill;
            Build();
            LoadData();
        }

        private void Build()
        {
            // ── Top bar ────────────────────────────────────
            pTop = new Panel();
            pTop.Location = new Point(0, 0);
            pTop.Height = 55;
            pTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pTop.BackColor = Color.FromArgb(30, 41, 59);
            pTop.Paint += (s, e) =>
            {
                using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Point(0, 0), new Point(pTop.Width, 0),
                    Color.FromArgb(59, 130, 246), Color.FromArgb(16, 185, 129)))
                    e.Graphics.FillRectangle(b, 0, 0, pTop.Width, 3);
            };
            this.Controls.Add(pTop);

            var lblTitle = new Label();
            lblTitle.Text = "📦  Product Catalog  (View Only)";
            lblTitle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(18, 16);
            pTop.Controls.Add(lblTitle);

            txtSearch = new TextBox();
            txtSearch.Size = new Size(240, 28);
            txtSearch.Location = new Point(550, 14);
            txtSearch.Font = new Font("Segoe UI", 10f);
            txtSearch.BackColor = Color.FromArgb(15, 23, 42);
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Text = "Search product...";
            txtSearch.GotFocus  += (s, e) => { if (txtSearch.Text == "Search product...") txtSearch.Text = ""; };
            txtSearch.LostFocus += (s, e) => { if (txtSearch.Text == "") txtSearch.Text = "Search product..."; };
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    LoadData(txtSearch.Text == "Search product..." ? "" : txtSearch.Text);
            };
            pTop.Controls.Add(txtSearch);

            var btnGo = new Button();
            btnGo.Text = "Search";
            btnGo.Size = new Size(82, 30);
            btnGo.Location = new Point(800, 13);
            btnGo.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnGo.FlatStyle = FlatStyle.Flat;
            btnGo.BackColor = Color.FromArgb(59, 130, 246);
            btnGo.ForeColor = Color.White;
            btnGo.FlatAppearance.BorderSize = 0;
            btnGo.Cursor = Cursors.Hand;
            btnGo.Click += (s, e) =>
                LoadData(txtSearch.Text == "Search product..." ? "" : txtSearch.Text);
            pTop.Controls.Add(btnGo);

            // ── Summary row ────────────────────────────────
            pSum = new Panel();
            pSum.Location = new Point(0, 63);
            pSum.Height = 36;
            pSum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pSum.BackColor = Color.FromArgb(22, 33, 53);
            this.Controls.Add(pSum);

            lblCount = new Label();
            lblCount.Text = "Loading...";
            lblCount.Font = new Font("Segoe UI", 9f);
            lblCount.ForeColor = Color.FromArgb(148, 163, 184);
            lblCount.AutoSize = true;
            lblCount.Location = new Point(18, 10);
            pSum.Controls.Add(lblCount);

            var lblNote = new Label();
            lblNote.Text = "ℹ  Read-only view. Go to Billing to purchase.";
            lblNote.Font = new Font("Segoe UI", 9f);
            lblNote.ForeColor = Color.FromArgb(251, 191, 36);
            lblNote.AutoSize = true;
            lblNote.Location = new Point(280, 10);
            pSum.Controls.Add(lblNote);

            // ── DataGridView — anchored all 4 sides ────────
            dgv = new DataGridView();
            dgv.Location = new Point(0, 107);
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
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 53);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.GridColor = Color.FromArgb(51, 65, 85);
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 32;
            this.Controls.Add(dgv);

            this.Resize += (s, e) =>
            {
                pTop.Width = this.Width;
                pSum.Width = this.Width;
                dgv.Size = new Size(this.Width, this.Height - 107);
            };
        }

        private void LoadData(string search = "")
        {
            try
            {
                var dt = DatabaseHelper.GetProducts(search);
                dgv.DataSource = dt;
                lblCount.Text = "Total: " + dt.Rows.Count + " products found";
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

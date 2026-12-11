using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public class ProductForm : UserControl
    {
        private TextBox txtId, txtName, txtPrice, txtQty, txtSearch;
        private ComboBox cmbCategory;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private DataGridView dgv;
        private Panel pnl, pSearch;

        public ProductForm()
        {
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Dock = DockStyle.Fill;
            Build();
            Load();
        }

        private void Build()
        {
            // ── Top Input Panel ────────────────────────────
            pnl = new Panel();
            pnl.Location = new Point(0, 0);
            pnl.Height = 210;
            pnl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnl.BackColor = Color.FromArgb(30, 41, 59);
            pnl.Paint += (s, e) =>
            {
                using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Point(0,0), new Point(pnl.Width, 0),
                    Color.FromArgb(59,130,246), Color.FromArgb(139,92,246)))
                    e.Graphics.FillRectangle(b, 0, 0, pnl.Width, 3);
            };
            this.Controls.Add(pnl);

            AddLbl(pnl, "Product Management", 20, 14, 12f, FontStyle.Bold, Color.White);

            AddLbl(pnl, "ID",             20,  52); AddLbl(pnl, "Product Name *", 160, 52);
            AddLbl(pnl, "Category",       400, 52); AddLbl(pnl, "Price (Tk) *",   580, 52);
            AddLbl(pnl, "Quantity *",     730, 52);

            txtId = AddTxt(pnl, 20,  72, 130); txtId.ReadOnly = true; txtId.BackColor = Color.FromArgb(51,65,85);
            txtName = AddTxt(pnl, 160, 72, 230);
            cmbCategory = new ComboBox();
            cmbCategory.Size = new Size(170, 28); cmbCategory.Location = new Point(400, 72);
            cmbCategory.Font = new Font("Segoe UI", 10f);
            cmbCategory.BackColor = Color.FromArgb(15,23,42); cmbCategory.ForeColor = Color.White;
            cmbCategory.FlatStyle = FlatStyle.Flat; cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[]{"Electronics","Clothing","Food","Beverages","Stationery","Medicine","Others"});
            cmbCategory.SelectedIndex = 0;
            pnl.Controls.Add(cmbCategory);
            txtPrice = AddTxt(pnl, 580, 72, 140);
            txtQty   = AddTxt(pnl, 730, 72, 140);

            btnAdd    = AddBtn(pnl, "Add",    Color.FromArgb(16,185,129),  20, 140);
            btnUpdate = AddBtn(pnl, "Update", Color.FromArgb(59,130,246),  105, 140);
            btnDelete = AddBtn(pnl, "Delete", Color.FromArgb(239,68,68),   190, 140);
            btnClear  = AddBtn(pnl, "Clear",  Color.FromArgb(71,85,105),   275, 140);

            btnAdd.Click    += (s, e) => DoAdd();
            btnUpdate.Click += (s, e) => DoUpdate();
            btnDelete.Click += (s, e) => DoDelete();
            btnClear.Click  += (s, e) => Clear();

            // ── Search Row ─────────────────────────────────
            pSearch = new Panel();
            pSearch.Location = new Point(0, 218);
            pSearch.Height = 44;
            pSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pSearch.BackColor = Color.FromArgb(22,33,53);
            this.Controls.Add(pSearch);

            txtSearch = new TextBox();
            txtSearch.Size = new Size(280, 28); txtSearch.Location = new Point(0, 8);
            txtSearch.Font = new Font("Segoe UI", 10f);
            txtSearch.BackColor = Color.FromArgb(30,41,59); txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Text = "Search product...";
            txtSearch.GotFocus  += (s,e) => { if (txtSearch.Text=="Search product...") txtSearch.Text=""; };
            txtSearch.LostFocus += (s,e) => { if (txtSearch.Text=="") txtSearch.Text="Search product..."; };
            pSearch.Controls.Add(txtSearch);

            btnSearch = new Button();
            btnSearch.Text = "Search"; btnSearch.Size = new Size(88, 30);
            btnSearch.Location = new Point(288, 7);
            btnSearch.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.BackColor = Color.FromArgb(59,130,246); btnSearch.ForeColor = Color.White;
            btnSearch.FlatAppearance.BorderSize = 0; btnSearch.Cursor = Cursors.Hand;
            btnSearch.Click += (s, e) => Load(txtSearch.Text == "Search product..." ? "" : txtSearch.Text);
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Load(txtSearch.Text == "Search product..." ? "" : txtSearch.Text); };
            pSearch.Controls.Add(btnSearch);

            // ── Grid — anchored all 4 sides ────────────────
            dgv = new DataGridView();
            dgv.Location = new Point(0, 270);
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            StyleGrid(dgv);
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgv.Rows[e.RowIndex];
                txtId.Text   = r.Cells["id"].Value?.ToString();
                txtName.Text = r.Cells["name"].Value?.ToString();
                txtPrice.Text = r.Cells["price"].Value?.ToString();
                txtQty.Text  = r.Cells["quantity"].Value?.ToString();
                cmbCategory.Text = r.Cells["category"].Value?.ToString();
            };
            this.Controls.Add(dgv);

            // Set initial size so Anchor works from the start
            this.Resize += (s, e) => UpdateLayout();
        }

        private void UpdateLayout()
        {
            pnl.Width    = this.Width;
            pSearch.Width = this.Width;
            dgv.Size = new Size(this.Width, this.Height - 270);
        }

        private void Load(string search = "")
        {
            try { dgv.DataSource = DatabaseHelper.GetProducts(search); }
            catch (Exception ex) { MessageBox.Show("DB Error: " + ex.Message); }
        }

        private void DoAdd()
        {
            if (!Validate2()) return;
            if (DatabaseHelper.AddProduct(txtName.Text, cmbCategory.Text,
                decimal.Parse(txtPrice.Text), int.Parse(txtQty.Text)))
            {
                MessageBox.Show("Product added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clear(); Load();
            }
        }

        private void DoUpdate()
        {
            if (string.IsNullOrEmpty(txtId.Text)) { MessageBox.Show("Select a product first."); return; }
            if (!Validate2()) return;
            DatabaseHelper.UpdateProduct(int.Parse(txtId.Text), txtName.Text,
                cmbCategory.Text, decimal.Parse(txtPrice.Text), int.Parse(txtQty.Text));
            MessageBox.Show("Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Clear(); Load();
        }

        private void DoDelete()
        {
            if (string.IsNullOrEmpty(txtId.Text)) { MessageBox.Show("Select a product first."); return; }
            if (MessageBox.Show("Delete this product?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { DatabaseHelper.DeleteProduct(int.Parse(txtId.Text)); Clear(); Load(); }
        }

        private bool Validate2()
        {
            if (string.IsNullOrEmpty(txtName.Text)) { MessageBox.Show("Product name দিন।"); return false; }
            if (!decimal.TryParse(txtPrice.Text, out _)) { MessageBox.Show("Price সঠিক নয়।"); return false; }
            if (!int.TryParse(txtQty.Text, out _)) { MessageBox.Show("Quantity সঠিক নয়।"); return false; }
            return true;
        }

        private void Clear()
        {
            txtId.Clear(); txtName.Clear(); txtPrice.Clear(); txtQty.Clear();
            cmbCategory.SelectedIndex = 0;
        }

        private void AddLbl(Panel p, string text, int x, int y,
            float size = 8.5f, FontStyle fs = FontStyle.Bold, Color? clr = null)
        {
            var l = new Label();
            l.Text = text; l.Font = new Font("Segoe UI", size, fs);
            l.ForeColor = clr ?? Color.FromArgb(148,163,184);
            l.AutoSize = true; l.Location = new Point(x, y);
            p.Controls.Add(l);
        }

        private TextBox AddTxt(Panel p, int x, int y, int w = 140)
        {
            var t = new TextBox();
            t.Size = new Size(w, 28); t.Location = new Point(x, y);
            t.Font = new Font("Segoe UI", 10f);
            t.BackColor = Color.FromArgb(15,23,42); t.ForeColor = Color.White;
            t.BorderStyle = BorderStyle.FixedSingle;
            p.Controls.Add(t);
            return t;
        }

        private Button AddBtn(Panel p, string text, Color color, int x, int y)
        {
            var b = new Button();
            b.Text = text; b.Size = new Size(80, 32); b.Location = new Point(x, y);
            b.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            b.FlatStyle = FlatStyle.Flat; b.BackColor = color;
            b.ForeColor = Color.White; b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 0;
            p.Controls.Add(b);
            return b;
        }

        private void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Color.FromArgb(30,41,59);
            g.BorderStyle = BorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51,65,85);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.DefaultCellStyle.BackColor = Color.FromArgb(30,41,59);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(226,232,240);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37,99,235);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22,33,53);
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.GridColor = Color.FromArgb(51,65,85);
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.ColumnHeadersHeight = 36;
            g.RowTemplate.Height = 32;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public class BillingForm : UserControl
    {
        private List<CartItem> cart = new List<CartItem>();
        private string employeeName;
        private int lastInvoiceId;

        private TextBox txtSearch, txtQty, txtPaid;
        private DataGridView dgvProducts, dgvCart;
        private Label lblTotal, lblChange, lblInvoiceNo;
        private Button btnSearch, btnAddToCart, btnRemove, btnPay, btnPrint, btnNewBill;
        private Panel pTop, pMid, pnlBottom;
        private Panel pQty, pCBtn;
        private Panel phdr, chdr;

        public BillingForm(string emp)
        {
            this.employeeName = emp;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Dock = DockStyle.Fill;
            Build();
            LoadProducts();
        }

        private void Build()
        {
            // ── TOP BAR ────────────────────────────────────
            pTop = new Panel();
            pTop.Location = new Point(0, 0);
            pTop.Height = 52;
            pTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pTop.BackColor = Color.FromArgb(30, 41, 59);
            this.Controls.Add(pTop);

            lblInvoiceNo = new Label();
            lblInvoiceNo.Text = "Invoice #: NEW  |  " + DateTime.Now.ToString("dd MMM yyyy") + "  |  Staff: " + employeeName;
            lblInvoiceNo.Font = new Font("Segoe UI", 9f);
            lblInvoiceNo.ForeColor = Color.FromArgb(148, 163, 184);
            lblInvoiceNo.AutoSize = true;
            lblInvoiceNo.Location = new Point(12, 18);
            pTop.Controls.Add(lblInvoiceNo);

            txtSearch = new TextBox();
            txtSearch.Size = new Size(250, 28);
            txtSearch.Location = new Point(530, 13);
            txtSearch.Font = new Font("Segoe UI", 10f);
            txtSearch.BackColor = Color.FromArgb(15, 23, 42);
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Text = "Search product...";
            txtSearch.GotFocus  += (s, e) => { if (txtSearch.Text == "Search product...") txtSearch.Text = ""; };
            txtSearch.LostFocus += (s, e) => { if (txtSearch.Text == "") txtSearch.Text = "Search product..."; };
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadProducts(txtSearch.Text == "Search product..." ? "" : txtSearch.Text); };
            pTop.Controls.Add(txtSearch);

            btnSearch = MakeBtn("Search", Color.FromArgb(59, 130, 246), 789, 11, 80);
            btnSearch.Click += (s, e) => LoadProducts(txtSearch.Text == "Search product..." ? "" : txtSearch.Text);
            pTop.Controls.Add(btnSearch);

            // ── MIDDLE AREA ────────────────────────────────
            pMid = new Panel();
            pMid.Location = new Point(0, 60);
            pMid.BackColor = Color.FromArgb(15, 23, 42);
            this.Controls.Add(pMid);

            // Products header
            phdr = new Panel(); phdr.Location = new Point(0, 0); phdr.Height = 34;
            phdr.BackColor = Color.FromArgb(51, 65, 85); pMid.Controls.Add(phdr);
            AddLbl(phdr, "📦  Available Products", 10, 9, 9.5f, FontStyle.Bold, Color.White);

            dgvProducts = MakeGrid(); dgvProducts.Location = new Point(0, 34);
            pMid.Controls.Add(dgvProducts);

            // Qty + Add
            pQty = new Panel(); pQty.Height = 44;
            pQty.BackColor = Color.FromArgb(22, 33, 53); pMid.Controls.Add(pQty);
            AddLbl(pQty, "Qty:", 10, 12, 9.5f, FontStyle.Bold, Color.White);

            txtQty = new TextBox(); txtQty.Size = new Size(70, 28); txtQty.Location = new Point(50, 8);
            txtQty.Font = new Font("Segoe UI", 11f);
            txtQty.BackColor = Color.FromArgb(15, 23, 42); txtQty.ForeColor = Color.White;
            txtQty.BorderStyle = BorderStyle.FixedSingle; txtQty.Text = "1";
            pQty.Controls.Add(txtQty);

            btnAddToCart = MakeBtn("➕ Add to Cart", Color.FromArgb(16, 185, 129), 130, 6, 145);
            btnAddToCart.Click += BtnAdd_Click;
            pQty.Controls.Add(btnAddToCart);

            // Cart header
            chdr = new Panel(); chdr.Location = new Point(0, 0); chdr.Height = 34;
            chdr.BackColor = Color.FromArgb(51, 65, 85); pMid.Controls.Add(chdr);
            AddLbl(chdr, "🛒  Shopping Cart", 10, 9, 9.5f, FontStyle.Bold, Color.White);

            dgvCart = MakeGrid();
            dgvCart.Location = new Point(0, 34);
            pMid.Controls.Add(dgvCart);
            dgvCart.Columns.Add("Product",  "Product");
            dgvCart.Columns.Add("Qty",      "Qty");
            dgvCart.Columns.Add("Price",    "Price (Tk)");
            dgvCart.Columns.Add("Subtotal", "Subtotal (Tk)");
            dgvCart.Columns["Qty"].FillWeight = 20;

            // Cart buttons
            pCBtn = new Panel(); pCBtn.Height = 44;
            pCBtn.BackColor = Color.FromArgb(22, 33, 53); pMid.Controls.Add(pCBtn);

            btnRemove = MakeBtn("🗑 Remove", Color.FromArgb(239, 68, 68), 10, 6, 115);
            btnRemove.Click += (s, e) =>
            {
                if (dgvCart.CurrentRow == null) return;
                int idx = dgvCart.CurrentRow.Index;
                if (idx < cart.Count) { cart.RemoveAt(idx); RefreshCart(); }
            };
            pCBtn.Controls.Add(btnRemove);

            var btnClearCart = MakeBtn("Clear All", Color.FromArgb(71, 85, 105), 135, 6, 100);
            btnClearCart.Click += (s, e) => { cart.Clear(); RefreshCart(); };
            pCBtn.Controls.Add(btnClearCart);

            // ── BOTTOM PAYMENT PANEL ───────────────────────
            pnlBottom = new Panel();
            pnlBottom.Height = 130;
            pnlBottom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBottom.BackColor = Color.FromArgb(30, 41, 59);
            this.Controls.Add(pnlBottom);

            AddLbl(pnlBottom, "TOTAL:", 14, 20, 10f, FontStyle.Bold, Color.FromArgb(148, 163, 184));

            lblTotal = new Label(); lblTotal.Text = "Tk 0.00";
            lblTotal.Font = new Font("Segoe UI", 24f, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(16, 185, 129);
            lblTotal.AutoSize = true; lblTotal.Location = new Point(90, 12);
            pnlBottom.Controls.Add(lblTotal);

            AddLbl(pnlBottom, "Cash Paid:", 310, 22, 9.5f, FontStyle.Bold, Color.FromArgb(148, 163, 184));

            txtPaid = new TextBox(); txtPaid.Size = new Size(120, 30); txtPaid.Location = new Point(400, 18);
            txtPaid.Font = new Font("Segoe UI", 11f);
            txtPaid.BackColor = Color.FromArgb(15, 23, 42); txtPaid.ForeColor = Color.White;
            txtPaid.BorderStyle = BorderStyle.FixedSingle; txtPaid.Text = "0";
            txtPaid.TextChanged += (s, e) => CalcChange();
            pnlBottom.Controls.Add(txtPaid);

            AddLbl(pnlBottom, "Change:", 540, 22, 9.5f, FontStyle.Bold, Color.FromArgb(148, 163, 184));

            lblChange = new Label(); lblChange.Text = "Tk 0.00";
            lblChange.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(251, 191, 36);
            lblChange.AutoSize = true; lblChange.Location = new Point(618, 18);
            pnlBottom.Controls.Add(lblChange);

            btnPay = new Button(); btnPay.Text = "✅ PAY & GENERATE BILL";
            btnPay.Size = new Size(220, 46); btnPay.Location = new Point(14, 70);
            btnPay.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.BackColor = Color.FromArgb(59, 130, 246); btnPay.ForeColor = Color.White;
            btnPay.Cursor = Cursors.Hand; btnPay.FlatAppearance.BorderSize = 0;
            btnPay.Click += BtnPay_Click;
            pnlBottom.Controls.Add(btnPay);

            btnPrint = new Button(); btnPrint.Text = "🖨 Print Receipt";
            btnPrint.Size = new Size(155, 46); btnPrint.Location = new Point(244, 70);
            btnPrint.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.BackColor = Color.FromArgb(139, 92, 246); btnPrint.ForeColor = Color.White;
            btnPrint.Cursor = Cursors.Hand; btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Enabled = false;
            btnPrint.Click += BtnPrint_Click;
            pnlBottom.Controls.Add(btnPrint);

            btnNewBill = new Button(); btnNewBill.Text = "🆕 New Bill";
            btnNewBill.Size = new Size(120, 46); btnNewBill.Location = new Point(410, 70);
            btnNewBill.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnNewBill.FlatStyle = FlatStyle.Flat;
            btnNewBill.BackColor = Color.FromArgb(22, 33, 53); btnNewBill.ForeColor = Color.White;
            btnNewBill.Cursor = Cursors.Hand; btnNewBill.FlatAppearance.BorderSize = 0;
            btnNewBill.Click += (s, e) => NewBill();
            pnlBottom.Controls.Add(btnNewBill);

            // Resize: recompute everything
            this.Resize += (s, e) => UpdateLayout();
        }

        private void UpdateLayout()
        {
            int w = this.Width;
            int half = (w - 10) / 2;

            pTop.Width = w;

            // Bottom panel sits at the very bottom
            pnlBottom.SetBounds(0, this.Height - 130, w, 130);

            // Middle fills the space between top bar and bottom panel
            int midTop = 60;
            int midH = this.Height - 130 - midTop - 8;
            if (midH < 100) midH = 100;
            int gridH = midH - 34 - 44; // minus header row and qty row
            if (gridH < 60) gridH = 60;

            pMid.SetBounds(0, midTop, w - 4, midH);

            // Left half: products header + grid + qty row
            phdr.SetBounds(0, 0, half, 34);
            dgvProducts.SetBounds(0, 34, half, gridH);
            pQty.SetBounds(0, 34 + gridH, half, 44);

            // Right half: cart header + cart grid + cart buttons
            chdr.SetBounds(half + 4, 0, half, 34);
            dgvCart.SetBounds(half + 4, 34, half, gridH);
            pCBtn.SetBounds(half + 4, 34 + gridH, half, 44);
        }

        private void LoadProducts(string search = "")
        {
            try { dgvProducts.DataSource = DatabaseHelper.GetProducts(search); }
            catch (Exception ex) { MessageBox.Show("DB Error: " + ex.Message); }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) { MessageBox.Show("Product select করুন।"); return; }
            if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0)
            { MessageBox.Show("Quantity সঠিক নয়।"); return; }

            var row = dgvProducts.CurrentRow;
            int id     = Convert.ToInt32(row.Cells["id"].Value);
            string nm  = row.Cells["name"].Value?.ToString();
            decimal pr = Convert.ToDecimal(row.Cells["price"].Value);
            int stock  = Convert.ToInt32(row.Cells["quantity"].Value);

            if (qty > stock) { MessageBox.Show("Stock এ মাত্র " + stock + " টি আছে।"); return; }

            var existing = cart.Find(c => c.ProductId == id);
            if (existing != null) existing.Qty += qty;
            else cart.Add(new CartItem { ProductId = id, Name = nm, Price = pr, Qty = qty });

            RefreshCart();
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            decimal total = 0;
            foreach (var item in cart)
            {
                decimal sub = item.Price * item.Qty;
                total += sub;
                dgvCart.Rows.Add(item.Name, item.Qty, item.Price.ToString("N2"), sub.ToString("N2"));
            }
            lblTotal.Text = "Tk " + total.ToString("N2");
            CalcChange();
        }

        private void CalcChange()
        {
            decimal total = GetTotal();
            if (decimal.TryParse(txtPaid.Text, out decimal paid))
            {
                decimal ch = paid - total;
                lblChange.Text = "Tk " + ch.ToString("N2");
                lblChange.ForeColor = ch >= 0
                    ? Color.FromArgb(16, 185, 129)
                    : Color.FromArgb(239, 68, 68);
            }
        }

        private decimal GetTotal()
        {
            decimal t = 0;
            foreach (var i in cart) t += i.Price * i.Qty;
            return t;
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0) { MessageBox.Show("Cart empty!"); return; }
            decimal total = GetTotal();
            if (!decimal.TryParse(txtPaid.Text, out decimal paid) || paid < total)
            { MessageBox.Show("Cash amount কম।"); return; }

            decimal change = paid - total;
            try
            {
                lastInvoiceId = DatabaseHelper.CreateInvoice(employeeName, total, paid, change);
                foreach (var item in cart)
                    DatabaseHelper.AddInvoiceItem(lastInvoiceId, item.ProductId, item.Name, item.Qty, item.Price);

                lblInvoiceNo.Text = "Invoice #: " + lastInvoiceId + "  |  " + DateTime.Now.ToString("dd MMM yyyy") + "  |  Staff: " + employeeName;
                btnPrint.Enabled = true;
                MessageBox.Show("✅ Bill তৈরি হয়েছে!\nInvoice #: " + lastInvoiceId + "\nChange: Tk " + change.ToString("N2"),
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            var pd = new PrintDocument();
            pd.PrintPage += (s, ev) => DoPrint(ev.Graphics);
            var ppd = new PrintPreviewDialog();
            ppd.Document = pd; ppd.WindowState = FormWindowState.Maximized;
            ppd.ShowDialog();
        }

        private void DoPrint(Graphics g)
        {
            var bf = new Font("Courier New", 11f, FontStyle.Bold);
            var nf = new Font("Courier New", 10f);
            var sf = new Font("Courier New", 9f);
            int y = 30, x = 30;

            g.DrawString("================================", nf, Brushes.Black, x, y); y += 18;
            g.DrawString("       RETAILPRO SYSTEM         ", bf, Brushes.Black, x, y); y += 20;
            g.DrawString("================================", nf, Brushes.Black, x, y); y += 18;
            g.DrawString("Invoice #: " + lastInvoiceId,    nf, Brushes.Black, x, y); y += 18;
            g.DrawString("Date: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt"), nf, Brushes.Black, x, y); y += 18;
            g.DrawString("Staff: " + employeeName,         nf, Brushes.Black, x, y); y += 18;
            g.DrawString("--------------------------------", nf, Brushes.Black, x, y); y += 18;
            g.DrawString("Item             Qty  Price  Total", sf, Brushes.Black, x, y); y += 16;
            g.DrawString("--------------------------------", nf, Brushes.Black, x, y); y += 18;

            decimal grand = 0;
            foreach (var item in cart)
            {
                decimal sub = item.Price * item.Qty;
                grand += sub;
                string nm = item.Name.Length > 15 ? item.Name.Substring(0, 15) : item.Name.PadRight(15);
                string line = nm + " " + item.Qty.ToString().PadLeft(3) + " " +
                              item.Price.ToString("N0").PadLeft(6) + " " + sub.ToString("N0").PadLeft(6);
                g.DrawString(line, sf, Brushes.Black, x, y); y += 16;
            }

            g.DrawString("================================", nf, Brushes.Black, x, y); y += 18;
            g.DrawString("TOTAL:              Tk " + grand.ToString("N2").PadLeft(8), bf, Brushes.Black, x, y); y += 20;

            if (decimal.TryParse(txtPaid.Text, out decimal paid))
            {
                g.DrawString("PAID:               Tk " + paid.ToString("N2").PadLeft(8),   nf, Brushes.Black, x, y); y += 18;
                g.DrawString("CHANGE:             Tk " + (paid-grand).ToString("N2").PadLeft(8), nf, Brushes.Black, x, y); y += 18;
            }

            g.DrawString("================================", nf, Brushes.Black, x, y); y += 18;
            g.DrawString("    Thank you! Come again!      ", nf, Brushes.Black, x, y);

            bf.Dispose(); nf.Dispose(); sf.Dispose();
        }

        private void NewBill()
        {
            cart.Clear(); RefreshCart();
            txtPaid.Text = "0"; btnPrint.Enabled = false;
            lblInvoiceNo.Text = "Invoice #: NEW  |  " + DateTime.Now.ToString("dd MMM yyyy") + "  |  Staff: " + employeeName;
        }

        private DataGridView MakeGrid()
        {
            var g = new DataGridView();
            g.BackgroundColor = Color.FromArgb(30, 41, 59);
            g.BorderStyle = BorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.DefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 53);
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.GridColor = Color.FromArgb(51, 65, 85);
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.ColumnHeadersHeight = 34;
            g.RowTemplate.Height = 30;
            return g;
        }

        private Button MakeBtn(string text, Color color, int x, int y, int w = 100)
        {
            var b = new Button(); b.Text = text; b.Size = new Size(w, 30); b.Location = new Point(x, y);
            b.Font = new Font("Segoe UI", 9f, FontStyle.Bold); b.FlatStyle = FlatStyle.Flat;
            b.BackColor = color; b.ForeColor = Color.White; b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void AddLbl(Panel p, string text, int x, int y,
            float size = 9f, FontStyle fs = FontStyle.Regular, Color? clr = null)
        {
            var l = new Label(); l.Text = text;
            l.Font = new Font("Segoe UI", size, fs);
            l.ForeColor = clr ?? Color.White;
            l.AutoSize = true; l.Location = new Point(x, y);
            p.Controls.Add(l);
        }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name   { get; set; }
        public decimal Price { get; set; }
        public int Qty       { get; set; }
    }
}

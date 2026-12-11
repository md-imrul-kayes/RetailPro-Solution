using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public class AdminDashboard : Form
    {
        private Panel panelSidebar, panelHeader, panelContent;
        private Button btnActive;
        private Button btnDashboard, btnProducts, btnEmployees, btnSales, btnLogout;
        private string currentUser;

        public AdminDashboard(string username)
        {
            currentUser = username;
            InitializeComponents();
            SetActive(btnDashboard);
            LoadHome();
        }

        private void InitializeComponents()
        {
            this.Text = "Admin Dashboard — RetailPro";
            this.Size = new Size(1200, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 650);
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Font = new Font("Segoe UI", 9f);

            // ── CONTENT first (Dock=Fill must be added before Dock=Left/Top) ─
            panelContent = new Panel();
            panelContent.Dock = DockStyle.Fill;
            panelContent.BackColor = Color.FromArgb(15, 23, 42);
            panelContent.Padding = new Padding(15);
            this.Controls.Add(panelContent);

            // ── SIDEBAR second ────────────────────────────────────────────────
            panelSidebar = new Panel();
            panelSidebar.Width = 220;
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.BackColor = Color.FromArgb(15, 23, 42);
            this.Controls.Add(panelSidebar);

            var pnlLogo = new Panel();
            pnlLogo.Size = new Size(220, 70);
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.BackColor = Color.FromArgb(30, 41, 59);
            panelSidebar.Controls.Add(pnlLogo);

            var lblLogo = new Label();
            lblLogo.Text = "🛒 RetailPro";
            lblLogo.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(22, 20);
            pnlLogo.Controls.Add(lblLogo);

            var pnlUser = new Panel();
            pnlUser.Size = new Size(220, 70);
            pnlUser.Location = new Point(0, 75);
            pnlUser.BackColor = Color.FromArgb(22, 33, 53);
            panelSidebar.Controls.Add(pnlUser);

            var lblRole = new Label();
            lblRole.Text = "👑 ADMIN";
            lblRole.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            lblRole.ForeColor = Color.FromArgb(251, 191, 36);
            lblRole.AutoSize = true;
            lblRole.Location = new Point(20, 12);
            pnlUser.Controls.Add(lblRole);

            var lblName = new Label();
            lblName.Text = currentUser;
            lblName.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 30);
            pnlUser.Controls.Add(lblName);

            int y = 170;
            btnDashboard = MakeNavBtn("🏠   Dashboard", y); y += 55;
            btnProducts   = MakeNavBtn("📦   Products",  y); y += 55;
            btnEmployees  = MakeNavBtn("👥   Employees", y); y += 55;
            btnSales      = MakeNavBtn("📈   Sales Report", y);
            panelSidebar.Controls.AddRange(new Control[] { btnDashboard, btnProducts, btnEmployees, btnSales });

            btnDashboard.Click += (s, e) => { SetActive(btnDashboard); LoadHome(); };
            btnProducts.Click  += (s, e) => { SetActive(btnProducts);  LoadCtrl(new ProductForm()); };
            btnEmployees.Click += (s, e) => { SetActive(btnEmployees); LoadCtrl(new EmployeeForm()); };
            btnSales.Click     += (s, e) => { SetActive(btnSales);     LoadCtrl(new SalesReportForm()); };

            btnLogout = new Button();
            btnLogout.Text = "⬅   Logout";
            btnLogout.Size = new Size(200, 45);
            btnLogout.Location = new Point(10, 600);
            btnLogout.Font = new Font("Segoe UI", 10f);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.BackColor = Color.FromArgb(30, 41, 59);
            btnLogout.ForeColor = Color.FromArgb(248, 113, 113);
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Padding = new Padding(20, 0, 0, 0);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Click += (s, e) => { this.Hide(); new LoginForm().Show(); };
            panelSidebar.Controls.Add(btnLogout);

            // ── HEADER last (Dock=Top reserves top space from remaining area) ─
            panelHeader = new Panel();
            panelHeader.Height = 60;
            panelHeader.Dock = DockStyle.Top;
            panelHeader.BackColor = Color.FromArgb(30, 41, 59);
            this.Controls.Add(panelHeader);

            var lblTitle = new Label();
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Dashboard";
            lblTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 18);
            panelHeader.Controls.Add(lblTitle);

            var lblClock = new Label();
            lblClock.Name = "lblClock";
            lblClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  |  hh:mm tt");
            lblClock.Font = new Font("Segoe UI", 9f);
            lblClock.ForeColor = Color.FromArgb(148, 163, 184);
            lblClock.AutoSize = true;
            lblClock.Location = new Point(850, 22);
            panelHeader.Controls.Add(lblClock);

            panelHeader.Resize += (s, e) =>
                lblClock.Location = new Point(panelHeader.Width - lblClock.Width - 20, 22);

            var timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  |  hh:mm tt");
                lblClock.Location = new Point(panelHeader.Width - lblClock.Width - 20, 22);
            };
            timer.Start();
        }

        private Button MakeNavBtn(string text, int y)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Size = new Size(200, 48);
            btn.Location = new Point(10, y);
            btn.Font = new Font("Segoe UI", 10f);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.FromArgb(148, 163, 184);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => { if (btn != btnActive) btn.BackColor = Color.FromArgb(30, 41, 59); };
            btn.MouseLeave += (s, e) => { if (btn != btnActive) btn.BackColor = Color.Transparent; };
            return btn;
        }

        private void SetActive(Button btn)
        {
            if (btnActive != null)
            {
                btnActive.BackColor = Color.Transparent;
                btnActive.ForeColor = Color.FromArgb(148, 163, 184);
            }
            btnActive = btn;
            btn.BackColor = Color.FromArgb(37, 99, 235);
            btn.ForeColor = Color.White;

            var lbl = panelHeader.Controls["lblTitle"] as Label;
            if (lbl != null)
                lbl.Text = btn.Text.Replace("🏠   ","").Replace("📦   ","")
                               .Replace("👥   ","").Replace("📈   ","").Trim();
        }

        private void LoadHome()
        {
            panelContent.Controls.Clear();
            var home = new AdminHomePanel();
            home.Dock = DockStyle.Fill;
            panelContent.Controls.Add(home);
        }

        private void LoadCtrl(UserControl uc)
        {
            panelContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
        }
    }
}

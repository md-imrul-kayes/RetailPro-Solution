using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public class LoginForm : Form
    {
        private Panel panelLeft;
        private Panel panelCard;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private CheckBox chkShowPass;

        public LoginForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "RetailPro — Login";
            this.Size = new Size(860, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Font = new Font("Segoe UI", 9f);

            // ── LEFT PANEL (Branding) ─────────────────────────────
            panelLeft = new Panel();
            panelLeft.Size = new Size(360, 520);
            panelLeft.Location = new Point(0, 0);
            panelLeft.BackColor = Color.FromArgb(30, 41, 59);
            panelLeft.Paint += PanelLeft_Paint;
            this.Controls.Add(panelLeft);

            var lblIcon = new Label();
            lblIcon.Text = "🛒";
            lblIcon.Font = new Font("Segoe UI Emoji", 46f);
            lblIcon.ForeColor = Color.White;
            lblIcon.AutoSize = true;
            lblIcon.Location = new Point(130, 130);
            panelLeft.Controls.Add(lblIcon);

            var lblAppName = new Label();
            lblAppName.Text = "RetailPro";
            lblAppName.Font = new Font("Segoe UI", 26f, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.AutoSize = true;
            lblAppName.Location = new Point(95, 210);
            panelLeft.Controls.Add(lblAppName);

            var lblSub = new Label();
            lblSub.Text = "Billing & Inventory\nManagement System";
            lblSub.Font = new Font("Segoe UI", 10f);
            lblSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblSub.AutoSize = true;
            lblSub.TextAlign = ContentAlignment.MiddleCenter;
            lblSub.Location = new Point(75, 265);
            panelLeft.Controls.Add(lblSub);

            var lblVer = new Label();
            lblVer.Text = "v1.0  |  © 2024 RetailPro";
            lblVer.Font = new Font("Segoe UI", 8f);
            lblVer.ForeColor = Color.FromArgb(100, 116, 139);
            lblVer.AutoSize = true;
            lblVer.Location = new Point(90, 460);
            panelLeft.Controls.Add(lblVer);

            // ── RIGHT: Card ───────────────────────────────────────
            panelCard = new Panel();
            panelCard.Size = new Size(360, 320);
            panelCard.Location = new Point(400, 100);
            panelCard.BackColor = Color.FromArgb(30, 41, 59);
            panelCard.Paint += PanelCard_Paint;
            this.Controls.Add(panelCard);

            var lblWelcome = new Label();
            lblWelcome.Text = "Welcome Back";
            lblWelcome.Font = new Font("Segoe UI", 17f, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(90, 28);
            panelCard.Controls.Add(lblWelcome);

            var lblSignIn = new Label();
            lblSignIn.Text = "Sign in to your account";
            lblSignIn.Font = new Font("Segoe UI", 9f);
            lblSignIn.ForeColor = Color.FromArgb(148, 163, 184);
            lblSignIn.AutoSize = true;
            lblSignIn.Location = new Point(103, 58);
            panelCard.Controls.Add(lblSignIn);

            // Username
            var lblU = new Label();
            lblU.Text = "Username";
            lblU.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblU.ForeColor = Color.FromArgb(148, 163, 184);
            lblU.AutoSize = true;
            lblU.Location = new Point(30, 100);
            panelCard.Controls.Add(lblU);

            txtUsername = new TextBox();
            txtUsername.Size = new Size(300, 30);
            txtUsername.Location = new Point(30, 120);
            txtUsername.Font = new Font("Segoe UI", 10f);
            txtUsername.BackColor = Color.FromArgb(15, 23, 42);
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Controls.Add(txtUsername);

            // Password
            var lblP = new Label();
            lblP.Text = "Password";
            lblP.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblP.ForeColor = Color.FromArgb(148, 163, 184);
            lblP.AutoSize = true;
            lblP.Location = new Point(30, 165);
            panelCard.Controls.Add(lblP);

            txtPassword = new TextBox();
            txtPassword.Size = new Size(300, 30);
            txtPassword.Location = new Point(30, 185);
            txtPassword.Font = new Font("Segoe UI", 10f);
            txtPassword.BackColor = Color.FromArgb(15, 23, 42);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '●';
            panelCard.Controls.Add(txtPassword);

            chkShowPass = new CheckBox();
            chkShowPass.Text = "Show Password";
            chkShowPass.Font = new Font("Segoe UI", 8.5f);
            chkShowPass.ForeColor = Color.FromArgb(148, 163, 184);
            chkShowPass.AutoSize = true;
            chkShowPass.Location = new Point(30, 222);
            chkShowPass.CheckedChanged += (s, e) =>
                txtPassword.PasswordChar = chkShowPass.Checked ? '\0' : '●';
            panelCard.Controls.Add(chkShowPass);

            // Login Button
            btnLogin = new Button();
            btnLogin.Text = "LOGIN";
            btnLogin.Size = new Size(300, 44);
            btnLogin.Location = new Point(30, 255);
            btnLogin.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.BackColor = Color.FromArgb(59, 130, 246);
            btnLogin.ForeColor = Color.White;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(59, 130, 246);
            panelCard.Controls.Add(btnLogin);

            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };
        }

        private void PanelLeft_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var b = new SolidBrush(Color.FromArgb(20, 59, 130, 246)))
            {
                e.Graphics.FillEllipse(b, -80, -80, 240, 240);
                e.Graphics.FillEllipse(b, 190, 370, 200, 200);
            }
        }

        private void PanelCard_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Color.FromArgb(51, 65, 85), 1))
                e.Graphics.DrawRectangle(pen, 0, 0, panelCard.Width - 1, panelCard.Height - 1);
            using (var b = new LinearGradientBrush(
                new Point(0, 0), new Point(panelCard.Width, 0),
                Color.FromArgb(59, 130, 246), Color.FromArgb(139, 92, 246)))
                e.Graphics.FillRectangle(b, 0, 0, panelCard.Width, 3);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Username এবং Password দিন।", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = DatabaseHelper.ValidateLogin(user, pass);

            if (role == "Admin")
            {
                this.Hide();
                new AdminDashboard(user).Show();
            }
            else if (role == "Employee")
            {
                this.Hide();
                new EmployeeDashboard(user).Show();
            }
            else
            {
                MessageBox.Show("Username বা Password ভুল!", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}

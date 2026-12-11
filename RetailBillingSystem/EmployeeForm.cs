using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public class EmployeeForm : UserControl
    {
        private TextBox txtId, txtName, txtUsername, txtPassword;
        private ComboBox cmbRole;
        private CheckBox chkActive;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgv;
        private Panel pnlForm;

        public EmployeeForm()
        {
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Dock = DockStyle.Fill;
            Build();
            LoadData();
        }

        private void Build()
        {
            // ── Top Input Panel ────────────────────────────
            pnlForm = new Panel();
            pnlForm.Location = new Point(0, 0);
            pnlForm.Height = 235;
            pnlForm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlForm.BackColor = Color.FromArgb(30, 41, 59);
            pnlForm.Paint += (s, e) =>
            {
                using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Point(0, 0), new Point(pnlForm.Width, 0),
                    Color.FromArgb(16, 185, 129), Color.FromArgb(59, 130, 246)))
                    e.Graphics.FillRectangle(b, 0, 0, pnlForm.Width, 3);
            };
            this.Controls.Add(pnlForm);

            MkLbl(pnlForm, "Employee / User Management", 20, 14, 12f, FontStyle.Bold, Color.White);

            MkLbl(pnlForm, "ID",           20,  52);
            MkLbl(pnlForm, "Full Name *",  155, 52);
            MkLbl(pnlForm, "Username *",   385, 52);
            MkLbl(pnlForm, "Password *",   590, 52);

            txtId = MkTxt(pnlForm, 20, 72, 125);
            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(51, 65, 85);

            txtName     = MkTxt(pnlForm, 155, 72, 220);
            txtUsername = MkTxt(pnlForm, 385, 72, 195);
            txtPassword = MkTxt(pnlForm, 590, 72, 195);
            txtPassword.PasswordChar = '●';

            MkLbl(pnlForm, "Role", 20, 128);
            cmbRole = new ComboBox();
            cmbRole.Size = new Size(130, 28);
            cmbRole.Location = new Point(20, 150);
            cmbRole.Font = new Font("Segoe UI", 10f);
            cmbRole.BackColor = Color.FromArgb(15, 23, 42);
            cmbRole.ForeColor = Color.White;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "Employee", "Admin" });
            cmbRole.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbRole);

            chkActive = new CheckBox();
            chkActive.Text = "Active Account";
            chkActive.Font = new Font("Segoe UI", 9f);
            chkActive.ForeColor = Color.FromArgb(148, 163, 184);
            chkActive.AutoSize = true;
            chkActive.Location = new Point(165, 154);
            chkActive.Checked = true;
            pnlForm.Controls.Add(chkActive);

            btnAdd    = MkBtn(pnlForm, "Add",    Color.FromArgb(16, 185, 129), 360, 150);
            btnUpdate = MkBtn(pnlForm, "Update", Color.FromArgb(59, 130, 246), 447, 150);
            btnDelete = MkBtn(pnlForm, "Delete", Color.FromArgb(239, 68,  68), 534, 150);
            btnClear  = MkBtn(pnlForm, "Clear",  Color.FromArgb(71, 85, 105),  621, 150);

            btnAdd.Click    += (s, e) => DoAdd();
            btnUpdate.Click += (s, e) => DoUpdate();
            btnDelete.Click += (s, e) => DoDelete();
            btnClear.Click  += (s, e) => ClearForm();

            MkLbl(pnlForm,
                "⚠  Password is stored as MD5 hash. Minimum 6 characters recommended.",
                20, 198, 8f, FontStyle.Regular, Color.FromArgb(251, 191, 36));

            // ── DataGridView — anchored all 4 sides ────────
            dgv = new DataGridView();
            dgv.Location = new Point(0, 243);
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right;
            StyleGrid(dgv);
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgv.Rows[e.RowIndex];
                txtId.Text       = r.Cells["id"].Value?.ToString();
                txtName.Text     = r.Cells["name"].Value?.ToString();
                txtUsername.Text = r.Cells["username"].Value?.ToString();
                cmbRole.Text     = r.Cells["role"].Value?.ToString();
                chkActive.Checked = r.Cells["is_active"].Value?.ToString() == "True";
                txtPassword.Clear();
            };
            this.Controls.Add(dgv);

            this.Resize += (s, e) =>
            {
                pnlForm.Width = this.Width;
                dgv.Size = new Size(this.Width, this.Height - 243);
            };
        }

        private void LoadData()
        {
            try { dgv.DataSource = DatabaseHelper.GetEmployees(); }
            catch (Exception ex) { MessageBox.Show("DB Error: " + ex.Message); }
        }

        private void DoAdd()
        {
            if (!Validate()) return;
            try
            {
                if (DatabaseHelper.AddEmployee(txtName.Text, txtUsername.Text,
                    txtPassword.Text, cmbRole.Text))
                {
                    MessageBox.Show("Employee added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void DoUpdate()
        {
            if (string.IsNullOrEmpty(txtId.Text))
            { MessageBox.Show("Please select an employee first."); return; }

            try
            {
                DatabaseHelper.UpdateEmployee(int.Parse(txtId.Text),
                    txtName.Text, txtUsername.Text, cmbRole.Text, chkActive.Checked);
                MessageBox.Show("Employee updated!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void DoDelete()
        {
            if (string.IsNullOrEmpty(txtId.Text))
            { MessageBox.Show("Please select an employee first."); return; }

            if (MessageBox.Show("Delete this employee account?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteEmployee(int.Parse(txtId.Text));
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private bool Validate()
        {
            if (string.IsNullOrEmpty(txtName.Text))
            { MessageBox.Show("Full name দিন।", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrEmpty(txtUsername.Text))
            { MessageBox.Show("Username দিন।", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrEmpty(txtPassword.Text))
            { MessageBox.Show("Password দিন।", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void ClearForm()
        {
            txtId.Clear();
            txtName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 0;
            chkActive.Checked = true;
        }

        private void MkLbl(Panel p, string text, int x, int y,
            float size = 8.5f, FontStyle fs = FontStyle.Bold, Color? clr = null)
        {
            var l = new Label();
            l.Text = text;
            l.Font = new Font("Segoe UI", size, fs);
            l.ForeColor = clr ?? Color.FromArgb(148, 163, 184);
            l.AutoSize = true;
            l.Location = new Point(x, y);
            p.Controls.Add(l);
        }

        private TextBox MkTxt(Panel p, int x, int y, int w = 140)
        {
            var t = new TextBox();
            t.Size = new Size(w, 28);
            t.Location = new Point(x, y);
            t.Font = new Font("Segoe UI", 10f);
            t.BackColor = Color.FromArgb(15, 23, 42);
            t.ForeColor = Color.White;
            t.BorderStyle = BorderStyle.FixedSingle;
            p.Controls.Add(t);
            return t;
        }

        private Button MkBtn(Panel p, string text, Color color, int x, int y)
        {
            var b = new Button();
            b.Text = text;
            b.Size = new Size(82, 32);
            b.Location = new Point(x, y);
            b.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 0;
            p.Controls.Add(b);
            return b;
        }

        private void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Color.FromArgb(30, 41, 59);
            g.BorderStyle = BorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.DefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 33, 53);
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.GridColor = Color.FromArgb(51, 65, 85);
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.ColumnHeadersHeight = 36;
            g.RowTemplate.Height = 32;
        }
    }
}

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public class SalesReportForm : UserControl
    {
        private DateTimePicker dtpFrom, dtpTo;
        private Label lblTotalSales, lblTotalRevenue;
        private DataGridView dgv;
        private DataTable reportData;
        private Panel pFilter, pSum;

        public SalesReportForm()
        {
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.Dock = DockStyle.Fill;
            Build();
            DoLoad();
        }

        private void Build()
        {
            // ── Filter Panel ───────────────────────────────
            pFilter = new Panel();
            pFilter.Location = new Point(0, 0);
            pFilter.Height = 68;
            pFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pFilter.BackColor = Color.FromArgb(30, 41, 59);
            pFilter.Paint += (s, e) =>
            {
                using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Point(0, 0), new Point(pFilter.Width, 0),
                    Color.FromArgb(245, 158, 11), Color.FromArgb(239, 68, 68)))
                    e.Graphics.FillRectangle(b, 0, 0, pFilter.Width, 3);
            };
            this.Controls.Add(pFilter);

            MkLbl(pFilter, "From Date:", 18, 24);
            dtpFrom = new DateTimePicker();
            dtpFrom.Size = new Size(155, 28);
            dtpFrom.Location = new Point(100, 20);
            dtpFrom.Font = new Font("Segoe UI", 9.5f);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            pFilter.Controls.Add(dtpFrom);

            MkLbl(pFilter, "To Date:", 272, 24);
            dtpTo = new DateTimePicker();
            dtpTo.Size = new Size(155, 28);
            dtpTo.Location = new Point(342, 20);
            dtpTo.Font = new Font("Segoe UI", 9.5f);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Value = DateTime.Today;
            pFilter.Controls.Add(dtpTo);

            var btnLoad = MkBtn(pFilter, "📊 Load Report", Color.FromArgb(245, 158, 11), 515, 18, 140);
            btnLoad.Click += (s, e) => DoLoad();

            var btnCsv = MkBtn(pFilter, "📥 Export CSV", Color.FromArgb(16, 185, 129), 665, 18, 135);
            btnCsv.Click += (s, e) => ExportCsv();

            // ── Summary Row ────────────────────────────────
            pSum = new Panel();
            pSum.Location = new Point(0, 76);
            pSum.Height = 44;
            pSum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pSum.BackColor = Color.FromArgb(22, 33, 53);
            this.Controls.Add(pSum);

            lblTotalSales = new Label();
            lblTotalSales.Text = "Total Sales: 0";
            lblTotalSales.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblTotalSales.ForeColor = Color.FromArgb(59, 130, 246);
            lblTotalSales.AutoSize = true;
            lblTotalSales.Location = new Point(18, 13);
            pSum.Controls.Add(lblTotalSales);

            lblTotalRevenue = new Label();
            lblTotalRevenue.Text = "Total Revenue: Tk 0.00";
            lblTotalRevenue.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.FromArgb(16, 185, 129);
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Location = new Point(220, 13);
            pSum.Controls.Add(lblTotalRevenue);

            // ── DataGridView — anchored all 4 sides ────────
            dgv = new DataGridView();
            dgv.Location = new Point(0, 128);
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
                pFilter.Width = this.Width;
                pSum.Width    = this.Width;
                dgv.Size = new Size(this.Width, this.Height - 128);
            };
        }

        private void DoLoad()
        {
            try
            {
                reportData = DatabaseHelper.GetSalesReport(dtpFrom.Value, dtpTo.Value);
                dgv.DataSource = reportData;

                decimal total = 0;
                foreach (DataRow row in reportData.Rows)
                    total += Convert.ToDecimal(row["Total"]);

                lblTotalSales.Text = "Total Sales: " + reportData.Rows.Count;
                lblTotalRevenue.Text = "Total Revenue: Tk " + total.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportCsv()
        {
            if (reportData == null || reportData.Rows.Count == 0)
            {
                MessageBox.Show("Export করার মতো data নেই।", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv)|*.csv";
            sfd.FileName = "SalesReport_" + DateTime.Today.ToString("yyyyMMdd") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < reportData.Columns.Count; i++)
                {
                    sb.Append(reportData.Columns[i].ColumnName);
                    if (i < reportData.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();

                foreach (DataRow row in reportData.Rows)
                {
                    for (int i = 0; i < reportData.Columns.Count; i++)
                    {
                        sb.Append(row[i]?.ToString()?.Replace(",", ";"));
                        if (i < reportData.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();
                }

                System.IO.File.WriteAllText(sfd.FileName, sb.ToString(),
                    System.Text.Encoding.UTF8);

                MessageBox.Show("Report exported successfully!\n" + sfd.FileName,
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void MkLbl(Panel p, string text, int x, int y)
        {
            var l = new Label();
            l.Text = text;
            l.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            l.ForeColor = Color.FromArgb(148, 163, 184);
            l.AutoSize = true;
            l.Location = new Point(x, y);
            p.Controls.Add(l);
        }

        private Button MkBtn(Panel p, string text, Color color, int x, int y, int w = 120)
        {
            var b = new Button();
            b.Text = text;
            b.Size = new Size(w, 32);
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
    }
}

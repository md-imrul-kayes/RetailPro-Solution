using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace RetailBillingSystem
{
    public static class DatabaseHelper
    {
        // ── LocalDB Connection String ─────────────────────────
        // Default LocalDB instance — change if your SQL Server instance differs
        private static readonly string ConnStr =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=retail_db;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(ConnStr);
            conn.Open();
            return conn;
        }

        // ── MD5 Password Hash ─────────────────────────────────
        public static string HashPassword(string password)
        {
            using (var md5 = MD5.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = md5.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        // ── Login Validate ────────────────────────────────────
        public static string ValidateLogin(string username, string password)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    string sql = "SELECT role FROM users WHERE username=@u AND password=@p AND is_active=1";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", HashPassword(password));
                        object result = cmd.ExecuteScalar();
                        return result != null ? result.ToString() : "";
                    }
                }
            }
            catch { return ""; }
        }

        // ── Products ──────────────────────────────────────────
        public static DataTable GetProducts(string search = "")
        {
            using (var conn = GetConnection())
            {
                string sql = @"SELECT id, name, category, price, quantity,
                               CAST(price * quantity AS DECIMAL(10,2)) AS total_value
                               FROM products WHERE name LIKE @s ORDER BY name";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@s", "%" + search + "%");
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static bool AddProduct(string name, string category, decimal price, int qty)
        {
            using (var conn = GetConnection())
            {
                string sql = "INSERT INTO products (name,category,price,quantity) VALUES (@n,@c,@p,@q)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", category);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.Parameters.AddWithValue("@q", qty);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateProduct(int id, string name, string category, decimal price, int qty)
        {
            using (var conn = GetConnection())
            {
                string sql = "UPDATE products SET name=@n,category=@c,price=@p,quantity=@q,updated_at=GETDATE() WHERE id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", category);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.Parameters.AddWithValue("@q", qty);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteProduct(int id)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("DELETE FROM products WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ── Employees ─────────────────────────────────────────
        public static DataTable GetEmployees()
        {
            using (var conn = GetConnection())
            {
                var da = new SqlDataAdapter(
                    "SELECT id,name,username,role,is_active FROM users ORDER BY name", conn);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static bool AddEmployee(string name, string username, string password, string role)
        {
            using (var conn = GetConnection())
            {
                string sql = "INSERT INTO users (name,username,password,role) VALUES (@n,@u,@p,@r)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", HashPassword(password));
                    cmd.Parameters.AddWithValue("@r", role);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateEmployee(int id, string name, string username, string role, bool isActive)
        {
            using (var conn = GetConnection())
            {
                string sql = "UPDATE users SET name=@n,username=@u,role=@r,is_active=@a WHERE id=@id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@r", role);
                    cmd.Parameters.AddWithValue("@a", isActive ? 1 : 0);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteEmployee(int id)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("DELETE FROM users WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ── Billing ───────────────────────────────────────────
        public static int CreateInvoice(string employeeName, decimal total, decimal paid, decimal change)
        {
            using (var conn = GetConnection())
            {
                string sql = @"INSERT INTO invoices (employee_name,total_amount,paid_amount,change_amount)
                               VALUES (@e,@t,@p,@c); SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@e", employeeName);
                    cmd.Parameters.AddWithValue("@t", total);
                    cmd.Parameters.AddWithValue("@p", paid);
                    cmd.Parameters.AddWithValue("@c", change);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void AddInvoiceItem(int invoiceId, int productId, string name, int qty, decimal price)
        {
            using (var conn = GetConnection())
            {
                string sql = @"INSERT INTO invoice_items
                               (invoice_id,product_id,product_name,quantity,unit_price)
                               VALUES (@inv,@pid,@n,@q,@pr)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@inv", invoiceId);
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@pr", price);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd2 = new SqlCommand("UPDATE products SET quantity=quantity-@q WHERE id=@pid", conn))
                {
                    cmd2.Parameters.AddWithValue("@q", qty);
                    cmd2.Parameters.AddWithValue("@pid", productId);
                    cmd2.ExecuteNonQuery();
                }
            }
        }

        // ── Sales Report ──────────────────────────────────────
        public static DataTable GetSalesReport(DateTime from, DateTime to)
        {
            using (var conn = GetConnection())
            {
                string sql = @"SELECT i.id AS [Invoice#],
                               CONVERT(DATE,i.invoice_date) AS [Date],
                               i.employee_name AS [Employee],
                               i.total_amount  AS [Total],
                               i.paid_amount   AS [Paid],
                               i.change_amount AS [Change]
                               FROM invoices i
                               WHERE CONVERT(DATE,i.invoice_date) BETWEEN @f AND @t
                               ORDER BY i.invoice_date DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@f", from.Date);
                    cmd.Parameters.AddWithValue("@t", to.Date);
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // ── Dashboard Stats ───────────────────────────────────
        public static int GetTotalProducts()
        {
            using (var conn = GetConnection())
                return Convert.ToInt32(new SqlCommand("SELECT COUNT(*) FROM products", conn).ExecuteScalar());
        }

        public static int GetTotalEmployees()
        {
            using (var conn = GetConnection())
                return Convert.ToInt32(new SqlCommand("SELECT COUNT(*) FROM users WHERE role='Employee'", conn).ExecuteScalar());
        }

        public static decimal GetTodayRevenue()
        {
            using (var conn = GetConnection())
            {
                string sql = "SELECT ISNULL(SUM(total_amount),0) FROM invoices WHERE CONVERT(DATE,invoice_date)=CONVERT(DATE,GETDATE())";
                return Convert.ToDecimal(new SqlCommand(sql, conn).ExecuteScalar());
            }
        }

        public static int GetTotalSales()
        {
            using (var conn = GetConnection())
                return Convert.ToInt32(new SqlCommand("SELECT COUNT(*) FROM invoices", conn).ExecuteScalar());
        }

        public static int GetLowStockCount()
        {
            using (var conn = GetConnection())
                return Convert.ToInt32(new SqlCommand("SELECT COUNT(*) FROM products WHERE quantity < 5", conn).ExecuteScalar());
        }
    }
}

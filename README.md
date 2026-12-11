# RetailPro Solution

A C# Windows Forms desktop application for retail billing and inventory
management, backed by SQL Server (LocalDB). It has separate admin and
employee dashboards, a point-of-sale billing screen with printable receipts,
product and employee management, and date-range sales reports with CSV export.

## Features

- **Login with roles** — Admin and Employee accounts, passwords stored as
  MD5 hashes in the database
- **Admin dashboard** — overview statistics, product management, employee
  management, and sales reports
- **Employee dashboard** — billing plus a view-only product catalog
- **Billing / POS** — cart-based checkout with stock updates and a printable
  receipt
- **Sales reports** — filter sales by date range and export to CSV
- **Database setup script** — `database_setup.sql` creates the `retail_db`
  database (products, users, invoices, invoice items) with sample products

## Tech Stack

- C# / .NET Framework 4.7.2 (Windows Forms)
- SQL Server LocalDB (`System.Data.SqlClient`, parameterized queries)
- Visual Studio 2019/2022 solution (`RetailBillingSystem.sln`)

## Project Structure

```
RetailBillingSystem.sln       Visual Studio solution
database_setup.sql            Database creation script
RetailBillingSystem/
├── Program.cs                Entry point
├── DatabaseHelper.cs         Connection string, login, all DB operations
├── LoginForm.cs              Login screen
├── AdminDashboard.cs         Admin shell
├── AdminHomePanel.cs         Admin overview / statistics
├── EmployeeDashboard.cs      Employee shell
├── EmployeeForm.cs           Employee management (admin)
├── ProductForm.cs            Product management (admin)
├── ProductViewForm.cs        View-only product catalog (employee)
├── BillingForm.cs            POS billing + receipt printing
└── SalesReportForm.cs        Sales report + CSV export
```

## How to Run

1. **Set up the database**
   - Open SQL Server Management Studio (SSMS) and connect to
     `(localdb)\MSSQLLocalDB` (or your own SQL Server instance).
   - Open `database_setup.sql`.
   - **Before running it**, replace
     `<REPLACE_WITH_MD5_HASH_OF_YOUR_PASSWORD>` in the admin-account insert
     with the MD5 hash of a password only you know. No default password is
     shipped with this repository.
   - Execute the script. It creates the `retail_db` database.
2. **Check the connection string** in
   `RetailBillingSystem/DatabaseHelper.cs` and adjust `Data Source` if your
   SQL Server instance differs from `(localdb)\MSSQLLocalDB`. It uses
   Windows Integrated Security, so no database password is stored in code.
3. **Run the app** — open `RetailBillingSystem.sln` in Visual Studio
   2019/2022 and press `F5`.
4. Log in with the admin account you configured in step 1, then create
   employee accounts from the admin dashboard.

## Author

Md. Imrul Kayes — CSE undergraduate.

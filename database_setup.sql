-- RetailPro Database Setup Script
-- Run this in SQL Server Management Studio (LocalDB or full SQL Server)

-- Create Database
CREATE DATABASE retail_db;
GO

USE retail_db;
GO

-- ── Products Table ──────────────────────────────────────────────────────────
CREATE TABLE products (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    name        NVARCHAR(100)  NOT NULL,
    category    NVARCHAR(50)   NOT NULL,
    price       DECIMAL(10,2)  NOT NULL,
    quantity    INT            NOT NULL DEFAULT 0,
    created_at  DATETIME       DEFAULT GETDATE()
);
GO

-- ── Users / Employees Table ─────────────────────────────────────────────────
CREATE TABLE users (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    name        NVARCHAR(100)  NOT NULL,
    username    NVARCHAR(50)   NOT NULL UNIQUE,
    password    NVARCHAR(255)  NOT NULL,   -- MD5 hash
    role        NVARCHAR(20)   NOT NULL DEFAULT 'Employee',  -- 'Admin' or 'Employee'
    is_active   BIT            NOT NULL DEFAULT 1,
    created_at  DATETIME       DEFAULT GETDATE()
);
GO

-- ── Invoices Table ──────────────────────────────────────────────────────────
CREATE TABLE invoices (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    employee_name   NVARCHAR(100)  NOT NULL,
    total_amount    DECIMAL(10,2)  NOT NULL,
    paid_amount     DECIMAL(10,2)  NOT NULL,
    change_amount   DECIMAL(10,2)  NOT NULL,
    invoice_date    DATETIME       DEFAULT GETDATE()
);
GO

-- ── Invoice Items Table ─────────────────────────────────────────────────────
CREATE TABLE invoice_items (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    invoice_id  INT            NOT NULL REFERENCES invoices(id),
    product_id  INT            NOT NULL,
    product_name NVARCHAR(100) NOT NULL,
    quantity    INT            NOT NULL,
    unit_price  DECIMAL(10,2) NOT NULL
);
GO

-- ── Default Admin Account ───────────────────────────────────────────────────
-- Set your own admin password before running: replace the placeholder below
-- with the MD5 hash of a password only you know. Do not commit a real password.
INSERT INTO users (name, username, password, role)
VALUES ('Administrator', 'admin', '<REPLACE_WITH_MD5_HASH_OF_YOUR_PASSWORD>', 'Admin');
GO

-- ── Sample Products ─────────────────────────────────────────────────────────
INSERT INTO products (name, category, price, quantity) VALUES
('7UP 500ml',            'Beverages',   35.00,  79),
('A4 Paper Ream',        'Stationery', 350.00,  30),
('AA Battery 4pcs',      'Electronics', 80.00,  90),
('Antiseptic Cream',     'Medicine',    85.00,  40),
('Ball Pen Black',       'Stationery',  10.00, 150),
('Coca-Cola 250ml',      'Beverages',   25.00, 100),
('Hand Sanitizer',       'Others',      95.00,  50),
('Lays Chips 30g',       'Food',        30.00,  60),
('Maggi Noodles',        'Food',        15.00, 200),
('Paracetamol 500mg',    'Medicine',    12.00, 120),
('Tissue Box',           'Others',      60.00,  75),
('USB Cable 1m',         'Electronics',150.00,  25);
GO

PRINT 'Database setup complete!';
PRINT 'Database ready. Log in with the admin account you configured above.';

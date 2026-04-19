# 🛒 New Ragul Store — Grocery Billing System

A full-featured **C# .NET 8 WinForms** desktop billing application for grocery stores, backed by **MySQL** database.

---

## 📋 Table of Contents

- [Features](#features)
- [Prerequisites](#prerequisites)
- [MySQL Setup](#mysql-setup)
- [Configuration](#configuration)
- [Build & Run](#build--run)
- [Testing Guide](#testing-guide)
- [Project Structure](#project-structure)
- [Default Credentials](#default-credentials)
- [Screenshots](#screenshots)

---

## ✨ Features

| Module | Description |
|--------|-------------|
| **Login** | Secure admin login page |
| **Dashboard** | Live stats — Total Bills, Today's Sales, Revenue, Low-Stock alerts | 
| **Add Products** | Create / Edit / Delete products with category, unit, price & stock |
| **Stock Management** | View all stock; color-coded low/out-of-stock rows; adjust stock qty |
| **Billing** | Cart-based billing with discount, change calculator & printable receipt |
| **Profit & Loss** | Summary report grouped by Day / Week / Month / Product |

**20 default grocery products** are seeded automatically on first run.

---

## ✅ Prerequisites

| Tool | Version | Download |
|------|---------|----------|
| .NET SDK | **8.0+** | https://dotnet.microsoft.com/download/dotnet/8.0 |
| MySQL Server | **8.0+** | https://dev.mysql.com/downloads/mysql/ |
| Windows OS | Windows 7 SP1+ (Win 10/11 recommended) | — |
| Visual Studio *(optional)* | 2022 v17.8+ | https://visualstudio.microsoft.com/ |

> **Verify your .NET installation:**
> ```
> dotnet --version
> ```
> Should print `8.x.x` or higher.

---

## 🗄️ MySQL Setup

### Option A — Using MySQL Workbench / Shell
No manual schema creation is needed. The application **auto-creates** the database and all tables on first launch.

Just make sure your MySQL Server is **running** on `localhost:3306`.

### Option B — Manual SQL (optional)
If you prefer to create the database manually:

```sql
CREATE DATABASE IF NOT EXISTS grocery_billing
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
```

The following tables are auto-created by the app:
- `admin` — admin login accounts
- `products` — product catalog
- `bills` — bill headers
- `bill_items` — line items per bill

---

## ⚙️ Configuration

Open `GroceryBilling/App.config` and update the connection string to match your MySQL credentials:

```xml
<connectionStrings>
  <add name="GroceryDB"
       connectionString="Server=localhost;Port=3306;Database=grocery_billing;Uid=YOUR_USER;Pwd=YOUR_PASSWORD;"
       providerName="MySql.Data.MySqlClient" />
</connectionStrings>
```

| Setting | Default | Description |
|---------|---------|-------------|
| `Server` | `localhost` | MySQL host address |
| `Port` | `3306` | MySQL port |
| `Database` | `grocery_billing` | Database name (auto-created) |
| `Uid` | `root` | MySQL username |
| `Pwd` | `root` | MySQL password |

---

## 🔨 Build & Run

### Using Command Line (dotnet CLI)

```bash
# 1. Navigate to the project folder
cd GroceryBilling/GroceryBilling

# 2. Restore NuGet packages
dotnet restore

# 3. Build the project
dotnet build

# 4. Run the application
dotnet run
```

### Using Visual Studio 2022

1. Open `GroceryBilling.slnx` in Visual Studio 2022
2. Right-click the solution → **Restore NuGet Packages**
3. Press **F5** to build and run (or **Ctrl+F5** to run without debugger)

### Build Output

The compiled executable is placed at:
```
GroceryBilling/bin/Debug/net8.0-windows/GroceryBilling.exe
```

For a Release build:
```bash
dotnet build -c Release
# Output: GroceryBilling/bin/Release/net8.0-windows/GroceryBilling.exe
```

---

## 🧪 Testing Guide

### 1. Database Connection Test
- Launch the app
- If MySQL is not running or credentials are wrong, a clear error dialog appears
- Fix credentials in `App.config` and relaunch

### 2. Login Module
| Test Case | Input | Expected Result |
|-----------|-------|-----------------|
| Valid login | `admin` / `admin123` | Opens Dashboard |
| Wrong password | `admin` / `wrongpass` | "Invalid username or password" message |
| Empty fields | *(blank)* | "Please enter username and password" message |
| Enter key | Type password → press Enter | Triggers login |

### 3. Dashboard
- Verify stat cards show correct counts (Total Products should show **20** on first run)
- Recent Bills table is empty initially — populate after Billing test

### 4. Add Products Module
| Test Case | Steps | Expected Result |
|-----------|-------|-----------------|
| Add product | Fill all fields → Save | "Product saved successfully" toast |
| Required field validation | Leave Name blank → Save | Validation message shown |
| Invalid price | Type letters in price → Save | "Invalid purchase price" message |
| Edit product | Double-click a row in the grid | Form pre-fills with product data |
| Update product | Edit fields → Update | Record updated in grid |
| Delete product | Double-click row → Delete button | Product removed after confirmation |
| Search | Type in search box | Grid filters in real-time |

### 5. Stock Management
| Test Case | Steps | Expected Result |
|-----------|-------|-----------------|
| View all stock | Navigate to Stock | All 20 default products listed |
| Low stock filter | Select "Low Stock (≤10)" | Shows only products with qty ≤ 10 |
| Out of stock filter | Select "Out of Stock" | Shows products with qty = 0 |
| Adjust stock (Add) | Select row → Adjust Stock → Add → 50 → Apply | Stock increases by 50 |
| Adjust stock (Set) | Select row → Adjust Stock → Set exact qty → 100 → Apply | Stock set to exactly 100 |
| Color coding | Products with qty = 0 show **red**, qty ≤ 10 show **yellow** | Visual alert working |

### 6. Billing Module
| Test Case | Steps | Expected Result |
|-----------|-------|-----------------|
| Add to cart | Search product → Select → Set qty → Add to Cart | Item appears in cart |
| Duplicate product | Add same product twice | Qty combines in single cart row |
| Over-stock check | Set qty > available stock | Warning message, item not added |
| Discount | Enter discount amount | Net Total recalculates live |
| Change calc | Enter paid amount | Change label updates live |
| Generate bill | Fill cart → Generate Bill & Print | Bill saved, stock deducted, receipt shown |
| Stock deduction | After billing, check Stock panel | Sold qty deducted from stock |
| Empty cart check | Click Generate Bill with empty cart | "Cart is empty!" message |

### 7. Profit & Loss Summary
| Test Case | Steps | Expected Result |
|-----------|-------|-----------------|
| View today | Click "Today" button | Stats for current day |
| View this month | Click "This Month" | Stats for current month |
| By product | Select "By Product" → Apply | Revenue & profit per product |
| By day | Select "By Day" → Apply | Day-wise sales breakdown |
| Date range filter | Set custom From/To dates → Apply | Filtered results |

### 8. Logout
- Click Logout in sidebar → Confirm → Returns to Login page

---

## 📁 Project Structure

```
GroceryBilling/
├── GroceryBilling.slnx              # Solution file
└── GroceryBilling/
    ├── GroceryBilling.csproj        # .NET 8 SDK-style project (MySql.Data 9.3.0)
    ├── App.config                   # MySQL connection string
    ├── Program.cs                   # Entry point — DB init + LoginForm launch
    ├── DatabaseHelper.cs            # DB connection, schema creation, seed data, query helpers
    ├── LoginForm.cs                 # Admin login UI
    ├── MainDashboard.cs             # Shell with left sidebar navigation + dashboard home
    ├── ProductsPanel.cs             # Add / Edit / Delete products
    ├── StockPanel.cs                # Stock view, filters, color alerts, adjust dialog
    ├── BillingPanel.cs              # Cart billing, receipt generator, print support
    └── SummaryPanel.cs              # Profit & Loss report (day/week/month/product)
```

---

## 🔑 Default Credentials

| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `admin123` |

> To change the password, update the `admin` table in MySQL:
> ```sql
> UPDATE grocery_billing.admin SET password='newpassword' WHERE username='admin';
> ```

---

## 📦 NuGet Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| `MySql.Data` | 9.3.0 | Official MySQL .NET connector |

---

## 🌱 Default Products (Seeded on First Run)

20 products across 8 categories are inserted automatically:

| Category | Products |
|----------|---------|
| Grains | Basmati Rice, Wheat Flour |
| Oil | Sunflower Oil |
| Essentials | Sugar, Salt |
| Pulses | Toor Dal, Chana Dal |
| Spices | Turmeric, Red Chilli, Coriander Powder |
| Dairy | Milk, Butter, Eggs |
| Snacks / Bakery | Parle-G Biscuits, White Bread |
| Beverages | Tea Powder, Coffee Powder |
| Vegetables | Onion, Tomato, Potato |

---

## 🛠️ Troubleshooting

| Problem | Cause | Fix |
|---------|-------|-----|
| "Database Connection Error" on startup | MySQL not running or wrong credentials | Start MySQL service; update `App.config` |
| Build error: `CS0579 Duplicate attribute` | Mixed old/new project format | Ensure `GenerateAssemblyInfo` is `false` in `.csproj` |
| App hangs on loading | Slow MySQL connection | Check `Server` and `Port` in connection string |
| Stock not deducting after bill | SQL foreign key issue | Ensure `bill_items.product_id` references valid product |
| Print dialog not appearing | No printer installed | Install a printer or PDF printer (e.g. Microsoft Print to PDF) |

---

## 📄 License

This project is for educational / internal use. Feel free to modify and extend it.

# New Ragul Store — Grocery Billing System
## Installation Guide (Standalone / Another Machine)

---

## STEP 1 — Publish the Application (Do this on YOUR machine)

Open **PowerShell** or **Developer Command Prompt** and run:

```powershell
dotnet publish "c:\Users\JENIFER\source\repos\GroceryBilling\GroceryBilling\GroceryBilling.csproj" `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -o "c:\Users\JENIFER\source\repos\GroceryBilling\publish"
```

After the command finishes, the folder `publish\` will contain:
```
publish/
    GroceryBilling.exe      ← single executable (no .NET required on target)
    App.config              ← connection string config
```

Copy the entire `publish\` folder to the target machine (USB / shared drive / zip).

---

## STEP 2 — Install MySQL on the Target Machine

The application requires **MySQL Server 8.x**.

1. Download MySQL Community Server:
   - https://dev.mysql.com/downloads/mysql/
   - Choose **Windows (x86, 64-bit), MSI Installer**

2. During installation:
   - Choose **Server only** (or Developer Default)
   - Set root password: `root`  *(must match App.config connection string)*
   - Port: `3306` (default — do not change)
   - Leave everything else as default and finish setup

3. Start MySQL service:
   - Open **Services** (`Win + R` → `services.msc`)
   - Find **MySQL80** → Right-click → **Start**
   - Set **Startup type** to **Automatic**

---

## STEP 3 — Create the Database

Open **MySQL Command Line Client** (installed with MySQL) and run:

```sql
CREATE DATABASE IF NOT EXISTS grocery_billing
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
```

Then exit:
```sql
EXIT;
```

> **Note:** The application will automatically create all tables (products, bills, bill_items, admin) on first launch. You do NOT need to run any table creation scripts manually.

---

## STEP 4 — Import Products (Seed Data)

Copy the file `insert_products.sql` (from this project folder) to the target machine.

Run it using the MySQL command line:

```cmd
mysql -u root -proot grocery_billing < "C:\path\to\insert_products.sql"
```

Or open **MySQL Workbench** → connect to localhost → open the file → click **Execute**.

This inserts **146 products** across 18 categories.

---

## STEP 5 — Configure the Connection String (if needed)

If the MySQL password on the target machine is different from `root`, edit `App.config` inside the `publish\` folder:

```xml
<connectionStrings>
  <add name="GroceryDB"
       connectionString="Server=localhost;Port=3306;Database=grocery_billing;Uid=root;Pwd=YOUR_PASSWORD;"
       providerName="MySql.Data.MySqlClient" />
</connectionStrings>
```

Change `Pwd=root` to your actual MySQL root password.

---

## STEP 6 — Run the Application

1. Go to the `publish\` folder on the target machine
2. Double-click **GroceryBilling.exe**
3. Login with:
   - **Username:** `admin`
   - **Password:** `admin123`

---

## Requirements Summary

| Requirement         | Details                        |
|---------------------|--------------------------------|
| Operating System    | Windows 10 / 11 (64-bit)       |
| .NET Runtime        | **Not required** (self-contained) |
| MySQL Server        | Version 8.x                    |
| MySQL Port          | 3306                           |
| MySQL User          | root                           |
| MySQL Password      | root *(configurable)*          |
| Database Name       | grocery_billing                |

---

## Troubleshooting

| Problem | Solution |
|---|---|
| App shows "Unable to connect to database" | Check MySQL service is running. Verify password in App.config. |
| MySQL service not found | Reinstall MySQL Server and ensure it runs as a Windows service. |
| App closes immediately | Right-click GroceryBilling.exe → Run as Administrator |
| Products list is empty | Run `insert_products.sql` as described in Step 4 |
| Port 3306 in use | In App.config change `Port=3306` to the port MySQL is running on |

---

## Default Login Credentials

| Field    | Value      |
|----------|------------|
| Username | `admin`    |
| Password | `admin123` |

> Change the password after first login for security.

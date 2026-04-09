# 💊 MediCare — Pharmacy Management System

<p align="center">
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white"/>
  <img src="https://img.shields.io/badge/.NET_Framework-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/Windows_Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white"/>
  <img src="https://img.shields.io/badge/Microsoft_SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white"/>
</p>

> A desktop-based pharmacy management application built with **C# Windows Forms** and **Microsoft SQL Server LocalDB**, designed to streamline pharmacy operations including medicine inventory, sales billing, customer management, and business analytics.

---

## ✨ Features

### 🔐 Authentication
- Dual-role login system — **Seller** (staff) and **Admin**
- Password visibility toggle (show/hide)
- Secure admin access via separate admin login portal

### 📊 Admin Dashboard
- Real-time business metrics overview:
  - Total medicines in stock
  - Total registered sellers
  - Total customers
  - Total revenue (sum of all bills)
- **Best Seller** analytics — identifies top performing staff
- **Best Customer** analytics — identifies highest spending customer
- Revenue breakdown by individual seller

### 💊 Medicine Management
- Add, edit, and delete medicine records
- Fields: Name, Type, Quantity, Price, Manufacturer
- Linked to manufacturer via ID for traceability
- Full CRUD operations with DataGridView display

### 🏭 Manufacturer Management
- Add, update, and remove manufacturer records
- Fields: Name, Address, Phone
- Linked to medicine inventory for supplier tracking

### 👤 Customer Management
- Register and manage customer profiles
- Fields: Name, Phone, Address, Date of Birth, Gender
- Full CRUD with DataGridView display

### 👔 Seller (Staff) Management
- Register and manage seller accounts with login credentials
- Fields: Name, DOB, Phone, Address, Gender, Password
- Role-based access — sellers can only access billing and customer modules

### 🧾 Point-of-Sale Billing
- Select medicines from live inventory
- Enter quantity with real-time stock validation
- Auto-calculates line totals and grand total
- **Real-time stock deduction** after each sale
- Saves bill records linked to seller and customer
- **Printable receipt generation** with pharmacy branding
- Transaction history view per seller session

---

## 🛠️ Tech Stack

| Technology | Usage |
|---|---|
| C# | Core programming language |
| .NET Framework 4.7.2 | Application framework |
| Windows Forms (WinForms) | Desktop UI |
| Microsoft SQL Server LocalDB | Relational database (.mdf) |
| Bunifu UI Framework | Custom styled UI components |
| Newtonsoft.Json | JSON handling |
| System.Drawing / PrintDocument | Receipt printing |

---

## 🗂️ Project Structure

```
Pharmacy Management System_E2046354/
├── AdminLogin.cs           # Admin authentication form
├── Login.cs                # Seller authentication form
├── DashBoard.cs            # Admin dashboard with analytics
├── Medicines.cs            # Medicine inventory management
├── Manufacturer.cs         # Manufacturer/supplier management
├── Customers.cs            # Customer profile management
├── Sellers.cs              # Staff account management
├── Sellings.cs             # Point-of-sale billing & receipts
├── Program.cs              # Application entry point
├── Properties/
│   ├── AssemblyInfo.cs
│   ├── Resources.resx
│   └── Settings.settings
├── packages.config         # NuGet dependencies
└── App.config              # Runtime configuration
```

---

## 🗄️ Database Tables

| Table | Description |
|---|---|
| `MedicineTbl` | Medicine inventory records |
| `ManufacturerTbl` | Supplier/manufacturer details |
| `CustomerTbl` | Customer profiles |
| `SellerTbl` | Staff accounts with login credentials |
| `BillTbl` | Sales transaction records |

---

## 🖥️ Application Flow

```
Login / AdminLogin
      │
      ├── Seller Login ──► Customers ──► Sellings (POS)
      │
      └── Admin Login ──► Dashboard
                              │
                              ├── Medicines
                              ├── Manufacturer
                              ├── Customers
                              ├── Sellers
                              └── Sellings
```

---

## 🚀 Getting Started

### Prerequisites

- Visual Studio 2019 or later
- .NET Framework 4.7.2
- Microsoft SQL Server LocalDB
- NuGet Package Manager

### Installation

**1. Clone the repository**
```bash
git clone https://github.com/Mahdhe/pharmacy-management-system.git
cd pharmacy-management-system
```

**2. Open in Visual Studio**
```
Open: Pharmacy Management System_E2046354.sln
```

**3. Restore NuGet packages**
```
Right-click Solution → Restore NuGet Packages
```

**4. Set up the database**
- Open SQL Server Object Explorer in Visual Studio
- Create a new LocalDB database named `PharmacyCDb`
- Run the provided SQL schema to create the required tables

**5. Update the connection string**

Open each form file and update the path to match your local system:
```csharp
SqlConnection Con = new SqlConnection(
  @"Data Source=(LocalDB)\MSSQLLocalDB;
    AttachDbFilename=C:\YOUR_PATH\PharmacyCDb.mdf;
    Integrated Security=True;
    Connect Timeout=30"
);
```

**6. Build and Run**
```
Press F5 or Build → Start Debugging
```

### Default Admin Password
```
Admin
```

---

## 📦 NuGet Dependencies

| Package | Version |
|---|---|
| Guna.UI2.WinForms | 2.0.4.7 |
| Newtonsoft.Json | 13.0.1 |
| Microsoft.IdentityModel.Tokens | 5.6.0 |
| System.IdentityModel.Tokens.Jwt | 5.6.0 |

---

## 📸 Module Access by Role

| Module | Admin | Seller |
|---|---|---|
| Admin Dashboard | ✅ | ❌ |
| Medicine Management | ✅ | ❌ |
| Manufacturer Management | ✅ | ❌ |
| Customer Management | ✅ | ✅ |
| Seller Management | ✅ | ❌ |
| POS Billing | ✅ | ✅ |

---

## 👨‍💻 Author

**Muhammadh Mahdhe**
- GitHub: [@Mahdhe](https://github.com/Mahdhe)
- Email: mmmahdhe@gmail.com

---

## 📄 License

This project is licensed under the MIT License.

---

<p align="center">Made with ❤️ — MediCare Pharmacy Management System</p>

# 🏢 ADO.NET Customer Analytics

A Windows Forms desktop application built with **C#** and **ADO.NET** for managing customer and city records. The application demonstrates core database operations using **SQL Server** with a clean multi-form architecture.

---

## 📋 Table of Contents

- [About](#-about)
- [Features](#-features)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Database Schema](#-database-schema)
- [Getting Started](#-getting-started)
- [Usage](#-usage)

---

## 📖 About

This project is a **Customer Management System** that allows users to perform CRUD (Create, Read, Update, Delete) operations on customer and city data. It serves as a practical demonstration of ADO.NET concepts including parameterized queries, stored procedures, and relational data binding with SQL Server.

---

## ✨ Features

### City Management
- **List** all cities from the database
- **Add** new cities with name and country information
- **Update** existing city records
- **Delete** cities by ID
- **Search** cities by name

### Customer Management
- **List** all customers with their associated city names (SQL Inner Join)
- **Add** new customers with name, surname, balance, status, and city
- **Update** customer information
- **Delete** customers by ID
- **Search** customers by name
- **Stored Procedure** support for listing customers with city details

### Technical Highlights
- ✅ **Parameterized Queries** — Prevents SQL Injection attacks
- ✅ **Stored Procedures** — `CityList` and `CustomerListWithCity`
- ✅ **SQL Inner Join** — Relational data retrieval between Customer and City tables
- ✅ **Dynamic ComboBox Binding** — City dropdown populated from database using `ValueMember` / `DisplayMember`
- ✅ **Centralized Connection String** — Managed via `App.config` using `ConfigurationManager`

---

## 🛠️ Tech Stack

| Technology | Purpose |
|---|---|
| **C#** | Programming Language |
| **Windows Forms** | Desktop UI Framework |
| **ADO.NET** | Data Access Technology |
| **SQL Server** | Relational Database |
| **.NET Framework 4.7.2** | Runtime |

---

## 📁 Project Structure

```
AdoNetCustomerAnalytics/
├── AdoNetCustomerAnalytics.sln          # Solution file
├── README.md
└── AdoNetCustomerAnalytics/
    ├── App.config                       # Connection string configuration
    ├── Program.cs                       # Application entry point
    ├── FrmMap.cs                        # Main navigation form
    ├── FrmMap.Designer.cs
    ├── Form1.cs (frmCity)               # City CRUD operations
    ├── Form1.Designer.cs
    ├── FrmCustomer.cs                   # Customer CRUD operations
    ├── FrmCustomer.Designer.cs
    └── Properties/
        ├── AssemblyInfo.cs
        ├── Resources.resx
        └── Settings.settings
```

---

## 🗄️ Database Schema

### TblCity

| Column | Type | Description |
|---|---|---|
| `CityId` | int (PK) | Primary key |
| `CityName` | nvarchar | Name of the city |
| `CityCountry` | nvarchar | Country of the city |

### TblCustomer

| Column | Type | Description |
|---|---|---|
| `CustomerId` | int (PK) | Primary key |
| `CustomerName` | nvarchar | Customer's first name |
| `CustomerSurname` | nvarchar | Customer's surname |
| `CustomerBalance` | decimal | Account balance |
| `CustomerStatus` | bit | Active / Passive |
| `CustomerCity` | int (FK) | Foreign key → TblCity.CityId |

### Stored Procedures

- **`CityList`** — Returns all records from TblCity
- **`CustomerListWithCity`** — Returns customer data joined with city names

---

## 🚀 Getting Started

### Prerequisites

- **Visual Studio 2019+** (with .NET Desktop Development workload)
- **SQL Server** (Express or Developer edition)
- **SQL Server Management Studio** (optional, for database setup)

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/AdoNetCustomerAnalytics.git
cd AdoNetCustomerAnalytics
```

### 2. Set Up the Database

Create the database and tables in SQL Server:

```sql
CREATE DATABASE DbCostumer;
GO

USE DbCostumer;
GO

CREATE TABLE TblCity (
    CityId INT PRIMARY KEY IDENTITY(1,1),
    CityName NVARCHAR(50),
    CityCountry NVARCHAR(50)
);
GO

CREATE TABLE TblCustomer (
    CustomerId INT PRIMARY KEY IDENTITY(1,1),
    CustomerName NVARCHAR(50),
    CustomerSurname NVARCHAR(50),
    CustomerBalance DECIMAL(18,2),
    CustomerStatus BIT,
    CustomerCity INT FOREIGN KEY REFERENCES TblCity(CityId)
);
GO

CREATE PROCEDURE CityList
AS
BEGIN
    SELECT * FROM TblCity
END
GO

CREATE PROCEDURE CustomerListWithCity
AS
BEGIN
    SELECT CustomerId, CustomerName, CustomerSurname, CustomerBalance, CustomerStatus, CityName
    FROM TblCustomer
    INNER JOIN TblCity ON TblCity.CityId = TblCustomer.CustomerCity
END
GO
```

### 3. Configure Connection String

Open `App.config` and update the connection string with your SQL Server instance name:

```xml
<connectionStrings>
    <add name="DbCustomer"
         connectionString="Server=YOUR_SERVER_NAME; initial catalog=DbCostumer; integrated security=true"
         providerName="System.Data.SqlClient"/>
</connectionStrings>
```

> **Example:** Replace `YOUR_SERVER_NAME` with your server name like `DESKTOP-ABC\SQLEXPRESS` or `localhost`.

### 4. Build & Run

1. Open `AdoNetCustomerAnalytics.sln` in Visual Studio
2. Build the solution (`Ctrl + Shift + B`)
3. Run the project (`F5`)

---

## 💡 Usage

1. **Launch** the application → The navigation form (Pages) opens
2. Click **City Operations** to manage cities
3. Click **Customer Operations** to manage customers
4. Use the input fields to enter data and the buttons to perform operations
5. Results are displayed in the DataGridView on the right side of each form

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

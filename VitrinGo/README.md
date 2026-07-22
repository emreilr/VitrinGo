<div align="center">

# 🛒 ProjeWBT
### *Modern Classified Ads & E-Commerce Marketplace Platform*

[![Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=.net)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/ASP.NET-Web%20Forms-0078D4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/apps/aspnet)
[![Language](https://img.shields.io/badge/C%23-10.0-239120?style=for-the-badge&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Database](https://img.shields.io/badge/Database-MS%20Access%20(.accdb)-107C41?style=for-the-badge&logo=microsoft-access)](https://www.microsoft.com/)
[![Frontend](https://img.shields.io/badge/UI-Bootstrap%205-7952B3?style=for-the-badge&logo=bootstrap)](https://getbootstrap.com/)
[![Security](https://img.shields.io/badge/Security-SHA--256%20Hashing-success?style=for-the-badge&logo=shield)](https://en.wikipedia.org/wiki/SHA-2)
[![License](https://img.shields.io/badge/License-MIT-orange?style=for-the-badge)](LICENSE)

<p align="center">
  <b>A full-featured, zero-configuration classifieds & C2C e-commerce platform built with C# and ASP.NET Web Forms.</b>
  <br />
  <i>Empowering users to buy, sell, filter, and manage listings with real-time checkout and order tracking.</i>
</p>

---

[📖 Overview](#-overview) •
[🌟 Key Features](#-key-features) •
[📱 Page Walkthrough](#-page-walkthrough) •
[📁 Architecture](#-project-architecture) •
[🗄️ Database Schema](#%EF%B8%8F-database-schema--data-models) •
[⚙️ Setup Guide](#%EF%B8%8F-getting-started--installation) •
[🔑 Demo Credentials](#-demo-credentials) •
[🚀 Deploy to GitHub](#-pushing-to-github)

---
</div>

## 📖 Overview

**ProjeWBT** is an end-to-end, multi-category **Classified Advertisements & E-Commerce Marketplace Platform** inspired by industry leaders like *Sahibinden*, *Letgo*, and *Craigslist*. 

Built on top of **ASP.NET Web Forms (.NET Framework 4.7.2)** and **C#**, it pairs a robust backend architecture with a modern, fully responsive **Bootstrap 5** frontend interface. The platform supports user registration, listing creation, multi-faceted filtering, real-time credit card checkout simulations, order invoice generation, and seller-buyer transaction dashboards.

> [!TIP]
> **Zero Database Setup Needed**: ProjeWBT features an intelligent, self-healing database initialization engine (`DbHelper.cs`). Upon initial launch, it automatically creates the Microsoft Access database (`ProjeWBT.accdb`), builds tables with unique constraint indexes, and seeds **8 Categories**, **20 Test Accounts**, and **100 HD Sample Classified Listings** out of the box!

---

## 🌟 Key Features

| Category | Feature Description |
| :--- | :--- |
| ⚡ **Zero-Config Database Engine** | Automatically creates the `.accdb` file, establishes schema, and populates initial demo data on `Application_Start`. |
| 🔍 **Multi-Param Search & Filtering** | Search by keywords, 8 top-level categories, city locations, and min/max price thresholds with dynamic sorting options. |
| ⭐ **Showcase & Featured Ads** | Highlighted premium listings dynamically rendered on the main catalog with dedicated featured badges. |
| 🛒 **E-Commerce Checkout Gateway** | Mock credit card transaction workflow, shipping address entry, order creation, and instant item inventory flagging (`IsSold = True`). |
| 🧾 **Printable Invoice Generation** | Immediate post-checkout confirmation screen featuring unique Order IDs, transaction hashes, and print-ready receipts. |
| 📊 **Buyer & Seller Order Hub** | Comprehensive user control panel (`MyOrders.aspx`) tracking bought items and sold products with buyer/seller contact details. |
| 🔐 **SHA-256 Security Architecture** | Password security guaranteed using SHA-256 cryptographic hashing for credential validation. |

---

## 📱 Page Walkthrough

```mermaid
flowchart LR
    A[Default.aspx\nCatalog & Search] --> B[AdDetails.aspx\nListing Details]
    B -->|Click Buy Now| C[Checkout.aspx\nPayment Simulation]
    C -->|Complete Order| D[OrderSuccess.aspx\nPrintable Invoice]
    D --> E[MyOrders.aspx\nPurchases & Sales Hub]
    F[AddAd.aspx\nPost New Ad] --> A
    G[Login / Register] --> F
```

### Page Breakdown

1. **`Default.aspx` — Catalog & Discovery Hub**
   - Hero banner with quick keyword search.
   - Interactive sidebar filtering by category, city location, and price ranges.
   - Sorting dropdown (*Newest*, *Price: Low to High*, *Price: High to Low*).
   - Responsive card grid displaying listing images, titles, locations, seller names, and status badges (*Featured*, *Sold*).

2. **`AddAd.aspx` — Listing Creation Portal**
   - Form controls for posting new listings with category assignment, city tagging, pricing, detailed description, and image URL previews or file uploads.

3. **`AdDetails.aspx` — Detailed Product View**
   - High-resolution image preview with category taxonomy and location tags.
   - Seller information card with name, phone number, and email.
   - Smart "Buy Now" button (automatically disabled if the item is sold or owned by the logged-in user).

4. **`Checkout.aspx` — Payment & Checkout Gateway**
   - Product summary card and shipping address input.
   - Simulated credit card form with live validation.
   - Instant database order creation and item status update (`IsSold = True`).

5. **`OrderSuccess.aspx` — Invoice & Confirmation**
   - Transaction success banner, unique `PaymentId`, item summary, shipping address, and print button.

6. **`MyOrders.aspx` — User Dashboard**
   - Dual-tabbed view separating **Purchases (Items Bought)** and **Sales (Items Sold)** with buyer/seller contact details.

---

## 📁 Project Architecture

```
ProjeWBT/
├── ProjeWBT.sln                     # Visual Studio Solution File
├── .gitignore                       # Git ignore configuration
└── ProjeWBT/                        # Main Web Application Project
    ├── App_Data/                    # Embedded Database Directory
    │   └── ProjeWBT.accdb           # Self-generated MS Access Database
    ├── App_Start/
    │   ├── BundleConfig.cs          # CSS & JavaScript bundle rules
    │   └── RouteConfig.cs           # ASP.NET Friendly URLs routing
    ├── Helpers/
    │   └── DbHelper.cs              # Database engine, schema & seeding helper
    ├── Content/                     # Stylesheets (Bootstrap 5, Custom CSS)
    ├── Uploads/                     # User uploaded images directory
    ├── Default.aspx                 # Main Homepage & Catalog Discovery
    ├── AdDetails.aspx               # Product Details & Seller Info Page
    ├── AddAd.aspx                   # Listing Creation Form Page
    ├── Checkout.aspx                # Payment Gateway & Order Form
    ├── OrderSuccess.aspx            # Invoice & Confirmation Page
    ├── MyOrders.aspx                # Purchases & Sales User Dashboard
    ├── Login.aspx / Register.aspx   # Authentication Pages
    ├── Global.asax                  # Application Lifecycle Handler
    └── Web.config                   # ASP.NET Configuration & Connection Strings
```

---

## 🗄️ Database Schema & Data Models

Managed programmatically via `OleDb` connections in `DbHelper.cs` against Microsoft Access Database (`.accdb`).

```mermaid
erdiagram
    Users ||--o{ Ads : "publishes"
    Categories ||--o{ Ads : "classifies"
    Users ||--o{ Orders : "buys (BuyerUserId)"
    Users ||--o{ Orders : "sells (SellerUserId)"
    Ads ||--o| Orders : "purchased in"

    Users {
        INTEGER UserId PK
        VARCHAR Username UK
        VARCHAR PasswordHash
        VARCHAR Email UK
        VARCHAR FullName
        VARCHAR Phone
        DATETIME CreatedDate
    }

    Categories {
        INTEGER CategoryId PK
        VARCHAR CategoryName
        INTEGER ParentCategoryId
        VARCHAR IconCss
    }

    Ads {
        INTEGER AdId PK
        VARCHAR Title
        MEMO Description
        DOUBLE Price
        VARCHAR ImageUrl
        INTEGER CategoryId FK
        INTEGER UserId FK
        VARCHAR City
        DATETIME CreatedDate
        YESNO IsFeatured
        YESNO IsSold
    }

    Orders {
        INTEGER OrderId PK
        INTEGER AdId FK
        INTEGER BuyerUserId FK
        INTEGER SellerUserId FK
        DATETIME OrderDate
        VARCHAR PaymentStatus
        VARCHAR PaymentId
        DOUBLE TotalPrice
        MEMO ShippingAddress
    }
```

---

## 🛠️ Tech Stack & Libraries

- **Backend Logic**: C# 10.0, ASP.NET Web Forms (.NET Framework 4.7.2)
- **Database Layer**: Microsoft Access Database Engine (`Microsoft.ACE.OLEDB.12.0`)
- **Data Access**: ADO.NET (`System.Data.OleDb`) with parameterized queries
- **Frontend Layer**: HTML5, CSS3, **Bootstrap 5.2.3**, **FontAwesome 6.x**, **jQuery 3.7.0**
- **Routing & Optimization**: `Microsoft.AspNet.FriendlyUrls`, `Microsoft.AspNet.Web.Optimization`

---

## ⚙️ Getting Started & Installation

### Prerequisites
- **Windows OS** (Windows 10 / 11)
- **Visual Studio 2019 / 2022** (with *ASP.NET and web development* workload)
- **Microsoft Access Database Engine 2010/2016 Redistributable** (`Microsoft.ACE.OLEDB.12.0` OLEDB Provider)

### Step-by-Step Setup

1. **Clone the repository**:
   ```bash
   git clone https://github.com/YOUR_USERNAME/ProjeWBT.git
   cd ProjeWBT
   ```

2. **Launch Solution in Visual Studio**:
   Double click `ProjeWBT.sln` to open the project.

3. **Restore Packages & Build**:
   Right-click Solution in Solution Explorer and select **Restore NuGet Packages**, then press `Ctrl + Shift + B` to build.

4. **Run Application**:
   Press `F5` or click **IIS Express**. The database will initialize and seed automatically on startup.

---

## 🔑 Demo Credentials

Use any of the following pre-seeded test accounts to explore user and admin capabilities:

| Role / Account | Username | Password | Email | Access Rights |
| :--- | :--- | :--- | :--- | :--- |
| **System Administrator** | `admin` | `admin123` | `admin@wbtproje.com` | Full System Access |
| **Demo Seller** | `user2` | `pass2` | `user2@example.com` | Buyer & Seller |
| **Demo Buyer** | `user3` | `pass3` | `user3@example.com` | Buyer & Seller |
| **Generic Accounts** | `user4` ... `user20` | `pass4` ... `pass20` | `userN@example.com` | Buyer & Seller |

---

## 🚀 Pushing to GitHub

Run these commands inside your local project root directory to push your repository to GitHub:

```bash
# 1. Initialize local repository
git init

# 2. Stage files (.gitignore excludes temporary VS build files)
git add .

# 3. Create initial commit
git commit -m "feat: initial commit of ProjeWBT marketplace platform"

# 4. Rename main branch
git branch -M main

# 5. Add remote GitHub origin
git remote add origin https://github.com/YOUR_USERNAME/ProjeWBT.git

# 6. Push to remote
git push -u origin main
```

---

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

<div align="center">
  <sub>Built with ❤️ using C# & ASP.NET Web Forms</sub>
</div>

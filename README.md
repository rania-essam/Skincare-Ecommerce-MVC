# 🧴 Skincare E-commerce MVC

A full-featured skincare e-commerce web application built with **ASP.NET Core MVC**. The platform allows customers to browse skincare products, manage their shopping cart, place orders, and manage their accounts, while administrators can manage products, categories, customers, and orders through an admin dashboard.

## ✨ Features

### 👤 Authentication & Authorization

* User registration and login
* Secure authentication using ASP.NET Core Identity
* Role-based authorization
* Admin and User roles

### 🛍️ Shopping

* Browse skincare products
* Browse products by category
* View detailed product information
* Add products to cart
* Update cart quantities
* Remove products from cart
* Calculate cart totals

### 📦 Orders

* Checkout functionality
* Create and store customer orders
* Track order status
* Track payment status
* View order details

### 👨‍💼 Admin Dashboard

* Dashboard overview
* Total products
* Total orders
* Total customers
* Total sales
* Recent orders
* Product management
* Category management
* Order management

## 🛠️ Technologies Used

* **ASP.NET Core MVC**
* **C#**
* **Entity Framework Core**
* **ASP.NET Core Identity**
* **SQL Server**
* **Razor Views**
* **HTML5**
* **CSS3**
* **Bootstrap**
* **LINQ**
* **Repository Pattern**
* **3-Tier Architecture**

## 🏗️ Project Architecture

The project follows a **3-Tier Architecture** to separate responsibilities and keep the application maintainable and scalable.

```text
Presentation Layer
       ↓
Business Logic Layer
       ↓
Data Access Layer
       ↓
    Database
```

### Main Layers

* **Presentation Layer:** MVC Controllers and Razor Views
* **Business Logic Layer:** Application logic and services
* **Data Access Layer:** Repositories, Entity Framework Core, and database operations

## 📂 Main Project Structure

```text
ECommerce
│
├── Controllers
├── Models
├── Views
├── Services
├── Repositories
├── Data
├── Areas
│   └── Admin
├── wwwroot
│   ├── css
│   ├── js
│   └── images
│
├── Program.cs
└── appsettings.json
```

## 🗄️ Database

The application uses **SQL Server** with **Entity Framework Core** for database management.

The database contains entities related to:

* Users
* Roles
* Products
* Categories
* Orders
* Order Items

## 🚀 Getting Started

### Prerequisites

Make sure you have the following installed:

* .NET SDK
* Visual Studio or Visual Studio Code
* SQL Server
* SQL Server Management Studio (optional)

### Installation

1. Clone the repository:

```bash
git clone https://github.com/rania-essam/Skincare-Ecommerce-MVC.git
```

2. Navigate to the project directory:

```bash
cd Skincare-Ecommerce-MVC
```

3. Update the database connection string in:

```text
appsettings.json
```

4. Apply Entity Framework migrations:

```bash
dotnet ef database update
```

5. Run the application:

```bash
dotnet run
```

## 🔐 Security

Sensitive information such as database credentials, API keys, and secrets should not be committed to the repository.

Use environment variables or User Secrets for sensitive configuration.

## 📌 Future Improvements

* Online payment gateway integration
* Product reviews and ratings
* Wishlist functionality
* Advanced product search and filtering
* Order notifications
* Sales reports and analytics
* Improved admin dashboard with charts

## 👩‍💻 Author

**Rania Essam**

Full-Stack .NET Developer

---

⭐ If you find this project useful, feel free to give it a star!

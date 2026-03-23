# 🍔 FastFood Ordering System

> A modern FastFood ordering web application built with ASP.NET Core MVC, Entity Framework Core, RESTful APIs and Unit Testing using xUnit.

---

# 🇻🇳 Giới thiệu (Vietnamese)

**FastFood Ordering System** là một ứng dụng web được xây dựng bằng **ASP.NET Core MVC** cho phép người dùng xem menu, thêm món ăn vào giỏ hàng và đặt hàng trực tuyến.

Hệ thống được thiết kế theo **MVC Architecture** và có hỗ trợ **REST API + Unit Testing**.

Ứng dụng gồm các vai trò:

- 👤 Guest (khách vãng lai)
- 🛒 Customer (khách hàng)
- 🛠 Admin (quản trị viên)

- Trích Nhỏ: Nếu Bạn khởi động trang web và thấy hiện 404, bạn có thể dùng đường dẫn địa chỉ để mở web như sau: http://localhost:5000/foods/index để vào trang menu, hoặc http://localhost:5000/admin để vào trang quản trị.
- Trích Nhỏ: Nếu Bạn muốn đăng nhập với tài khoản admin, bạn có thể dùng tài khoản sau: Username: haha, Password: 123. Sau khi đăng nhập thành công, bạn sẽ được chuyển hướng đến trang quản trị.
- Trích Nhỏ: Nếu Bạn muốn đăng nhập với tài khoản khách hàng, bạn có thể dùng tài khoản sau: Username: hehe, Password: 123. Sau khi đăng nhập thành công, bạn sẽ được chuyển hướng đến trang menu để đặt hàng.
---

# 🇺🇸 Introduction (English)

**FastFood Ordering System** is a web application built with **ASP.NET Core MVC** that allows users to browse food menus, add items to a cart, and place orders online.

The system follows the **MVC architecture** and includes **RESTful APIs and Unit Testing**.

User roles supported:

- Guest
- Customer
- Admin

---

# 🚀 Features

## 👤 Guest
- View food menu
- View food details
- Browse combos

## 🛒 Customer
- Add food to cart
- Add combo to cart
- Update cart quantity
- Remove cart items
- Place orders

## 🛠 Admin
- Manage food items
- Manage combos
- Manage categories
- Manage orders
- Manage users

---

# 🧱 System Architecture

The project follows the **MVC Pattern**
Controller → Service → Database


### Layers

| Layer | Description |
|------|-------------|
Controllers | Handle HTTP requests |
Services | Business logic |
Models | Data entities |
Context | Database connection |
Views | UI (Razor Pages) |
Tests | Unit testing |

---

# 🛠 Technologies Used

Main technologies used in this project:

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- RESTful API
- Bootstrap
- Razor View Engine
- xUnit (Unit Testing)

---

# 📂 Project Structure

Asm1C5_nqa
│
├── Areas
│ └── Admin
│ ├── Controllers
│ ├── Models
│ ├── Services
│ └── Views
│
├── Context
│ └── ApplicationDbContext.cs
│
├── Controllers
│ ├── API
│ ├── AccountController.cs
│ ├── CartController.cs
│ ├── ComboController.cs
│ ├── CustomerController.cs
│ ├── FoodController.cs
│ ├── OrderController.cs
│ └── ProductController.cs
│
├── Models
│ ├── DTOs
│ ├── Requests
│ ├── Responses
│ ├── Cart.cs
│ ├── CartItem.cs
│ ├── FoodItem.cs
│ ├── Combo.cs
│ ├── Order.cs
│ ├── OrderDetail.cs
│ └── User.cs
│
├── Services
│ ├── APIsservices
│ ├── JwtService
│ ├── LoginServices
│ ├── CartService.cs
│ ├── OrderService.cs
│ ├── FoodService.cs
│ ├── CategoryService.cs
│ └── ComboService.cs
│
├── Views
│
├── Program.cs
├── appsettings.json
│
└── FastFood.Tests
├── CartServiceTests.cs
└── OrderServiceTests.cs


---

# 🔗 REST API Endpoints

Example API endpoints available:

| Method | Endpoint | Description |
|------|------|------|
GET | /api/foods | Get all foods |
GET | /api/orders | Get orders |
POST | /api/cart/add | Add item to cart |
DELETE | /api/cart/remove | Remove cart item |

---

# 🧪 Unit Testing

The project uses **xUnit** for unit testing.

Tested components include:

- CartService
- OrderService

Example test command:

```bash
dotnet test

FastFood.Tests

CartServiceTests.cs
OrderServiceTests.cs

---

## 🏗 System Architecture

```mermaid
flowchart LR

User[User / Browser]

User --> MVC[ASP.NET Core MVC]

MVC --> Controllers[Controllers Layer]
Controllers --> Services[Service Layer]

Services --> DbContext[ApplicationDbContext]

DbContext --> SQL[(SQL Server Database)]

Controllers --> Views[Razor Views UI]

Controllers --> API[REST API Endpoints]

Tests[xUnit Tests] --> Services

### Diagram sẽ hiển thị kiểu:


User
↓
Controllers
↓
Services
↓
ApplicationDbContext
↓
SQL Server


và **Unit Test → Service Layer**.

👉 Đây là **architecture chuẩn ASP.NET Core MVC**.

---

# 🗄 2. Database ERD Diagram


```markdown
## 🗄 Database ERD

```mermaid
erDiagram

USER {
int UserID
string Username
string Email
string Password
string Role
}

CART {
int CartID
int UserID
}

CARTITEM {
int CartItemID
int CartID
int FoodItemID
int ComboID
int Quantity
decimal Price
}

FOODITEM {
int FoodItemID
string Name
decimal Price
string ImagePath
int CategoryID
}

CATEGORY {
int CategoryID
string CategoryName
}

COMBO {
int ComboID
string Name
decimal Price
}

COMBOFOODITEM {
int ComboFoodItemID
int ComboID
int FoodItemID
}

ORDER {
int OrderID
int UserID
decimal TotalPrice
datetime OrderDate
}

ORDERDETAIL {
int OrderDetailID
int OrderID
int FoodItemID
int ComboID
int Quantity
decimal Price
}

USER ||--o{ CART : owns
CART ||--o{ CARTITEM : contains
FOODITEM ||--o{ CARTITEM : added
COMBO ||--o{ CARTITEM : added

CATEGORY ||--o{ FOODITEM : categorizes

COMBO ||--o{ COMBOFOODITEM : contains
FOODITEM ||--o{ COMBOFOODITEM : includes

USER ||--o{ ORDER : places
ORDER ||--o{ ORDERDETAIL : contains
FOODITEM ||--o{ ORDERDETAIL : ordered
COMBO ||--o{ ORDERDETAIL : ordered

---

# 📊 ERD giải thích nhanh

| Entity | Ý nghĩa |
|------|------|
| User | tài khoản người dùng |
| Cart | giỏ hàng |
| CartItem | món trong giỏ |
| FoodItem | món ăn |
| Combo | combo món |
| ComboFoodItem | món trong combo |
| Category | loại món |
| Order | đơn hàng |
| OrderDetail | chi tiết đơn |

---

# ⚙️ Installation & Setup

1️: Clone the repository

git clone https://github.com/yourusername/fastfood-ordering-system.git

2️: Open project in Visual Studio

Open solution file:

Asm1C5_nqa.sln

3️: Update database

Run migration: Update-Database

4️: Run the application

Press: F5 or Ctrl + F5

---

# 📸 Screenshots

![Home Page](screenshots/home.png)
![Menu Page](screenshots/menu.png)
![Cart Page](screenshots/cart.png)
![Admin Dashboard](screenshots/admin.png)

---

# 👨‍💻 Author
- Name: Phung Xuan Hieu
- Student Project – ASP.NET Core MVC- GitHub: [Phung_Xuan_Hieu]
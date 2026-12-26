# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:**
> - **Buổi 1:** Xây dựng RESTful Web API & Kết nối WinForms Client (CRUD)
> - **Buổi 2:** Bảo mật & Phân quyền JWT
> - **Buổi 3:** Tích hợp CSDL quan hệ (MySQL) và Entity Framework Core Code-First, Migrations & phân hệ Customers
> - **Buổi 4:** Thiết kế kiến trúc WinForms Single-Form Shell (`FormMainShell`), nhúng Form động & Điều hướng phân quyền RBAC (`Admin / Cashier / Warehouse`)
> - **Buổi 5:** ADO.NET nâng cao (`MySqlConnector`), Stored Procedure (`sp_GetRevenueByCashier`) & Giao dịch POS Checkout (`MySqlTransaction` chuẩn ACID)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Solution gồm 3 project: hai project ứng dụng theo mô hình Client - Server và một project Console dành riêng cho thực hành ADO.NET Buổi 5:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 9.0) kết nối cơ sở dữ liệu MySQL (`NhatHuy_SweetLand_POS`) thông qua Entity Framework Core Code-First (`Pomelo.EntityFrameworkCore.MySql`), xử lý nghiệp vụ, xác thực JWT và cung cấp các RESTful API bất đồng bộ (`async/await`, LINQ).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 9.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` kèm JWT Bearer Token để giao tiếp với Web API và hiển thị dữ liệu lên `DataGridView`.
* **`Lab05_Tiet1_AdoNet` (Console thực hành):** Console App (.NET 9.0) dùng `MySqlConnector` thao tác ADO.NET trực tiếp với MySQL, gồm 3 bài thực hành Tiết 1 và bài mô phỏng Transaction & Rollback Tiết 4.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 9.0)
* **Backend:** ASP.NET Core Web API, Entity Framework Core 9.0 (Code-First, Migrations, `HasData`, LINQ `async/await`), `PasswordHasher<User>`, JWT Bearer (HS256)
* **Cơ sở dữ liệu:** MySQL (XAMPP) qua `Pomelo.EntityFrameworkCore.MySql` (EF Core) và `MySqlConnector` (ADO.NET)
* **Frontend:** Windows Forms App (.NET 9.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-nguyenvonhathuy-2124110215/
│
├── Mini-SuperMarket-nguyenvonhathuy-2124110215.sln
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Controllers/
│   │   ├── AdoProductController.cs     # API ADO.NET tra cứu Barcode & DataTable Cache
│   │   ├── AuthController.cs           # API đăng nhập & cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng (EF Core)
│   │   ├── CheckoutController.cs       # API Thanh toán & Hủy đơn hoàn kho (MySqlTransaction)
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT (EF Core)
│   │   ├── OrdersController.cs         # API Thanh toán POS (Checkout) & Báo cáo nhanh
│   │   ├── ProductsController.cs       # API CRUD, Tìm kiếm & Tra cứu Barcode Sản phẩm
│   │   ├── ReportsController.cs        # API Báo cáo doanh thu từ Stored Procedure
│   │   └── UsersController.cs          # API Quản trị tài khoản & Phân quyền (Admin)
│   ├── Data/
│   │   ├── sp_GetRevenueByCashier.sql  # Script Stored Procedure báo cáo doanh thu theo thu ngân
│   │   └── SupermarketDbContext.cs     # DbContext quản lý 6 bảng & HasData (90 bản ghi mẫu)
│   ├── Migrations/                     # Lịch sử EF Core Migrations (Initial -> UpdateUsersAdmin01AndPassword123456)
│   ├── Models/
│   │   ├── CashierRevenueDto.cs        # DTO báo cáo doanh thu theo thu ngân
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa (1-N với Product)
│   │   ├── CheckoutDtos.cs             # DTO thanh toán giao dịch POS Checkout
│   │   ├── Customer.cs                 # Thực thể Khách hàng thân thiết
│   │   ├── Order.cs                    # Thực thể Hóa đơn
│   │   ├── OrderDetail.cs              # Thực thể Chi tiết hóa đơn
│   │   ├── Product.cs                  # Thực thể Sản phẩm
│   │   └── User.cs                     # Thực thể Tài khoản nhân viên
│   ├── appsettings.json                # Cấu hình DefaultConnection (MySQL) & JwtSettings
│   └── Program.cs                      # Đăng ký DbContext, JWT, Swagger & MigrateAsync()
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   ├── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│   ├── FormLogin.cs                    # Giao diện Đăng nhập hệ thống
│   ├── FormMainShell.cs                # Khung giao diện chính Single-Form Shell (Sidebar + Header + Workspace)
│   ├── FormPOS.cs                      # Giao diện Quầy bán hàng & Thu ngân (POS)
│   ├── FormProductManagement.cs        # Giao diện Quản lý Sản phẩm & Kho hàng
│   ├── FormQuickReport.cs              # Giao diện Báo cáo Doanh thu nhanh (Admin)
│   ├── FormUserManagement.cs           # Giao diện Quản trị Tài khoản & Phân quyền (Admin)
│   ├── SessionManager.cs               # Lưu trữ JwtToken, CurrentUsername, CurrentRole & ApiClientService
│   └── SweetLandTheme.cs               # Bảng màu Sweet Land 60-30-10 & hàm style DataGridView dùng chung
│
├── Lab05_Tiet1_AdoNet/                 # Console App thực hành ADO.NET Buổi 5
│   ├── Lab05_Tiet1_AdoNet.csproj       # Project .NET 9.0, MySqlConnector
│   ├── Program.cs                      # Menu điều hướng 4 bài thực hành
│   └── Exercises/
│       ├── Bai1_DemSanPham_Scalar.cs          # ExecuteScalar: đếm sản phẩm
│       ├── Bai2_CapNhatTonKho_NonQuery.cs     # ExecuteNonQuery + tham số hóa
│       ├── Bai3_DocDanhSach_DataReader.cs     # ExecuteReader: danh sách sản phẩm
│       └── Bai4_ThucHanhTransaction.cs        # Mô phỏng Transaction & Rollback
│
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án
### Cách chạy đồng thời API và WinForms trên Visual Studio
1. Bật **MySQL** trong **XAMPP Control Panel** (port `3306`, database `NhatHuy_SweetLand_POS`).
2. Mở tệp `.sln` bằng Visual Studio.
3. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Properties**.
4. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
5. Thiết lập cột Action của hai project ứng dụng thành **Start**:
   - `MiniSupermarket.API` → `Start`
   - `MiniSupermarket.WinForms` → `Start`
   - `Lab05_Tiet1_AdoNet` → `None` (chạy riêng khi thực hành)
6. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

*Lưu ý:* Đảm bảo cổng trong `BaseAddress` (`https://localhost:7122/api/`) ở các Form WinForms trùng khớp với cổng HTTPS đang chạy của `MiniSupermarket.API` trong `launchSettings.json`.

### Cách chạy Console thực hành Buổi 5 (Tiết 1 và Tiết 4)
1. Bật MySQL, bảo đảm database đã được tạo và cấu hình kết nối phù hợp với môi trường thực hành.
2. Mở terminal tại thư mục solution và chạy:

   ```powershell
   dotnet run --project Lab05_Tiet1_AdoNet
   ```

3. Chọn bài 1, 2, 3 hoặc 4 từ menu Console. Bài 2 cập nhật tồn kho thực tế; chỉ kiểm thử trên dữ liệu thực hành. Bài 4 mô phỏng lỗi và hoàn tác thay đổi bằng `Rollback()`.

---

## 👨‍💻 5. Tác giả
* **Họ tên sinh viên:** Nguyễn Võ Nhật Huy
* **Mã sinh viên:** 2124110215
* **Lớp học phần:** CCQ2411G

---

## 🔐 Buổi 2: Bảo mật JWT, Phân quyền & Validation

### 1. Backend (`MiniSupermarket.API`)
- **Xác thực JWT (`AuthController`):** Endpoint `POST /api/auth/login` kiểm tra tài khoản trong bảng `Users` bằng `PasswordHasher<User>` và cấp phát JWT Token (HS256, thời hạn 2 giờ). Một số tài khoản mẫu trong `HasData`:
  - `admin01` / `123456` (Quyền `Admin`)
  - `cashier01` / `123456` (Quyền `Cashier`)
  - `warehouse01` / `123456` (Quyền `Warehouse`)
- **Bảo vệ & Phân quyền API (`[Authorize]`):**
  - `CategoriesController`: Yêu cầu đăng nhập; `POST`/`PUT`/`DELETE` và `admin-dashboard` chỉ dành cho `Admin`; `staff-pos` cho `Admin, Cashier`.
  - `CustomersController`: Cho phép `Admin, Cashier` xem/tìm kiếm (`GET`, `search`); chỉ `Admin` được phép thêm/sửa/xóa (`POST`, `PUT`, `DELETE`).
- **Validation (Data Annotations):** Ràng buộc dữ liệu đầu vào cho `Customer`, `Category`, `Product`, `User`, `Order`, `OrderDetail`.

### 2. WinForms Client (`MiniSupermarket.WinForms`)
- **`FormLogin`:** Màn hình đăng nhập hệ thống, gọi API `/api/auth/login` để lấy JWT Token.
- **`SessionManager`:** Lưu trữ `JwtToken` và `CurrentRole` dùng chung cho toàn ứng dụng.
- **Đính kèm Bearer Token & Phân quyền giao diện:** `FormCategoryManagement` và `FormCustomerManagement` gửi kèm `Authorization: Bearer <token>` khi gọi API; tự động khóa nút Thêm/Sửa/Xóa khi đăng nhập không phải quyền `Admin`.

---

## 🗄️ Buổi 3: Entity Framework Core Code-First, Migrations & Phân hệ Customers

### 1. Cơ sở dữ liệu & Entity Framework Core (`MiniSupermarket.API`)
- **Kết nối MySQL:** Cấu hình `DefaultConnection` trong `appsettings.json` và đăng ký `AddDbContext<SupermarketDbContext>` với `UseMySql(...)` trong `Program.cs`.
- **DbContext & Data Seeding (`SupermarketDbContext.cs`):**
  - Quản lý 6 bảng cốt lõi: `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails` kèm đầy đủ ràng buộc khóa chính, khóa ngoại và chỉ mục duy nhất (`Username`, `CategoryName`, `Barcode`, `PhoneNumber`, `OrderCode`).
  - Khai báo toàn bộ dữ liệu mẫu (15 bản ghi/bảng, tổng 90 bản ghi) trực tiếp trong `OnModelCreating` thông qua `HasData()`.
- **EF Core Migrations:**
  1. `20261212065437_InitialCreateDatabase`
  2. `20261212070538_UpdateSweetLandCategories`
  3. `20261212074808_AddCustomersTable`
  4. `20261212085050_AddRemainingTablesAndUpdateProducts`
  5. `20261218154925_SyncSeedData`
- **Tự động cập nhật DB khi khởi động:** `Program.cs` gọi `await context.Database.MigrateAsync();` để đảm bảo CSDL luôn đồng bộ.

### 2. Backend & WinForms Client
- **`CategoriesController` & `CustomersController`:** Truy vấn bất đồng bộ (`async/await`) trực tiếp với MySQL qua `SupermarketDbContext` (`AsNoTracking()`, `ToListAsync()`, `FindAsync()`, `SaveChangesAsync()`, `AnyAsync()`).
- **`FormCategoryManagement` & `FormCustomerManagement`:** Dữ liệu thêm/sửa/xóa trên WinForms được lưu bền vững vào MySQL và giữ nguyên sau khi tắt mở lại ứng dụng.

---

## 🧩 Buổi 4: Kiến trúc WinForms Single-Form Shell & Phân quyền RBAC

### 1. Kiến trúc `FormMainShell` (Single-Form Architecture)
- **Bố cục chuẩn:** `panelSidebar` bên trái (230px), `panelTopHeader` phía trên (`lblTitle` & `lblUserInfo`), `panelMainContent` ở trung tâm (`Dock = Fill`), `panelUserFooter` (`btnLogout`).
- **Nhúng Form con động (`OpenChildForm`):** Đóng form cũ (`_activeForm.Close()`), thiết lập `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`, đồng bộ tiêu đề và làm nổi bật nút đang chọn (`HighlightActiveButton`).
- **Danh sách Form con động:**
  - `FormPOS`: Quét mã vạch, giỏ hàng, tra cứu khách hàng tích điểm, tính tiền thừa, thanh toán `POST /api/orders/checkout`.
  - `FormProductManagement`: Quản lý sản phẩm & tồn kho, lọc theo danh mục, tìm theo mã vạch.
  - `FormCategoryManagement`: Quản lý nhóm hàng hóa.
  - `FormCustomerManagement`: Quản lý khách hàng thân thiết.
  - `FormQuickReport`: Báo cáo doanh thu nhanh theo ngày (Tổng hóa đơn, Doanh thu, Mặt hàng bán chạy nhất) kèm bảo vệ phân quyền 2 lớp.
  - `FormUserManagement`: Tạo tài khoản, đặt lại mật khẩu và khóa/mở khóa tài khoản.

### 2. Bảng phân quyền 3 vai trò (`Admin / Cashier / Warehouse`)
| Vai trò | Form mở mặc định | Các màn hình được phép truy cập | Quyền hạn bị chặn |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | Toàn bộ 6 màn hình (`POS`, `Category`, `Product`, `Customer`, `QuickReport`, `UserManage`) | Không bị chặn (Toàn quyền) |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` (thêm/sửa liên hệ, khóa điểm/hạng, ẩn Xóa), `FormProductManagement` (chỉ xem) | Sửa/Xóa Sản phẩm, Danh mục, Báo cáo doanh thu, Quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` (toàn quyền Thêm/Sửa/Xóa) | Bán hàng POS, Khách hàng, Báo cáo doanh thu, Quản trị tài khoản |

---

## ⚡ Buổi 5: ADO.NET nâng cao, Stored Procedure & Giao dịch POS Checkout

*(Toàn bộ ví dụ SQL Server trong tài liệu được chuyển đổi tương thích hoàn toàn sang **MySQL** bằng `MySqlConnector`.)*

### 1. Project Console (`Lab05_Tiet1_AdoNet`)
- **`Bai1_DemSanPham_Scalar.cs`:** Đếm tổng sản phẩm bằng `ExecuteScalar()`.
- **`Bai2_CapNhatTonKho_NonQuery.cs`:** Cập nhật tồn kho an toàn bằng `ExecuteNonQuery()` và tham số hóa `@Stock`, `@Id` (chống SQL Injection).
- **`Bai3_DocDanhSach_DataReader.cs`:** Duyệt danh sách sản phẩm theo chế độ Connected Mode (`MySqlDataReader`).
- **`Bai4_ThucHanhTransaction.cs`:** Mô phỏng `BeginTransaction()` và `Rollback()` khi phát sinh lỗi hết hàng.

### 2. Backend API (`MiniSupermarket.API`)
- **`AdoProductController` (`/api/ado-products`):**
  - `GET /api/ado-products/barcode/{barcode}` — tra cứu nhanh mã vạch bằng `MySqlDataReader` (`200 OK` / `404 Not Found`).
  - `GET /api/ado-products/disconnected-cache` — tải đệm danh sách sản phẩm bằng `DataTable` + `MySqlDataAdapter.Fill()`.
  - `GET /api/ado-products/filter-stock?minStock=50` — lọc sản phẩm tồn kho thấp.
  - `GET /api/ado-products/count-by-category` — thống kê số lượng sản phẩm theo danh mục bằng `DataTable`.
- **Stored Procedure & `ReportsController`:**
  - Script [sp_GetRevenueByCashier.sql](MiniSupermarket.API/Data/sp_GetRevenueByCashier.sql) tạo Stored Procedure thống kê doanh thu theo `CashierUsername` trên MySQL (`NhatHuy_SweetLand_POS`).
  - `GET /api/reports/revenue-by-cashier` — gọi `CommandType.StoredProcedure` và ánh xạ vào `CashierRevenueDto` (có xử lý `DBNull.Value`).
- **`CheckoutController` (`/api/checkout` — Chuẩn ACID với `MySqlTransaction`):**
  - `POST /api/checkout` — thực thi trọn gói tạo `Orders` (lấy `LAST_INSERT_ID()`), kiểm tra tồn kho, thêm `OrderDetails`, trừ `StockQuantity`, cộng `RewardPoints` trong 1 transaction; tự động `Rollback()` nếu thiếu tồn kho hoặc gặp lỗi.
  - `DELETE /api/checkout/cancel/{orderId}` — hủy hóa đơn, hoàn trả tồn kho và trừ điểm thưởng đã cộng trong 1 transaction.

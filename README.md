# Hệ Thống Quản Lý Bán Lẻ Linh Kiện PC Store

Hệ thống quản lý bán lẻ và cấu hình linh kiện máy tính doanh nghiệp cao cấp được xây dựng trên nền tảng **ASP.NET Core 10.0 MVC**, sử dụng kiến trúc phân tầng (Clean Architecture), EF Core 10.0 cho SQL Server, Tailwind CSS, và cơ chế bảo mật xác thực tiên tiến.

---

## 1. Các Tính Năng Nổi Bật

- **Kiến Trúc Sạch (Clean Architecture)**: Tách biệt rõ ràng giữa Core Domain, Infrastructure Persistence, và Web Presentation Layer.
- **Xác Thực Bảo Mật Cao**: Quản lý tài khoản bằng mã hóa mật khẩu PBKDF2 (SHA256, 100,000 iterations) kết hợp Cookie JWT Authentication (`HttpOnly, Secure, SameSite=Strict`).
- **Giao Diện Quản Trị Viên (Admin Area)**:
  - Sidebar bên trái thiết kế thu gọn/mở rộng mượt mà, lưu trạng thái thu gọn vào `localStorage` giúp ngăn ngừa hiện tượng giật màn hình (anti-flicker style injection) khi tải lại trang.
  - Quản lý linh kiện phần cứng, danh mục đa cấp, quản lý cấu hình (SKU) và giá bù trừ trực quan.
- **Quản Lý Số Serial & Tồn Kho**:
  - Tự động kiểm soát số serial định danh duy nhất cho từng linh kiện.
  - Tồn kho tự động tăng khi đăng ký thêm Serial mới và tự động giảm khi xuất bán hoặc hủy bỏ.
- **Bảo Vệ Đồng Thời (Concurrency Control)**: Sử dụng Optimistic Concurrency Control qua thẻ `RowVersion` của EF Core để ngăn ngừa xung đột dữ liệu khi nhiều người cùng thanh toán một mặt hàng.
- **Tự Động Ghi Nhật Ký Hệ Thống (Audit Logs)**: Tự động ghi lại các thao tác Thêm, Sửa, Xóa dữ liệu (bao gồm cả dữ liệu trước và sau khi thay đổi) trên DB.
- **Cơ Chế Xóa Mềm (Soft Delete)**: Đảm bảo an toàn dữ liệu, cho phép quản trị viên khôi phục các sản phẩm bị xóa nhầm.

---

## 2. Yêu Cầu Hệ Thống

- **.NET 10.0 SDK** hoặc mới hơn.
- **Microsoft SQL Server** (LocalDB đi kèm Visual Studio, SQL Server Express hoặc SQL Server Developer Edition).
- Công cụ phát triển: **Visual Studio 2022** (v17.10+) hoặc **Visual Studio Code**.

---

## 3. Hướng Dẫn Cài Đặt & Chạy Ứng Dụng

### Bước 1: Khởi Tạo Cơ Sở Dữ Liệu
Bạn có thể lựa chọn 1 trong 2 cách sau:

- **Cách 1 (Khuyên Dùng - Tự Động)**: 
  Ứng dụng được cấu hình để tự động kiểm tra, khởi tạo cơ sở dữ liệu (`EnsureCreatedAsync`) và nạp dữ liệu mẫu (Seed Data) ở lần chạy đầu tiên. Bạn không cần làm gì thêm.
  
- **Cách 2 (Thủ Công bằng SQL Script)**:
  Sử dụng file script [`schema_and_seed.sql`](file:///D:/CongNghePhanMem/PC_STORE_MANAGEMENT_RETAIL_SYSTEM/schema_and_seed.sql) có sẵn ở thư mục gốc. Mở SQL Server Management Studio (SSMS), kết nối tới server của bạn, mở file script và bấm **Execute** để tạo cơ sở dữ liệu và nạp dữ liệu mẫu ban đầu.

### Bước 2: Cấu Hình Kết Nối Database
Mở file [`appsettings.json`](file:///D:/CongNghePhanMem/PC_STORE_MANAGEMENT_RETAIL_SYSTEM/PC_STORE_MANAGEMENT_RETAIL_SYSTEM/appsettings.json) và chỉnh sửa chuỗi kết nối `DefaultConnection` phù hợp với máy của bạn nếu không dùng LocalDB mặc định:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PcStoreRetailDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

### Bước 3: Chạy Kiểm Thử Tự Động (Automated Tests)
Hệ thống đi kèm với 7 bộ kiểm thử tích hợp và kiểm thử đơn vị (Unit & Integration Tests) quản lý concurrency, tồn kho, và các quy tắc nghiệp vụ bảo hành. Chạy lệnh sau trong cửa sổ Terminal tại thư mục gốc:

```bash
dotnet test
```

### Bước 4: Khởi Chạy Ứng Dụng
Di chuyển terminal vào thư mục dự án web và chạy lệnh:

```bash
dotnet run --project PC_STORE_MANAGEMENT_RETAIL_SYSTEM
```

Bản dựng sẽ được biên dịch và khởi chạy máy chủ cục bộ. Truy cập đường dẫn hiển thị trên terminal (thông thường là `https://localhost:7273`).

---

## 4. Tài Khoản Đăng Nhập Mẫu

Hệ thống đã nạp sẵn dữ liệu của 3 tài khoản tương ứng với 3 vai trò khác nhau để bạn kiểm thử các chức năng:

1. **Quản Trị Viên (Administrator)**:
   - Email: `admin@pcstore.com`
   - Mật khẩu: `Admin@123`
   
2. **Nhân Viên Vận Hành (Employee)**:
   - Email: `nhanvien@pcstore.com`
   - Mật khẩu: `Employee@123`

3. **Khách Hàng (Customer)**:
   - Email: `khachhang@gmail.com`
   - Mật khẩu: `Customer@123`

---

## 5. Quy Trình Vận Hành Thử Nghiệm

1. **Đăng nhập** với vai trò **Administrator** hoặc **Employee**.
2. Vào **Quản Trị Viên** (Dashboard):
   - Quan sát biểu đồ doanh thu và cảnh báo tồn kho.
   - Vào mục **Sản Phẩm** -> Chọn sản phẩm -> Bấm **Sửa** -> Cuộn xuống mục **Cấu hình sản phẩm (SKUs)** để thêm mới phiên bản cấu hình (ví dụ: bản xách tay, bản nhập khẩu).
   - Tại danh sách SKU cấu hình đó, bấm **Quản Lý Serial** để thêm các mã serial vật lý (mỗi mã serial thêm vào sẽ tự động tăng số lượng tồn kho của cấu hình đó lên 1).
3. **Đăng xuất** và **Đăng nhập** dưới quyền **Khách Hàng**:
   - Truy cập **Cửa Hàng**, chọn sản phẩm vừa thêm cấu hình.
   - Lựa chọn phiên bản cấu hình (Giá bán sẽ tự động thay đổi dựa trên giá bù trừ cấu hình).
   - Thêm vào **Giỏ Hàng** và thực hiện **Thanh Toán**.
4. Quay lại tài khoản **Quản Trị Viên** / **Nhân Viên**:
   - Truy cập mục **Đơn Hàng** để duyệt/xử lý đơn hàng đã mua.
   - Số serial sẽ tự động gán cho đơn hàng của khách hàng sau khi thanh toán thành công và kích hoạt bảo hành điện tử trực tuyến.
   - Xem lịch sử thao tác hệ thống tại **Lịch Sử Hệ Thống** (Audit Logs) để xem nhật ký lưu trữ.

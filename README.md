# Student Management System (QuanLySinhVien)

Dự án quản lý sinh viên được xây dựng trên nền tảng .NET Framework (WinForms) với kiến trúc 3 lớp (3-Layer Architecture).

## 1. Cấu trúc dự án (Project Structure)

Dự án được chia thành các lớp logic chính:
- **A.GiaoDien (Presentation Layer)**: Chứa các Form giao diện người dùng (GUI). Đây là nơi người dùng tương tác với chương trình.
- **B.ThaoTac (Business Logic Layer)**: (Dự đoán) Chứa các xử lý nghiệp vụ, trung gian giữa giao diện và dữ liệu.
- **C.DuLieu (Data Access Layer)**: Chứa các lớp ánh xạ dữ liệu và lớp `KetNoi_CSDL` để làm việc trực tiếp với SQL Server.
- **D.ThongTin (Data Transfer Object)**: (Dự đoán) Chứa các class đại diện cho các đối tượng dữ liệu (Entity) như SinhVien, LopHoc, v.v.

## 2. Logic khởi chạy & Vòng đời dự án (Project Lifecycle)

Quy trình từ lúc khởi động ứng dụng đến khi vào giao diện chính diễn ra như sau:

### Bước 1: Khởi động (Entry Point)
- File khởi đầu: `A.GiaoDien/Program.cs`.
- Hàm `Main()` bắt đầu chạy.

### Bước 2: Cấu hình cơ sở dữ liệu (Database Configuration)
- Chương trình mở form `DangNhapCoSoDuLieu` đầu tiên.
- **Mục đích**: Để người dùng cấu hình thông tin kết nối SQL Server (Tên Server, Loại xác thực: Có/Không dùng tài khoản).
- **Lưu trữ**: Thông tin cấu hình được lưu vào file `App.config` (trong các thẻ `appSettings`).
  - *Lưu ý*: Nếu kết nối thất bại hoặc thông tin sai, người dùng cần chỉnh lại tại đây.
- Sau khi cấu hình thành công (người dùng nhấn "Tiếp Tục" và `DialogResult.OK` được trả về), chương trình chuyển sang bước tiếp theo.

### Bước 3: Đăng nhập hệ thống (System Login)
- Form `DangNhap` xuất hiện.
- Người dùng nhập tài khoản và mật khẩu của phần mềm (dữ liệu này nằm trong bảng người dùng của Database).
- Nếu đăng nhập thành công, form trả về thông tin người dùng và `DialogResult.OK`.

### Bước 4: Giao diện chính (Main Interface)
- Cuối cùng, `GiaoDienChinh` được khởi tạo và hiển thị.
- `Application.Run(new GiaoDienChinh(...))` giữ cho ứng dụng chạy cho đến khi người dùng tắt form chính.

## 3. Cấu hình Database (Database Configuration)
- File cấu hình: `A.GiaoDien/App.config`.
- Các key quan trọng trong `appSettings`:
  - `Server`: Tên máy chủ SQL.
  - `Username`, `Password`: Thông tin đăng nhập SQL (nếu chọn chế độ dùng tài khoản).
  - `LuaChon`: Chế độ xác thực ("Sử Dụng Tài Khoản" hoặc "Không Dùng Tài Khoản").
- Logic đọc chuỗi kết nối nằm tại `C.DuLieu/KetNoi_CSDL.cs`.

## 4. Hướng dẫn khởi chạy (Run Command)

Bạn có thể chạy dự án bằng một trong các phương pháp sau:

**Cách 1: Sử dụng file batch có sẵn**
Chạy file `run_app.bat` tại thư mục gốc.

**Cách 2: Chạy trực tiếp File thực thi**
Mở đường dẫn sau và chạy file `.exe`:
`d:\dhtx\c#\QuanLySinhVien_1\A.GiaoDien\bin\Debug\A.GiaoDien.exe`

**Cách 3: Sử dụng Visual Studio**
- Mở solution `DeTai_QuanLySinhVien.sln`.
- Nhấn `Start` hoặc `F5`.

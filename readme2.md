# Thay đổi từ In Báo Cáo sang Xuất File CSV

Tài liệu này tóm tắt các thay đổi đã được thực hiện trong dự án để chuyển đổi chức năng "In Báo Cáo" (sử dụng Crystal Reports hoặc logic in cũ) sang tính năng "Xuất ra CSV" nhẹ nhàng và linh hoạt hơn.

## 1. Mục tiêu
Thay vì in trực tiếp hoặc mở trình xem báo cáo phức tạp, người dùng hiện có thể xuất dữ liệu đang xem ra file `.csv`. File này có thể mở trực tiếp bằng Microsoft Excel, Google Sheets, hoặc Notepad.

## 2. Các thành phần mới

### `A.GiaoDien/CsvExportHelper.cs`
Đây là lớp tiện ích (Helper Class) mới được thêm vào.
- **Chức năng:** Nhận đầu vào là một `DataTable` và đường dẫn lưu file (`filePath`).
- **Xử lý:**
  - Tự động lấy tên cột làm dòng tiêu đề.
  - Xử lý các ký tự đặc biệt (như dấu phẩy, xuống dòng) trong dữ liệu bằng cách bao quanh giá trị bằng dấu ngoặc kép.
  - Sử dụng bảng mã **UTF-8 with BOM** để đảm bảo Excel hiển thị đúng tiếng Việt không bị lỗi font.

## 3. Các thay đổi trên Form (Giao diện)

Các Form sau đây đã được sửa đổi logic tại nút **In Báo Cáo** (`btInBaoCao`):

1.  **Quản lý Sinh viên (`DanhSachSinhVien.cs`):** Xuất danh sách sinh viên đang hiển thị/tìm kiếm.
2.  **Xét Ra trường (`RaTruong_DSSV.cs`):**
    - Hỗ trợ xuất 3 loại danh sách: Ra trường, Được nhận bằng, Không được nhận bằng.
    - Code cũ được giữ lại dưới tên `btInBaoCao_Click_OLD` để tham khảo nếu cần (nhưng không chạy).
3.  **Thống kê (`ThongKeSinhVien.cs`):** Xuất bảng thống kê số lượng sinh viên theo khoa.
4.  **Kết quả học tập (`KetQuaHocTapCuaSinhVien.cs`):**
    - Xuất bảng điểm toàn khóa.
    - Xuất bảng điểm chi tiết theo học kỳ.
5.  **Học bổng (`HocBong_DSSV.cs`):** Xuất danh sách học bổng theo nhiều tiêu chí (Kỳ, Khoa, Top sinh viên).
6.  **Danh mục Tài khoản (`DanhSachTaiKhoan.cs`)**
7.  **Danh mục Ngành đào tạo (`DanhSachNganhDaoTao.cs`)**
8.  **Danh mục Môn học (`DanhSachMonHoc.cs`)**
9.  **Danh mục Lớp học (`DanhSachLopHoc.cs`)**
10. **Danh mục Khóa học (`DanhSachKhoaHoc.cs`)**
11. **Danh mục Khoa (`DanhSachKhoa.cs`)**
12. **Danh mục Học kỳ (`DanhSachHocKy.cs`)**
13. **Danh mục Hệ đào tạo (`DanhSachHeDaoTao.cs`)**

## 4. Cách sử dụng
1. Mở bất kỳ form nào trong danh sách trên.
2. Thực hiện tìm kiếm hoặc lọc dữ liệu (nếu có).
3. Nhấn nút **"In Báo Cáo"**.
4. Hộp thoại **Save File** hiện ra, chọn nơi lưu và đặt tên file (đuôi `.csv`).
5. Nhấn **Save**. Chương trình sẽ thông báo "Xuất dữ liệu thành công!".

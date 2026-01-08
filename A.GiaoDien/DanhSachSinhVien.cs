using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using D.ThongTin;
using B.ThaoTac;

namespace A.GiaoDien
{
    public partial class DanhSachSinhVien : Form
    {
        //KHAI BÁO DÙNG CHUNG.
        //BẢNG SINH VIÊN.
        SinhVien_B cls_SinhVien = new SinhVien_B();

        string ChucNang = null;
        string Ma = null;
        int DongChon = 0;
        int KiemTraXoa = 0;

        public string QuyenNguoiDung { get; set; }
        public string MaKhoaHocFilter { get; set; }
        public string MaLopFilter { get; set; }

        public DanhSachSinhVien()
        {
            InitializeComponent();
            this.tbDanhSachSinhVien.AutoGenerateColumns = false;

        }

        //LẤY RA DANH SÁCH SINH VIÊN.
        private void DanhSachSinhVien_Load(object sender, EventArgs e)
        {
            txtTimKiem.Focus();
            try
            {
                //mã khóa học để lọc
                if (!string.IsNullOrEmpty(MaKhoaHocFilter))
                {
                    tbDanhSachSinhVien.DataSource = cls_SinhVien.LaySinhVienTheoKhoaHoc(MaKhoaHocFilter);
                    PhanQuyen();
                    btInBaoCao.Enabled = false;
                    //đặt tên cho label
                    lbDSSV.Text = "Danh sách sinh viên khóa học: " + MaKhoaHocFilter;

                }
                else if (!string.IsNullOrEmpty(MaLopFilter))
                {
                    SinhVien_ThongTin sv_filter = new SinhVien_ThongTin();
                    sv_filter.Lop = MaLopFilter;
                    tbDanhSachSinhVien.DataSource = cls_SinhVien.DanhSachSinhVienCuaLop(sv_filter);
                    PhanQuyen();
                    btInBaoCao.Enabled = false;
                    //đặt tên cho label
                    lbDSSV.Text = "Danh sách sinh viên lớp: " + MaLopFilter;
                }
                else
                {
                    tbDanhSachSinhVien.DataSource = cls_SinhVien.DanhSachSinhVien();
                    PhanQuyen();
                    lbDSSV.Text = "Danh sách sinh viên";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sinh viên: " + ex.Message);
            }
        }
        private void PhanQuyen()
        {
            // Chỉ kiểm tra quyền của người dùng
            if (this.QuyenNguoiDung == "Admin")
            {
                btThem.Enabled = true;
                btSua.Enabled = true;
                btXoa.Enabled = true;
            }
            else
            {
                btThem.Enabled = false;
                btSua.Enabled = false;
                btXoa.Enabled = false;
            }
        }
        //TÌM KIẾM SINH VIÊN THEO MÃ SỐ, HỌ TÊN, LỚP.
        private void TimKiem(object sender, KeyEventArgs e)
        {
            if (!e.KeyValue.ToString().Equals("112") && !e.KeyValue.ToString().Equals("120") && !e.KeyValue.ToString().Equals("121") && !e.KeyValue.ToString().Equals("122") && !e.KeyValue.ToString().Equals("123") && !e.KeyValue.ToString().Equals("13"))
            {
                txtTimKiem.BackColor = Color.White;
                SinhVien_ThongTin SV = new SinhVien_ThongTin();
                SV.MaSinhVien = txtTimKiem.Text;
                tbDanhSachSinhVien.DataSource = cls_SinhVien.TimKiemSinhVien(SV);
            }
            if (e.KeyValue.ToString() == "120")
            {
                ThemSinhVien();
            }
            if (e.KeyValue.ToString() == "121")
            {
                SuaSinhVien();
            }
            if (e.KeyValue.ToString() == "122")
            {
                XoaSinhVien();
            }
            if (e.KeyValue.ToString() == "112")
            {
                XemKetQuaHocTap();
            }
            if (e.KeyValue.ToString() == "123")
            {
                txtTimKiem.BackColor = Color.YellowGreen;
                txtTimKiem.Focus();
            }
        }
        //KHI CHỌN THÊM SINH VIÊN.
        private void ThemSinhVien()
        {
            SinhVien_ThongTin SV = new SinhVien_ThongTin();
            ChucNang = "F9";
            A.GiaoDien.QuanLySinhVien QLSV = new A.GiaoDien.QuanLySinhVien(ChucNang, SV);
            QLSV.DuLieu = new QuanLySinhVien.DuLieuTruyenVe(LayDuLieu);
            QLSV.ShowDialog(this);
            txtTimKiem.Focus();
        }
        private void btThem_Click(object sender, EventArgs e)
        {
            ThemSinhVien();
        }
        //#Truyền dữ liệu.
        public void LayDuLieu(SinhVien_ThongTin SV)
        {
            this.Ma = SV.MaSinhVien;
            if (!this.Ma.Equals(""))
            {
                //Load lại bảng.
                tbDanhSachSinhVien.DataSource = cls_SinhVien.DanhSachSinhVien();
            }
        }
        //KHI CHỌN SỬA THÔNG TIN SINH VIÊN.
        private void SuaSinhVien()
        {
            ChucNang = "F10";
            SinhVien_ThongTin SV = new SinhVien_ThongTin();
            SV.MaSinhVien = tbDanhSachSinhVien.Rows[DongChon].Cells[0].Value.ToString();
            SV.TenSinhVien = tbDanhSachSinhVien.Rows[DongChon].Cells[1].Value.ToString();
            SV.NgaySinh = DateTime.Parse(tbDanhSachSinhVien.Rows[DongChon].Cells[2].Value.ToString());
            if (tbDanhSachSinhVien.Rows[DongChon].Cells[3].Value.ToString().Equals("True"))
            {
                SV.GioiTinh = true;
            }
            if (tbDanhSachSinhVien.Rows[DongChon].Cells[3].Value.ToString().Equals("False"))
            {
                SV.GioiTinh = false;
            }

            SV.Lop = tbDanhSachSinhVien.Rows[DongChon].Cells[4].Value.ToString();
            SV.DiaChi = tbDanhSachSinhVien.Rows[DongChon].Cells[5].Value.ToString();
            if (tbDanhSachSinhVien.Rows[DongChon].Cells[6].Value.ToString().Equals("True"))
            {
                SV.ChinhSachUuTien = true;
            }
            if (tbDanhSachSinhVien.Rows[DongChon].Cells[6].Value.ToString().Equals("False"))
            {
                SV.ChinhSachUuTien = false;
            }

            A.GiaoDien.QuanLySinhVien QLSV = new A.GiaoDien.QuanLySinhVien(ChucNang, SV);
            QLSV.DuLieu = new QuanLySinhVien.DuLieuTruyenVe(LayDuLieu);
            QLSV.ShowDialog(this);
            txtTimKiem.Focus();
        }
        private void btSua_Click(object sender, EventArgs e)
        {
            KiemTraXoa = 0;
            SuaSinhVien();
        }
        //KÍCH VÀO BẢNG SINH VIÊN.
        private void tbDanhSachSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            KiemTraXoa = 1;
            DongChon = e.RowIndex;
            txtTimKiem.Focus();
        }
        //XÓA SINH VIÊN.
        private void XoaSinhVien()
        {
            if (KiemTraXoa == 0)
            {
                MessageBox.Show("Bạn hãy chọn sinh viên muốn xóa.", "Thông báo.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (KiemTraXoa == 1)
            {
                SinhVien_ThongTin SV = new SinhVien_ThongTin();
                SV.MaSinhVien = tbDanhSachSinhVien.Rows[DongChon].Cells[0].Value.ToString();
                SV.TenSinhVien = tbDanhSachSinhVien.Rows[DongChon].Cells[1].Value.ToString();
                if (MessageBox.Show("Bạn có thật sự muốn xóa thông tin sinh viên " + SV.MaSinhVien + "", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        cls_SinhVien.XoaSinhVien(SV);
                        MessageBox.Show("Bạn đã xóa sinh viên " + SV.TenSinhVien + " có mã " + SV.MaSinhVien + "", "Thông báo.", MessageBoxButtons.OK, MessageBoxIcon.None);

                    }
                    catch
                    {
                        MessageBox.Show("Không thể xóa dữ liệu này, hãy kiểm tra kết nối!", "Thông báo lỗi.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                tbDanhSachSinhVien.DataSource = cls_SinhVien.DanhSachSinhVien();
                KiemTraXoa = 0;
            }
            txtTimKiem.Focus();
        }
        private void btXoa_Click(object sender, EventArgs e)
        {
            XoaSinhVien();
            txtTimKiem.Focus();
        }
        //XEM KẾT QUẢ HỌC TẬP CỦA SINH VIÊN
        private void XemKetQuaHocTap()
        {
            SinhVien_ThongTin SV = new SinhVien_ThongTin();
            SV.MaSinhVien = tbDanhSachSinhVien.Rows[DongChon].Cells[0].Value.ToString();
            SV.TenSinhVien = tbDanhSachSinhVien.Rows[DongChon].Cells[1].Value.ToString();
            SV.Lop = tbDanhSachSinhVien.Rows[DongChon].Cells[4].Value.ToString();

            A.GiaoDien.KetQuaHocTapCuaSinhVien KQHT = new A.GiaoDien.KetQuaHocTapCuaSinhVien(SV);
            KQHT.ShowDialog(this);
            txtTimKiem.Focus();
        }
        //KÍCH ĐÚP CHUỘT
        private void DupChuot_XemKetQuaHocTap(object sender, MouseEventArgs e)
        {
            XemKetQuaHocTap();
        }
        //KÍCH BUTTON XEM ĐIỂM.
        private void btXemDiem_Click(object sender, EventArgs e)
        {
            XemKetQuaHocTap();
        }
        //IN BÁO CÁO
        private void btInBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                SinhVien_ThongTin SV = new SinhVien_ThongTin();
                SV.MaSinhVien = txtTimKiem.Text;
                
                // Get data using existing business logic
                B.ThaoTac.SinhVien_B cls = new B.ThaoTac.SinhVien_B();
                DataTable dt = cls.TimKiemSinhVien(SV);

                if (dt.Rows.Count > 0) 
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                    saveFileDialog.Title = "Save CSV File";
                    saveFileDialog.FileName = "DanhSachSinhVien.csv";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        CsvExportHelper.ExportToCsv(dt, saveFileDialog.FileName);
                    }
                }
                else
                {
                     MessageBox.Show("Không tìm thấy dữ liệu để xuất báo cáo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tbDanhSachSinhVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (this.tbDanhSachSinhVien.Columns[e.ColumnIndex].DataPropertyName == "GioiTinh")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    try
                    {
                        bool isMale = Convert.ToBoolean(e.Value);
                        e.Value = isMale ? "Nam" : "Nữ";
                        e.FormattingApplied = true;
                    }
                    catch (Exception)
                    {
                        e.FormattingApplied = false;
                    }
                }
            }
        }

        private void lbTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

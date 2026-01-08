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
    public partial class DanhSachKhoa : Form
    {
        //KHAI BÁO DÙNG CHUNG
        Khoa_B cls_Khoa = new Khoa_B();
        //
        string ChucNang = null;
        int DongChon = 0;
        int XacNhanXoa = 0;
        string MaKhoa = null;
        private string quyenHienTai = "";
        public DanhSachKhoa(string quyen)
        {
            InitializeComponent();
            this.quyenHienTai = quyen;
        }
        private void PhanQuyen()
        {
            // Chỉ có Admin mới có đầy đủ các quyền
            if (this.quyenHienTai == "Admin")
            {
                btThem.Enabled = true;
                btSua.Enabled = true;
                btXoa.Enabled = true;
            }
            else // Các quyền khác chỉ được xem và tìm kiếm
            {
                btThem.Enabled = false;
                btSua.Enabled = false;
                btXoa.Enabled = false;
            }
        }
        //SAU KHI KHỞI TẠO
        private void DanhSachKhoa_Load(object sender, EventArgs e)
        {
            PhanQuyen();
            try
            {
                tbKhoa.DataSource = cls_Khoa.DanhSachKhoa();
            }
            catch { }
            txtTimKiem.Focus();
        }
        //LẤY DỮ LIỆU GỬI VỀ.
        public void LayDuLieu(Khoa_ThongTin K)
        {
            this.MaKhoa = K.MaKhoa;
            if (!this.MaKhoa.Equals(""))
            {
                try
                {
                    tbKhoa.DataSource = cls_Khoa.DanhSachKhoa();
                }
                catch { }
            }
            txtTimKiem.Focus();
        }
        //KHI KÍCH BUTTON THÊM
        private void ThemKhoa()
        {
            ChucNang = "F9";
            Khoa_ThongTin Khoa = new Khoa_ThongTin();
            A.GiaoDien.QuanLyKhoa QLHK = new A.GiaoDien.QuanLyKhoa(ChucNang, Khoa);
            QLHK.DuLieu = new QuanLyKhoa.DuLieuTruyenVe(LayDuLieu);
            QLHK.ShowDialog(this);
            XacNhanXoa = 0;
            txtTimKiem.Focus();
        }

        private void btThem_Click(object sender, EventArgs e)
        {
            ThemKhoa();
        }
        //KHI KÍCH BUTTON SỬA THÔNG TIN
        private void SuaKhoa()
        {
            // Bước 1: Kiểm tra xem người dùng đã chọn dòng nào chưa
            if (tbKhoa.CurrentRow == null || tbKhoa.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Bạn chưa chọn khoa nào để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Bước 2: Lấy dòng đang được chọn một cách an toàn
                DataGridViewRow selectedRow = tbKhoa.CurrentRow;

                ChucNang = "F10";
                Khoa_ThongTin Khoa = new Khoa_ThongTin();

                // Bước 3: Lấy dữ liệu trực tiếp bằng TÊN CỘT
                Khoa.MaKhoa = selectedRow.Cells["Column1"].Value.ToString();
                Khoa.TenKhoa = selectedRow.Cells["Column2"].Value.ToString();

                // Bước 4: Mở form sửa
                A.GiaoDien.QuanLyKhoa QLHK = new A.GiaoDien.QuanLyKhoa(ChucNang, Khoa);
                QLHK.DuLieu = new QuanLyKhoa.DuLieuTruyenVe(LayDuLieu);
                QLHK.ShowDialog(this);

                XacNhanXoa = 0;
                txtTimKiem.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi lấy thông tin khoa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbKhoa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DongChon = e.RowIndex;
            XacNhanXoa = 1;
            txtTimKiem.Focus();
        }
        //XÓA KHÓA
        private void XoaKhoa()
        {
            if (XacNhanXoa == 1)
            {
                Khoa_ThongTin Khoa = new Khoa_ThongTin();
                Khoa.MaKhoa = tbKhoa.Rows[DongChon].Cells[0].Value.ToString();
                if (MessageBox.Show("Bạn có thật sự muốn xóa thông tin khoa có mã " + Khoa.MaKhoa + "", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        cls_Khoa.XoaKhoa(Khoa);
                        tbKhoa.DataSource = cls_Khoa.DanhSachKhoa();
                    }
                    catch
                    {
                        MessageBox.Show("Không thể xóa dữ liệu này, hãy kiểm tra lại.!", "Thông báo lỗi.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                XacNhanXoa = 0;
                txtTimKiem.Focus();
            }
            else
            {
                MessageBox.Show("Bạn hãy chọn khóa học muốn xóa.", "Thông báo.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTimKiem.Focus();
            }
        }
        //
        private void btXoa_Click(object sender, EventArgs e)
        {
            XoaKhoa();
            txtTimKiem.Focus();
        }

        private void KhiAnTimKiem(object sender, KeyEventArgs e)
        {
            if (!e.KeyValue.ToString().Equals("120") && !e.KeyValue.ToString().Equals("121") && !e.KeyValue.ToString().Equals("122") && !e.KeyValue.ToString().Equals("123"))
            {
                txtTimKiem.BackColor = Color.White;
                Khoa_ThongTin K = new Khoa_ThongTin();
                K.MaKhoa = txtTimKiem.Text;
                tbKhoa.DataSource = cls_Khoa.TimKiemKhoa(K);
            }
            if (e.KeyValue.ToString().Equals("120"))
            {
                ThemKhoa();
                txtTimKiem.Focus();
            }
            if (e.KeyValue.ToString().Equals("121"))
            {
                SuaKhoa();
                txtTimKiem.Focus();
            }
            if (e.KeyValue.ToString().Equals("122"))
            {
                XoaKhoa();
                txtTimKiem.Focus();
            }
            if (e.KeyValue.ToString().Equals("123"))
            {
                txtTimKiem.BackColor = Color.YellowGreen;
                txtTimKiem.Focus();
            }
            txtTimKiem.Focus();
        }

        private void KhiKichDupChuot(object sender, MouseEventArgs e)
        {
            if (this.quyenHienTai == "Admin")
            {
                SuaKhoa();
                txtTimKiem.Focus();
                XacNhanXoa = 0;
            }

        }
        //KÍCH SỬA
        private void btSua_Click(object sender, EventArgs e)
        {
            SuaKhoa();
        }

        private void btInBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                Khoa_ThongTin Khoa = new Khoa_ThongTin();
                Khoa.MaKhoa = txtTimKiem.Text;
                
                DataTable dt = cls_Khoa.TimKiemKhoa(Khoa);

                if (dt != null && dt.Rows.Count > 0)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                    saveFileDialog.Title = "Save CSV File";
                    saveFileDialog.FileName = "DanhSachKhoa.csv";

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
                MessageBox.Show(string.Format("Lỗi: {0}", ex.Message), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

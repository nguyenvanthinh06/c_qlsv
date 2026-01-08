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
    public partial class HocBong_DSSV : Form
    {
        //KHAI BÁO DÙNG CHUNG.
        //BẢNG ĐIỂM;
        BangDiem_B cls_BangDiem = new BangDiem_B();
        //BẢNG HỌC KỲ.
        HocKy_B cls_HocKy = new HocKy_B();
        //BẢNG KHOA.
        Khoa_B cls_Khoa = new Khoa_B();
        //IN
        private int HocKy = 0;
        private int Khoa = 0;
        private int Top = 0;
        public HocBong_DSSV()
        {
            InitializeComponent();
            HocKy = 1;
            try
            {
                cbHocKy.DataSource = cls_HocKy.DanhSachHocKy();
                cbHocKy.DisplayMember = "TenHocKy";
                cbHocKy.ValueMember = "MaHocKy";

                cbKhoa.DataSource = cls_Khoa.DanhSachKhoa();
                cbKhoa.DisplayMember = "TenKhoa";
                cbKhoa.ValueMember = "MaKhoa";
            }
            catch
            {
                MessageBox.Show("Không thể load dữ liệu lên các ô combobox. Hãy kiểm tra kết nối!", "Thông báo lỗi.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            try
            {
                BangDiem_ThongTin BD = new BangDiem_ThongTin();
                BD.MaHocKy = cbHocKy.SelectedValue.ToString();
                tbHocBong_DSSV.DataSource = cls_BangDiem.DanhSachSinhVienXetHocBong(BD);
            }
            catch
            {
                MessageBox.Show("Không thể load dữ liệu lên bảng. Hãy kiểm tra kết nối!", "Thông báo lỗi.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //DANH SÁCH SINH VIÊN ĐẠT HỌC BỔNG THEO KỲ HỌC TOÀN TRƯỜNG.
        private void DanhSachSinhVienDatHocBongTheoKy(object sender, EventArgs e)
        {
            try
            {
                BangDiem_ThongTin BD = new BangDiem_ThongTin();
                BD.MaHocKy = cbHocKy.SelectedValue.ToString();
                tbHocBong_DSSV.DataSource = cls_BangDiem.DanhSachSinhVienXetHocBong(BD);
            }
            catch
            {
                MessageBox.Show("Không thể load dữ liệu lên bảng. Hãy kiểm tra kết nối!", "Thông báo lỗi.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            HocKy = 1;
        }
        //DANH SÁCH SINH VIÊN CỦA KHOA ĐẠT HỌC BỔNG TRONG KỲ HỌC.
        private void DanhSachSinhVienDatHocBongCuaKhoa(object sender, EventArgs e)
        {
            try
            {
                BangDiem_ThongTin BD = new BangDiem_ThongTin();
                BD.MaHocKy = cbHocKy.SelectedValue.ToString();
                BD.MaMonHoc = cbKhoa.SelectedValue.ToString();
                tbHocBong_DSSV.DataSource = cls_BangDiem.DanhSachSinhVienXetHocBong_Khoa(BD);
            }
            catch
            {
                MessageBox.Show("Không thể load dữ liệu lên bảng. Hãy kiểm tra kết nối!", "Thông báo lỗi.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //DANH SÁCH SINH VIÊN CỦA KHOA ĐẠT HỌC BỔNG TRONG KỲ HỌC THEO TOP
        private void LayTopSinhVienCuaKhoa(object sender, KeyEventArgs e)
        {
            if (e.KeyValue.ToString() == "13")
            {
                try
                {
                    BangDiem_ThongTin BD = new BangDiem_ThongTin();
                    BD.MaHocKy = cbHocKy.SelectedValue.ToString();
                    BD.MaMonHoc = cbKhoa.SelectedValue.ToString();
                    BD.MaSinhVien = txtTop.Text;
                    tbHocBong_DSSV.DataSource = cls_BangDiem.DanhSachSinhVienXetHocBong_Khoa_Top(BD);
                }
                catch
                {
                    MessageBox.Show("Không thể load dữ liệu lên bảng. Hãy kiểm tra kết nối!", "Thông báo lỗi.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                Top = 1;
            }
        }
        //IN BÁO CÁO
        private void btInBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                BangDiem_ThongTin BD = new BangDiem_ThongTin();
                BD.MaHocKy = cbHocKy.SelectedValue.ToString();
                
                DataTable dt = null;
                string fileName = "DanhSachHocBong.csv";

                if (HocKy == 1 && Khoa == 0 && Top == 0)
                {
                    dt = cls_BangDiem.DanhSachSinhVienXetHocBong(BD);
                    fileName = string.Format("HocBong_{0}.csv", cbHocKy.Text);
                }
                else if (HocKy == 1 && Khoa == 1 && Top == 0)
                {
                    BD.MaMonHoc = cbKhoa.SelectedValue.ToString();
                    dt = cls_BangDiem.DanhSachSinhVienXetHocBong_Khoa(BD);
                    fileName = string.Format("HocBong_{0}_{1}.csv", cbHocKy.Text, cbKhoa.Text);
                    Khoa = 0;
                }
                else if (HocKy == 1 && Khoa == 1 && Top == 1)
                {
                    BD.MaMonHoc = cbKhoa.SelectedValue.ToString();
                    BD.MaSinhVien = txtTop.Text;
                    dt = cls_BangDiem.DanhSachSinhVienXetHocBong_Khoa_Top(BD);
                    fileName = string.Format("HocBong_{0}_{1}_Top{2}.csv", cbHocKy.Text, cbKhoa.Text, txtTop.Text);
                    Khoa = 0;
                    Top = 0;
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                    saveFileDialog.Title = "Save CSV File";
                    saveFileDialog.FileName = fileName;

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

        private void cbKhoa_MouseMove(object sender, MouseEventArgs e)
        {
            Khoa = 1;
        }
        

    }
}

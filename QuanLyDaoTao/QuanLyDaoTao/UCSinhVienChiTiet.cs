using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDaoTao
{
    public partial class UCSinhVienChiTiet : UserControl
    {
        public bool dangLoad = true;
        public string masv;
        public UCSinhVienChiTiet(string masv)
        {
            InitializeComponent();
            this.masv = masv;
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void loadDanhSachDiemSinhVien()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "SELECT sv.MASV,sv.HOTENSV,mh.TENMH,gv.HOTENGV,hk.TENHK,d.DIEMCOT1,d.DIEMCOT2,d.DIEMTHI,d.DIEMTB,d.XEPLOAI FROM sinhvien sv ,diemsinhvien d ,phanconggiangday pc ,giangvien gv,monhoc mh,hocky hk WHERE sv.MASV=d.MASV and pc.MAPC=d.MAPC and gv.MAGV=pc.MAGV and mh.MAMH=pc.MAMH and hk.MAHK=pc.MAHK and sv.MASV=@masv";
            cmd.Parameters.AddWithValue("masv", masv);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable tb = new DataTable();
            dap.Fill(tb);
            dsDiemSinhVien.DataSource = tb;

            //định dang lại bang
            dsDiemSinhVien.Columns["MASV"].HeaderText = "Mã SV";
            dsDiemSinhVien.Columns["HOTENSV"].HeaderText = "Họ Tên SV";
            dsDiemSinhVien.Columns["TENMH"].HeaderText = "Tên Môn Học";
            dsDiemSinhVien.Columns["HOTENGV"].HeaderText = "Tên Giảng Viên";
            dsDiemSinhVien.Columns["TENHK"].HeaderText = "Học Kỳ";
            dsDiemSinhVien.Columns["DIEMCOT1"].HeaderText = "Cột 1";
            dsDiemSinhVien.Columns["DIEMCOT2"].HeaderText = "Cột 2";
            dsDiemSinhVien.Columns["DIEMTHI"].HeaderText = "Điểm Thi";
            dsDiemSinhVien.Columns["DIEMTB"].HeaderText = "Điểm TB";
            dsDiemSinhVien.Columns["XEPLOAI"].HeaderText = "Xếp Loại";


            dsDiemSinhVien.Columns["MASV"].Width = 80;
            dsDiemSinhVien.Columns["DIEMCOT1"].Width = 60;
            dsDiemSinhVien.Columns["DIEMCOT2"].Width = 60;
            dsDiemSinhVien.Columns["DIEMTHI"].Width = 90;
            dsDiemSinhVien.Columns["DIEMTB"].Width = 90;
            dsDiemSinhVien.Columns["XEPLOAI"].Width = 90;

            dsDiemSinhVien.Columns["TENHK"].Visible = false;
            //end

            //tính điểm trung binh
            int diem = 0;
            double tong = 0;
            double tongDTB = 0;
            foreach (DataRow dong in tb.Rows) {

                if (String.IsNullOrEmpty(dong["DIEMTB"].ToString()))
                {
                    continue;
                }
                double d = double.Parse(dong["DIEMTB"].ToString());
                tong += d;
                diem++;

            }
            tongDTB = tong / diem;
            lbDTB.Text = tongDTB.ToString("F2");
            lbTenHocKy.Text = "Tất Cả";
        }
        //dk mAHK
        public void loadDanhSachDiemSinhVienDKMaHK(string mahk)
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "SELECT sv.MASV,sv.HOTENSV,mh.TENMH,gv.HOTENGV,hk.TENHK,d.DIEMCOT1,d.DIEMCOT2,d.DIEMTHI,d.DIEMTB,d.XEPLOAI FROM sinhvien sv ,diemsinhvien d ,phanconggiangday pc ,giangvien gv,monhoc mh,hocky hk WHERE sv.MASV=d.MASV and pc.MAPC=d.MAPC and gv.MAGV=pc.MAGV and mh.MAMH=pc.MAMH and hk.MAHK=pc.MAHK and sv.MASV=@masv and hk.MAHK=@mahk";
            cmd.Parameters.AddWithValue("masv", masv);
            cmd.Parameters.AddWithValue("mahk", mahk);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable tb = new DataTable();
            dap.Fill(tb);
            dsDiemSinhVien.DataSource = tb;

            dsDiemSinhVien.Columns["MASV"].HeaderText = "Mã SV";
            dsDiemSinhVien.Columns["HOTENSV"].HeaderText = "Họ Tên SV";
            dsDiemSinhVien.Columns["TENMH"].HeaderText = "Tên Môn Học";
            dsDiemSinhVien.Columns["HOTENGV"].HeaderText = "Tên Giảng Viên";
            dsDiemSinhVien.Columns["TENHK"].HeaderText = "Học Kỳ";
            dsDiemSinhVien.Columns["DIEMCOT1"].HeaderText = "Cột 1";
            dsDiemSinhVien.Columns["DIEMCOT2"].HeaderText = "Cột 2";
            dsDiemSinhVien.Columns["DIEMTHI"].HeaderText = "Điểm Thi";
            dsDiemSinhVien.Columns["DIEMTB"].HeaderText= "Điểm TB";
            dsDiemSinhVien.Columns["XEPLOAI"].HeaderText = "Xếp Loại";


            dsDiemSinhVien.Columns["MASV"].Width = 80;
            dsDiemSinhVien.Columns["DIEMCOT1"].Width = 60;
            dsDiemSinhVien.Columns["DIEMCOT2"].Width = 60;
            dsDiemSinhVien.Columns["DIEMTHI"].Width = 90;
            dsDiemSinhVien.Columns["DIEMTB"].Width = 90;
            dsDiemSinhVien.Columns["XEPLOAI"].Width = 90;

            dsDiemSinhVien.Columns["TENHK"].Visible = false;



            //tính điểm trung binh
            int diem = 0;
            double tong = 0;
            double tongDTB = 0;
            foreach (DataRow dong in tb.Rows)
            {

                if (String.IsNullOrEmpty(dong["DIEMTB"].ToString()))
                {
                    continue;
                }
                double d = double.Parse(dong["DIEMTB"].ToString());
                tong += d;
                diem++;

            }
            tongDTB = tong / diem;
            lbDTB.Text = tongDTB.ToString("F2");
            lbTenHocKy.Text = tb.Rows[0]["TENHK"].ToString();
        }

        // laod combo hk của sv
        public void loadComBoMaHK()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "SELECT  DISTINCT hk.MAHK,hk.TENHK FROM sinhvien sv ,diemsinhvien d ,phanconggiangday pc ,giangvien gv,monhoc mh,hocky hk WHERE sv.MASV=d.MASV and pc.MAPC=d.MAPC and gv.MAGV=pc.MAGV and mh.MAMH=pc.MAMH and hk.MAHK=pc.MAHK and sv.MASV=@masv";
            cmd.Parameters.AddWithValue("masv", masv);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable tb = new DataTable();
            dap.Fill(tb);

            DataRow r = tb.NewRow();
            r["MAHK"] = "TATCA";
            r["TENHK"] = "Tất cả";
            tb.Rows.InsertAt(r, 0);
            cboHocKy.DataSource = tb;
            cboHocKy.DisplayMember = "TENHK";
            cboHocKy.ValueMember = "MAHK";
            cboHocKy.SelectedIndex = 0;
        }

        private void UCSinhVienChiTiet_Load(object sender, EventArgs e)
        {
            loadComBoMaHK();
            loadDanhSachDiemSinhVien();



            dangLoad = false;
        }

        private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoad)
            {
                return;
            }
            if (cboHocKy.SelectedIndex == 0)
            {
                loadDanhSachDiemSinhVien();
                
                return;
            }
            string mahk =cboHocKy.SelectedValue.ToString();
            loadDanhSachDiemSinhVienDKMaHK(mahk);
        }
    }
}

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
    public partial class UCAdminPhanCongGV : UserControl
    {
        bool ktNhanNutThem=true;
        public UCAdminPhanCongGV()
        {
            InitializeComponent();
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UCAdminPhanCongGV_Load(object sender, EventArgs e)
        {
            loadComBoMaKhoa();
            loadComBoMaKhoaTIMKIEM();
            loadComBoMaGV();
            loadComBoMAMH();
            loadComBoMaLop();
            loadComBoHocKy();
            loadDSPhanCong();

            //
            textTonTaiMaPC.Visible = false;
            textMaPCHopLe.Visible = false;
            btnLUU.Enabled = false;
            cboMAKHOA.Enabled = false;
            txtMAPC.Enabled = false;
            //
        }
        public void loadComBoMaKhoa()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAKHOA,TENKHOA from khoa";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi= dt.NewRow();
            rowMoi["MAKHOA"] = "--";
            rowMoi["TENKHOA"] = "Chọn Khoa---";
            dt.Rows.InsertAt(rowMoi, 0);
            dt.Columns.Add("HIENTHI", typeof(string),
                        "MAKHOA + ' - ' + TENKHOA");
            cboMAKHOA.DataSource = dt;

            cboMAKHOA.DisplayMember = "HIENTHI";
            cboMAKHOA.ValueMember = "MAKHOA";

        }

        //cbomakhoaTIMKIEM
        public void loadComBoMaKhoaTIMKIEM()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAKHOA,TENKHOA from khoa";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi = dt.NewRow();
            rowMoi["MAKHOA"] = "--";
            rowMoi["TENKHOA"] = "Chọn Khoa---";
            dt.Rows.InsertAt(rowMoi, 0);
            dt.Columns.Add("HIENTHI", typeof(string),
                        "MAKHOA + ' - ' + TENKHOA");
            cboTKTHEOKHOA.DataSource = dt;

            cboTKTHEOKHOA.DisplayMember = "HIENTHI";
            cboTKTHEOKHOA.ValueMember = "MAKHOA";

        }

        //COMBO GIANGVIEN
        public void loadComBoMaGV()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAGV,HOTENGV from giangvien";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi = dt.NewRow();
            rowMoi["MAGV"] = "--";
            rowMoi["HOTENGV"] = "Chọn Giảng Viên";
            dt.Rows.InsertAt (rowMoi, 0);
            dt.Columns.Add("HIENTHI", typeof(string),
                       "MAGV + ' - ' + HOTENGV");



            cboMAGV.DataSource = dt;
            cboMAGV.DisplayMember = "HIENTHI";
            cboMAGV.ValueMember = "MAGV";
        }

        public void loadComBoGVVoiMaKhoa(string ma) {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAGV,HOTENGV from giangvien where MAKHOA=@ma";
            cmd.Parameters.AddWithValue("@ma", ma);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi = dt.NewRow();
            rowMoi["MAGV"] = "--";
            rowMoi["HOTENGV"] = "Chọn Giảng Viên";
            dt.Rows.InsertAt(rowMoi, 0);
            dt.Columns.Add("HIENTHI", typeof(string),
                       "MAGV + ' - ' + HOTENGV");



            cboMAGV.DataSource = dt;
            cboMAGV.DisplayMember = "HIENTHI";
            cboMAGV.ValueMember = "MAGV";

        }

        public void loadComBoMaLop()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MALOP,TENLOP from lop";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi = dt.NewRow();
            rowMoi["MALOP"] = "--Chọn Lớp";
            rowMoi["TENLOP"] = "Chọn Lớp";
            dt.Rows.InsertAt(rowMoi, 0);
           
            cboMALOP.DataSource = dt;
            cboMALOP.DisplayMember = "MALOP";
            cboMALOP.ValueMember = "MALOP";
        }
        public void loadComBoBoxMaLopĐKMaKhoa(string ma)
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MALOP,TENLOP from lop where MAKHOA=@ma";
            cmd.Parameters.AddWithValue("@ma", ma);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi = dt.NewRow();
            rowMoi["MALOP"] = "--";
            rowMoi["TENLOP"] = "--Chọn Lớp";
            dt.Rows.InsertAt(rowMoi, 0);

            cboMALOP.DataSource = dt;
            cboMALOP.DisplayMember = "MALOP";
            cboMALOP.ValueMember = "MALOP";
        }

        public void loadComBoHocKy()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAHK,TENHK from hocky";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi = dt.NewRow();
            rowMoi["MAHK"] = "TATCA";
            rowMoi["TENHK"] = "--Chọn Học Kỳ";
            dt.Rows.InsertAt(rowMoi, 0);
            



            cboMAHK.DataSource = dt;
            cboMAHK.DisplayMember = "TENHK";
            cboMAHK.ValueMember = "MAHK";
        }

        public void loadComBoMAMH()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAMH,TENMH from monhoc";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi = dt.NewRow();
            rowMoi["MAMH"] = "TATCA";
            rowMoi["TENMH"] = "--Chọn Môn Học";
            dt.Rows.InsertAt(rowMoi, 0);




            cboMAMH.DataSource = dt;
            cboMAMH.DisplayMember = "TENMH";
            cboMAMH.ValueMember = "MAMH";
        }
        public void loadComBoMaMHDKMaKhoa(string ma)
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAMH,TENMH from monhoc where MAKHOA=@ma";
            cmd.Parameters.AddWithValue("@ma", ma);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DataRow rowMoi = dt.NewRow();
            rowMoi["MAMH"] = "TATCA";
            rowMoi["TENMH"] = "--Chọn Môn Học";
            dt.Rows.InsertAt(rowMoi, 0);




            cboMAMH.DataSource = dt;
            cboMAMH.DisplayMember = "TENMH";
            cboMAMH.ValueMember = "MAMH";
        }
        public void loadDSPhanCong()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT pc.MAPC,gv.HOTENGV,mh.TENMH,hk.TENHK,pc.MALOP FROM phanconggiangday pc,giangvien gv,monhoc mh,hocky hk WHERE gv.MAGV=pc.MAGV and mh.MAMH=pc.MAMH and hk.MAHK=pc.MAHK";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            dsPhanCong.DataSource= dt;
            dsPhanCong.Columns["MAPC"].HeaderText = "Mã Phân Công";
            dsPhanCong.Columns["HOTENGV"].HeaderText = "Tên Giảng Viên";
            dsPhanCong.Columns["TENHK"].HeaderText = "Tên Học Kỳ";
            dsPhanCong.Columns["MALOP"].HeaderText = "Mã Lớp";

        }

        public void loadDSPhanCongVoiMaKhoa(string maKhoa)
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT pc.MAPC,gv.HOTENGV,mh.TENMH,hk.TENHK,pc.MALOP FROM phanconggiangday pc,giangvien gv,monhoc mh,hocky hk WHERE gv.MAGV=pc.MAGV and mh.MAMH=pc.MAMH and hk.MAHK=pc.MAHK and gv.MAKHOA=@makhoa";
            cmd.Parameters.AddWithValue("@makhoa", maKhoa);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            dsPhanCong.DataSource = dt;
            dsPhanCong.Columns["MAPC"].HeaderText = "Mã Phân Công";
            dsPhanCong.Columns["HOTENGV"].HeaderText = "Tên Giảng Viên";
            dsPhanCong.Columns["TENHK"].HeaderText = "Tên Học Kỳ";
            dsPhanCong.Columns["MALOP"].HeaderText = "Mã Lớp";
        }
        private void cboMAGV_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboMAKHOA_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMAKHOA.SelectedIndex == 0)
            {
                cboMAGV.Enabled = false;
                cboMAHK.Enabled = false;
                cboMALOP.Enabled = false;
                cboMAMH.Enabled = false;
                loadComBoMaGV();
                loadComBoMaLop();
                loadComBoMAMH();
                return;
                
            }
            string maKhoa=cboMAKHOA.SelectedValue.ToString();

            cboMAGV.Enabled = true;
            cboMAHK.Enabled = true;
            cboMALOP.Enabled = true;
            cboMAMH.Enabled = true;
            loadComBoGVVoiMaKhoa(maKhoa);
            loadComBoBoxMaLopĐKMaKhoa(maKhoa);
            loadComBoMaMHDKMaKhoa(maKhoa);
        }

        //kt trung maPC
        bool ktTrungMaPC(string maPC)
        {
            bool kt=false;
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAPC from phanconggiangday where MAPC=@ma";
            cmd.Parameters.AddWithValue("@ma", maPC);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            if (dt.Rows.Count > 0) {
                kt = true;
            }
            else
            {
                kt=false;
            }
            return kt;

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            string maPC=txtMAPC.Text.ToString().Trim();

            if (maPC == "")
            {
                textTonTaiMaPC.Visible = false;
                textMaPCHopLe.Visible = false;
                txtMAPC.PlaceholderText = "Nhập mã PC";
                txtMAPC.PlaceholderForeColor = System.Drawing.Color.Red;
                txtMAPC.BorderColor = System.Drawing.Color.Red;
                txtMAPC.FocusedState.BorderColor = System.Drawing.Color.Red;
                return;
            }
            if (ktTrungMaPC(maPC))
            {
                txtMAPC.BorderColor = System.Drawing.Color.Red;
                txtMAPC.FocusedState.BorderColor = System.Drawing.Color.Red;
                textTonTaiMaPC.Visible = true;
                textMaPCHopLe.Visible = false;
            }
            else
            {
                txtMAPC.BorderColor = System.Drawing.Color.Green;
                txtMAPC.FocusedState.BorderColor = System.Drawing.Color.Green;
                textTonTaiMaPC.Visible = false;
                textMaPCHopLe.Visible = true;
            }
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
                cboMAKHOA.Enabled = true;
            txtMAPC.Enabled = true;
                cboMAKHOA.SelectedIndex = 0;
            txtMAPC.Clear();
                txtMAPC.Focus();
                btnTHEM.Enabled = false;
                ktNhanNutThem = !ktNhanNutThem;
            btnLUU.Enabled = true;
            
            
            
        }

        private void btnLUU_Click(object sender, EventArgs e)
        {
            string maPC=txtMAPC.Text;
            string maGV=cboMAGV.SelectedValue.ToString();
            string maMH=cboMAMH.SelectedValue.ToString();
            string maLop = cboMALOP.SelectedValue.ToString();
            string maHK=cboMAHK.SelectedValue.ToString();

            if (ktTrungMaPC(maPC))
            {
                MessageBox.Show("Mã Phân Công Đã Tồn Tại Vui Lòng Nhập Mã Khác", "Lỗi");
                txtMAPC.Focus();
                return;
            }

            if (txtMAPC.Text == "")
            {
                MessageBox.Show("Nhập đầy thông tin Mã Phân Công", "Lỗi");
                txtMAPC.Focus();
                return;
            }
            if (cboMAGV.SelectedIndex==0)
            {
                MessageBox.Show("Vui lòng chọn Giảng Viên", "Lỗi");
                cboMAGV.Focus();
                return;
            }
            if (cboMAMH.SelectedIndex==0)
            {
                MessageBox.Show("Vui lòng chọn môn học", "Lỗi");
                cboMAMH.Focus();
                return;
            }
            if (cboMALOP.SelectedIndex==0)
            {
                MessageBox.Show("Vui lòng chọn lớp", "Lỗi");
                cboMALOP.Focus();
                return;
            }
            if (cboMAHK.SelectedIndex==0)
            {
                MessageBox.Show("Vui lòng chọn học kỳ", "Lỗi");
                cboMAHK.Focus();
                return;
            }



            MessageBox.Show(maGV);

            //
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "insert into phanconggiangday values(@mapc,@magv,@mamh,@mahk,@malop)";
            cmd.Parameters.AddWithValue("@mapc", maPC);
            cmd.Parameters.AddWithValue("@magv", maGV);
            cmd.Parameters.AddWithValue("@mamh", maMH);
            cmd.Parameters.AddWithValue("@mahk", maHK);
            cmd.Parameters.AddWithValue("@malop", maLop);
            int kq =cmd.ExecuteNonQuery();
            if(kq > 0)
            {
                btnTHEM.Enabled = true;
                btnLUU.Enabled = false;
               
                loadDSPhanCong();
                //insert maPC và masv thoe lop vào bang diem
                MySqlConnection conn2 = CSDLMYSQL.getKetNoi();
                conn2.Open();
                MySqlCommand cmd2 = new MySqlCommand();
                cmd2 = conn2.CreateCommand();
                cmd2.CommandText = "SELECT pc.MAPC ,sv.MASV FROM phanconggiangday pc,sinhvien sv WHERE pc.MALOP=sv.MALOP and pc.MALOP=@malop2 and pc.MAPC=@mapc2";
                cmd2.Parameters.AddWithValue("@malop2", maLop);
                cmd2.Parameters.AddWithValue("@mapc2", maPC);
                MySqlDataAdapter dap2= new MySqlDataAdapter();
                dap2.SelectCommand = cmd2;
                DataTable dataTable = new DataTable();
                dap2.Fill(dataTable);
                string nd = "";
                foreach( DataRow r in dataTable.Rows)
                {

                    string mapc = r["MAPC"].ToString();
                    string masv = r["MASV"].ToString();
                    themMAPCvaMASVvaoDIEM(mapc, masv);
                   
                }
                MessageBox.Show(nd);

            }



           
        }
        public void themMAPCvaMASVvaoDIEM(string mapc,string masv)
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "insert into diemsinhvien values(@mapc,@masv,0,0,0,0,'')";
            cmd.Parameters.AddWithValue("@mapc", mapc);
            cmd.Parameters.AddWithValue("@masv", masv);
            cmd.ExecuteNonQuery();
        }
        //
        public bool ktTonTaiMaPCvaMASVoDIEM(string mapc, string masv)
        {
            bool kt = false;
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "select MAPC,MASV from diemsinhvien where MAPC=@mapc AND MASV=@masv";
            cmd.Parameters.AddWithValue("@mapc", mapc);
            cmd.Parameters.AddWithValue("@masv", masv);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable tb = new DataTable();
            dap.Fill(tb);
            if (tb.Rows.Count > 0)
            {
                kt = true;
            }
            else
            {
                kt = false;
            }
            return kt;
        }

        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {
            string maLop = "CNTT24A";
            string maPC = "PC01";
            MySqlConnection conn2 = CSDLMYSQL.getKetNoi();
            conn2.Open();
            MySqlCommand cmd2 = new MySqlCommand();
            cmd2 = conn2.CreateCommand();
            cmd2.CommandText = "SELECT pc.MAPC ,sv.MASV FROM phanconggiangday pc,sinhvien sv WHERE pc.MALOP=sv.MALOP and pc.MALOP=@malop2 and pc.MAPC=@mapc2";
            cmd2.Parameters.AddWithValue("@malop2", maLop);
            cmd2.Parameters.AddWithValue("@mapc2", maPC);
            MySqlDataAdapter dap2 = new MySqlDataAdapter();
            dap2.SelectCommand = cmd2;
            DataTable dataTable = new DataTable();
            dap2.Fill(dataTable);
            string nd = "";
            foreach (DataRow r in dataTable.Rows)
            {

                string mapc = r["MAPC"].ToString();
                string masv = r["MASV"].ToString();
                if (ktTonTaiMaPCvaMASVoDIEM(mapc, masv))
                {
                    MessageBox.Show("ton tại");
                }
                else
                {
                    themMAPCvaMASVvaoDIEM(mapc, masv);
                    MessageBox.Show("Them câp nhat sinh viên than cong");
                }

            }
           
        }

        private void btnPhanCongGV_Click(object sender, EventArgs e)
        {

        }

        private void cboTKTHEOKHOA_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTKTHEOKHOA.SelectedIndex == 0)
            {
                loadDSPhanCong();
            }
            else
            {
                string makhoa = cboTKTHEOKHOA.SelectedValue.ToString();
                loadDSPhanCongVoiMaKhoa(makhoa);
            }
            
        }

        private void guna2GradientButton1_Click_1(object sender, EventArgs e)
        {
            //nut nhấn làm mooeis timg kiếm
            cboTKTHEOKHOA.SelectedIndex = 0;
            loadDSPhanCong();
        }
    }
}

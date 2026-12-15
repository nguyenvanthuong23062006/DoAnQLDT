using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Wordprocessing;
using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDaoTao
{
    public partial class FormThemSV : Form
    {
        bool coChonAnh = false;
        string duongDanAnhGoc;
        public FormThemSV()
        {
            InitializeComponent();
        }
        private void FormThemSV_Load(object sender, EventArgs e)
        {
            
            //dat dk kt masv ẩn
            textMaSVDaTonTai.Visible = false;
            textMaSVHopLe.Visible = false;

            // RADIO mac đinh 
            radGioiTinhNam.Checked = true;
            radHocPhiHT.Checked = true;

            // load combobox
            loadComBoBoxKhoa();
            loadComBoBoxMaLop();
            //MySqlConnection ketNoi = CSDLMYSQL.getKetNoi();
            //ketNoi.Open();
            //MySqlCommand cmd = new MySqlCommand();
            //cmd.Connection = ketNoi;
            //string sql = "select MALOP , TENLOP, CONCAT(MALOP, ' - ', TENLOP) AS HIENTHI from lop";
            //cmd.CommandText = sql;
            //MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            //DataTable dt = new DataTable();
            //dap.Fill(dt);
            //cboMALOP.DataSource = dt;
            //cboMALOP.DisplayMember = "HIENTHI";
            //cboMALOP.ValueMember = "MALOP";

            //labelTRUNGMA.Visible = false;

            //tạo thu muc luu anh
            loadThuMucLuuAnh();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string maSV=txtMASV.Text.ToString().Trim();
            string hoTen=txtHOTENSV.Text;
            string soDT=txtSDT.Text;
            DateTime ngaySinh = txtNGAYSINH.Value;
            string gioiTinh;
           
            if (radGioiTinhNam.Checked)
            {
                gioiTinh = radGioiTinhNam.Text;
            }
            else
            {
                gioiTinh = radGioiTinhNu.Text;
            }
            string hocPhi;
            if (radHocPhiHT.Checked)
            {
                hocPhi = radHocPhiHT.Text;
            }
            else
            {
                hocPhi= radHocPhiCHT.Text;
            }

            string anh;
            if (coChonAnh)
            {
               
                string duoiAnh = System.IO.Path.GetExtension(duongDanAnhGoc);
                string tenAnh = maSV+duoiAnh;
                string thuMucLuuAnh= System.IO.Path.Combine(Application.StartupPath, "HinhAnh" , tenAnh);
                File.Copy(duongDanAnhGoc, thuMucLuuAnh, true);
                anh =tenAnh;
            }
            else
            {
                if (radGioiTinhNam.Checked)
                {
                    anh = "avartaNAM.jpg";
                }
                else
                {
                    anh = "avartaNU.jpg";
                }
                
            }
            string diaChi=txtDIACHI.Text;
            MessageBox.Show(gioiTinh + hocPhi);
            string maLop = cboMaLop.SelectedValue.ToString();
            //MessageBox.Show(maLop);


            // THEM TÀI KHOẢN SINHVIEN VÀO BẢNG TK
            string matKhau = maSV + "ctec";

            MySqlConnection ketNoi1 = CSDLMYSQL.getKetNoi();
            ketNoi1.Open();
            MySqlCommand cmd1 = new MySqlCommand();
            cmd1.Connection = ketNoi1;
            cmd1.CommandText = "insert into taikhoan values (@tendn,@mk,@vaitro)";
            cmd1.Parameters.AddWithValue("@tendn", maSV);
            cmd1.Parameters.AddWithValue("@mk", matKhau);
            cmd1.Parameters.AddWithValue("@vaitro","sinhvien");
            cmd1.ExecuteNonQuery();









            //

            MySqlConnection ketNoi = CSDLMYSQL.getKetNoi();
            ketNoi.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = ketNoi;
            string sql = "INSERT INTO sinhvien  VALUES (@masv,@hoten,@sdt,@ngaysinh,@diachi,@gioitinh,@hocphi,@malop,@hinhanh,@tendn)";
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@masv", maSV);
            cmd.Parameters.AddWithValue("@hoten", hoTen);
            cmd.Parameters.AddWithValue("@sdt", soDT);
            cmd.Parameters.AddWithValue("@ngaysinh", ngaySinh.ToString("yyyy/MM/dd"));
            cmd.Parameters.AddWithValue("@diachi", diaChi);
            cmd.Parameters.AddWithValue("@gioitinh", gioiTinh);
            cmd.Parameters.AddWithValue("@hocphi", hocPhi);
            cmd.Parameters.AddWithValue("@malop", maLop);
            cmd.Parameters.AddWithValue("@hinhanh", anh);
            cmd.Parameters.AddWithValue("@tendn", maSV);
            cmd.ExecuteNonQuery();


            //khungAnhSV.Image = null;
            //coChonAnh = false;

            //string duoiAnh = System.IO.Path.GetExtension(duongDanAnhGoc);
            //string tenAnh = maSV + duoiAnh;

            //MessageBox.Show(tenAnh);

            //copy anh sang tgu muc HINHANH\
            //string duongDanLuuAnh =System.IO.Path.Combine(Application.StartupPath, "HinhAnh\\"+tenAnh);
            //File.Copy(duongDanAnhGoc, duongDanLuuAnh,true);
        }

        //private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        //{
        //    Guna2TextBox tb = sender as Guna2TextBox;
        //    string maSV = guna2TextBox1.Text.Trim();
        //    bool kiemTraTrung = ktTrungMa(maSV);
        //    if (kiemTraTrung)
        //    {
        //        labelTRUNGMA.Visible = true;

        //        tb.FocusedState.BorderColor = Color.Red;
        //        tb.BorderColor = Color.Red;
        //        tb.HoverState.BorderColor = Color.Red;
        //        //tb.FillColor = Color.Red;
        //    }
        //    else
        //    {
        //        labelTRUNGMA.Visible = false;

        //        tb.FocusedState.BorderColor = Color.White;
        //        tb.HoverState.BorderColor= Color.BlueViolet;
        //        //tb.FillColor= Color.White;
        //        tb.BorderColor = Color.White;

        //    }
        //}
        bool ktTrungMa(string ma)
        {
            bool kt = false;
            MySqlConnection ketNoi = CSDLMYSQL.getKetNoi();
            ketNoi.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = ketNoi;
            string sql = "select * from sinhvien where MASV=@masv";
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@masv", ma);
            MySqlDataAdapter dap= new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dataTable = new DataTable();
            dap.Fill(dataTable);
            if (dataTable.Rows.Count > 0) { 
                kt=true;

            }
            
            return kt;
        }

        private void cboMALOP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileAnh = new OpenFileDialog();
            fileAnh.Title = "Chọn Ảnh";
            fileAnh.Filter= "File ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            DialogResult kq =fileAnh.ShowDialog();
            if (kq ==DialogResult.OK)
            {
                khungAnhSV.Image=Image.FromFile(fileAnh.FileName);
                duongDanAnhGoc = fileAnh.FileName;
                khungAnhSV.SizeMode = PictureBoxSizeMode.Zoom;
                MessageBox.Show(duongDanAnhGoc);
                //dat lại gia trị coChonAnh
                coChonAnh=true;
            }
        }

        private void txtMASV_TextChanged(object sender, EventArgs e)
        {
            // nếu chưa có du lieuj thì ...
            if (txtMASV.Text == "")
            {
                textMaSVDaTonTai.Visible = false;
                textMaSVHopLe.Visible = false;
                return;
            }
            string maSV = txtMASV.Text.ToString().Trim();
            if (ktTrungMaSV(maSV))
            {
                textMaSVDaTonTai.Visible = true;
                textMaSVHopLe.Visible = false;

                txtMASV.BorderColor = System.Drawing.Color.Red;
                txtMASV.FocusedState.BorderColor = System.Drawing.Color.Red;
            }
            else
            {
                textMaSVHopLe.Visible = true;
                textMaSVDaTonTai.Visible = false;
                txtMASV.BorderColor = System.Drawing.Color.Green;
                txtMASV.FocusedState.BorderColor = System.Drawing.Color.Green;
            }
        }
        public bool ktTrungMaSV(string maKT)
        {
            bool ktTrungMa = false;
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "select MASV from sinhvien where MASV=@masv";
            cmd.Parameters.AddWithValue("@masv", maKT);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable tb = new DataTable();
            dap.Fill(tb);
            if(tb.Rows.Count > 0)
            {
                ktTrungMa = true;
            }
            else
            {
                ktTrungMa=false;
            }




            return ktTrungMa;
        }
        public bool ktKoPhaiSDT(string sdt)
        {
            bool kt=false;
            if(double.TryParse(sdt,out double s))
            {
                kt = false;
            }
            else
            {
                kt = true;
            }
            return kt;
        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.ToString().Trim();
            //if (ktKoPhaiSDT(sdt))
            //{
            //    txtSDT.BorderColor = Color.Red;
            //    txtSDT.FocusedState.BorderColor = Color.Red;
            //}
            //else
            //{
            //    txtSDT.BorderColor = Color.Green;
            //    txtSDT.FocusedState.BorderColor = Color.Green;
            //}
            if (sdt == "")
            {
                txtSDT.BorderColor = System.Drawing.Color.Cyan;
                txtSDT.FocusedState.BorderColor = System.Drawing.Color.Cyan;
                return;
            }
            if(sdt.Length !=10)
            {
                txtSDT.BorderColor = System.Drawing.Color.Red;
                txtSDT.FocusedState.BorderColor = System.Drawing.Color.Red;
            }
            else
            {
                txtSDT.BorderColor = System.Drawing.Color.Green;
                txtSDT.FocusedState.BorderColor = System.Drawing.Color.Green;
            }

        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            //kiểm tr ko cho nhap chu
           
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
        public void  loadThuMucLuuAnh()
        {
            string thuMucLuuAnh = System.IO.Path.Combine(Application.StartupPath, "HinhAnh");
            MessageBox.Show(thuMucLuuAnh);
            if (Directory.Exists(thuMucLuuAnh))
            {
                return;
            }
            Directory.CreateDirectory(thuMucLuuAnh);
        }
        public void loadComBoBoxKhoa()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "select MAKHOA,TENKHOA from khoa";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable tb = new DataTable();
            dap.Fill(tb);
            DataRow row = tb.NewRow();
            row["MAKHOA"] = "TATCA";
            row["TENKHOA"] = "Chọn Tên Khoa";
            tb.Rows.InsertAt(row, 0);
            cboKhoa.DataSource = tb;

            cboKhoa.DisplayMember = "TENKHOA";
            cboKhoa.ValueMember = "MAKHOA";

        }
        public void loadComBoBoxMaLop()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "select MALOP,TENLOP from lop ";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable tb = new DataTable();
            dap.Fill(tb);
            DataRow row = tb.NewRow();
            row["MALOP"] = "Chọn Mã Lớp";
            row["TENLOP"] = "Chọn Mã Lớp";
            tb.Rows.InsertAt(row, 0);

            cboMaLop.DataSource = tb;
            cboMaLop.DisplayMember = "MALOP";
            cboMaLop.ValueMember = "MALOP";
        }
        public void loadComBoBoxMaLopVoiDk(string maKhoa)
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "select MALOP,TENLOP from lop where MAKHOA=@maKhoa";
            cmd.Parameters.AddWithValue("@maKHoa", maKhoa);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable tb = new DataTable();
            dap.Fill(tb);
            cboMaLop.DataSource = tb;
            cboMaLop.DisplayMember = "MALOP";
            cboMaLop.ValueMember = "MALOP";

        }

        private void cboMaLop_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            
        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKhoa.SelectedIndex == 0) {
                loadComBoBoxMaLop();
                return;
            
            }
            if (cboKhoa.SelectedIndex > 0)
            {
                loadComBoBoxMaLopVoiDk(cboKhoa.SelectedValue.ToString().Trim());
            }
        }

        private void radGioiTinhNam_CheckedChanged(object sender, EventArgs e)
        {
            if (coChonAnh)
            {
                return;
            }
            if (radGioiTinhNam.Checked)
            {
                string file = System.IO.Path.Combine(Application.StartupPath, "HinhAnh", "avartaNAM.JPG");
                khungAnhSV.Image = Image.FromFile(file);
                khungAnhSV.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void radGioiTinhNu_CheckedChanged(object sender, EventArgs e)
        {
            if (coChonAnh)
            {
                return;
            }
            if (radGioiTinhNu.Checked)
            {
                string file = System.IO.Path.Combine(Application.StartupPath, "HinhAnh", "avartaNU.JPG");
                khungAnhSV.Image = Image.FromFile(file);
                khungAnhSV.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}

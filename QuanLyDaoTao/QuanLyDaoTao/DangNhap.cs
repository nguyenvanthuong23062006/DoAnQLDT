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
    public partial class DangNhap : Form
    {
        public string vaiTro;
        public DangNhap(string vaiTRo)
        {
            InitializeComponent();
            this.vaiTro= vaiTRo;
        }

        private void DangNhapAdmin_Load(object sender, EventArgs e)
        {
            if (vaiTro == "admin")
            {
                //MessageBox.Show("admin ne");


            }
            else if(vaiTro =="giangvien")
            {
                //MessageBox.Show("giangvien ne");
                logoDN.Image = Properties.Resources.gv2;
                lbTenVaiTro.Text = "Giảng Viên";

            }
            else
            {
                //MessageBox.Show("sinh vien ne");
                logoDN.Image = Properties.Resources.student;
                lbTenVaiTro.Text = "Sinh Viên";
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDN.Text.ToString().Trim();
            string matKhau=txtMK.Text.ToString().Trim();


            // neu khong nha tendn va mk
            if(string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                //MessageBox.Show("Vui lòng điền đầy đủ thông tin");
                ThongBao tb = new ThongBao("Vui Lòng Nhập Đầy Đủ Thông Tin",0);
                tb.ShowDialog();
                return;
            }

            //kt dang nhap
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "select TENDANGNHAP,MATKHAU from taikhoan where TENDANGNHAP=@tenDN AND MATKHAU=@mk AND VAITRO=@vt";
            cmd.Parameters.AddWithValue("@tenDN", tenDangNhap);
            cmd.Parameters.AddWithValue("@mk", matKhau);
            cmd.Parameters.AddWithValue("@vt", vaiTro);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                if (vaiTro == "giangvien")
                {
                    ThongBao tb = new ThongBao("Đăng Nhập Thành Công rồi nh anahahaa aa â", 1);
                    tb.ShowDialog();
                    DanhMucGiangVien gv = new DanhMucGiangVien();
                    gv.ShowDialog();
                    this.Close();

                }
                else if(vaiTro=="sinhvien")
                {
                    ThongBao tb = new ThongBao("Đăng Nhập Thành Công rồi nh anahahaa aa â",1);
                    tb.ShowDialog();
                    
                    DanhMucSinhVien sv = new DanhMucSinhVien(tenDangNhap);
                    sv.ShowDialog();
                    this.Close();
                }
                else
                {
                    ThongBao tb = new ThongBao("Đăng Nhập Thành Công rồi nh anahahaa aa â", 1);
                    tb.ShowDialog();

                    DanhMucAdmin2 ad = new DanhMucAdmin2();
                    ad.ShowDialog();
                    this.Close();
                }


            }
            else
            {
                ThongBao tbThatBai = new ThongBao("Tài Khoản hooawcj mk khong dúng",0);
                tbThatBai.ShowDialog();
            }
        }
    }
}

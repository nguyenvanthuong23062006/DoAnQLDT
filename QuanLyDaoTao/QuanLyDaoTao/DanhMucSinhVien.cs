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
    public partial class DanhMucSinhVien : Form
    {
        public string maSV;

        public DanhMucSinhVien(string maSV)
        {
            InitializeComponent();
            this.maSV = maSV;
        }

        private void ucGiangVienChiTietGiangDay1_Load(object sender, EventArgs e)
        {

        }

        private void DanhMucSinhVien_Load(object sender, EventArgs e)
        {
            layThongTinSinhVien(maSV);
            //khungAVATASV.Image = Image.FromFile("C:\\Users\\thuong\\source\\repos\\QuanLyDaoTao\\QuanLyDaoTao\\bin\\Debug\\HinhAnh\\avartaNAM.jpg");
            
            khungAVATASV.SizeMode = PictureBoxSizeMode.Zoom;

            tvTenSV.TextAlignment = ContentAlignment.MiddleCenter;

            panelNDPHAI.Controls.Add(new UCSinhVienChiTiet(maSV));
        }

        public void layThongTinSinhVien(string maSV)
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select * from sinhvien where MASV=@masv";
            cmd.Parameters.AddWithValue("@masv", maSV);
            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);

            string hoTenSV = dt.Rows[0]["HOTENSV"].ToString();
            tvTenSV.Text= hoTenSV;
            // Lấy ảnh sinh viên
            string tenAnh = dt.Rows[0]["HINHANH"].ToString();
            string duongDanAnh = Path.Combine(Application.StartupPath,"HinhAnh",tenAnh);
            if (File.Exists(duongDanAnh))
            {
                khungAVATASV.Image=Image.FromFile(duongDanAnh);
                khungAVATASV.SizeMode = PictureBoxSizeMode.Zoom;

            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult kq;
            kq=MessageBox.Show("Bạn có chắc chắn đăng xuất tài khoảng không ?","Thông Báo",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (kq == DialogResult.Yes) {
               
                //FormChinh f = new FormChinh();
                //f.Show();
                
                //ThongBao tb = new ThongBao("Đăng xuất tài khoảng thành công ",1);
                //tb.ShowDialog();

                this.Close();
            }
            
        }
    }
}

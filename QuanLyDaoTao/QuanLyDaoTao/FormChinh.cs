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
    public partial class FormChinh : Form
    {
        public FormChinh()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            DangNhap a = new DangNhap("admin");
            a.ShowDialog();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            DangNhap a = new DangNhap("giangvien");
            a.ShowDialog();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DangNhap a = new DangNhap("sinhvien");
            a.ShowDialog();
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {
            //MySqlConnection ketNoi=CSDLMYSQL.getKetNoi();
            //ketNoi.Open();
            //MySqlCommand cmd = new MySqlCommand();
            //cmd=ketNoi.CreateCommand();
            //cmd.CommandText = "select * from sinhvien";
           
            //MySqlDataAdapter dap = new MySqlDataAdapter();
            //dap.SelectCommand = cmd;
            //DataTable dt = new DataTable();
            //dap.Fill(dt);
            //guna2DataGridView1.DataSource = dt;
            //guna2DataGridView1.Columns["MASV"].HeaderText = "Mã Sinh Viên";
        }
    }
}

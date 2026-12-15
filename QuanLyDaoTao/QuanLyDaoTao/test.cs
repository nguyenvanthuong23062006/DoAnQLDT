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
    public partial class test : Form
    {
        public test()
        {
            InitializeComponent();
        }

        private void test_Load(object sender, EventArgs e)
        {
            loadDS();
            AUC n = new AUC();
            n.loadDS();
            //n.Dock = DockStyle.Fill;
            guna2Panel1.Controls.Add(n);
            //n.Dock= DockStyle.Fill;
        }
        public void loadDS()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select * from sinhvien";
            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);
            dsSV.DataSource = dt;
            dsSV.Columns["HINHANH"].Visible = false;
            //tạo cot chhuwa hinh anh
            DataGridViewImageColumn cotAnh = new DataGridViewImageColumn();
            cotAnh.Name = "ANH";
            cotAnh.HeaderText = "Hình Ảnh";
            cotAnh.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dsSV.Columns.Add(cotAnh);


            foreach (DataGridViewRow row in dsSV.Rows)
            {
                string tenAnh = row.Cells["HINHANH"].Value?.ToString();
                if (tenAnh == null)
                {
                    continue;
                }
                string duongDanAnh = Path.Combine(Application.StartupPath, "HinhAnh", tenAnh);
                if (File.Exists(duongDanAnh))
                {
                    Image img = Image.FromFile(duongDanAnh);
                    row.Cells["ANH"].Value = new Bitmap(img);

                }

            }
        }
    }
}

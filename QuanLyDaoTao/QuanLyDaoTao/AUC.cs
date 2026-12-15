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
    public partial class AUC : UserControl
    {
        public AUC()
        {
            InitializeComponent();
        }

        private void AUC_Load(object sender, EventArgs e)
        {
            loadDS();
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
            dssv.DataSource = dt;
            dssv.Columns["HINHANH"].Visible = false;
            //tạo cot chhuwa hinh anh
            DataGridViewImageColumn cotAnh = new DataGridViewImageColumn();
            cotAnh.Name = "ANH";
            cotAnh.HeaderText = "Hình Ảnh";
            cotAnh.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dssv.Columns.Add(cotAnh);


            foreach (DataGridViewRow row in dssv.Rows)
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

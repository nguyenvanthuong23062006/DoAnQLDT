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
using ClosedXML.Excel;
using System.IO;


namespace QuanLyDaoTao
{
    public partial class UCAdminSinhVien : UserControl
    {
        bool dangLoad = true;
        public UCAdminSinhVien()
        {
            InitializeComponent();
            //this.Load += UCAdminSinhVien_Load;
        }

        private void UCAdminSinhVien_Load(object sender, EventArgs e)
        {
            loadComboBoxKhoa();
            loadCboLop();
            cboGioiTinh.SelectedIndex = 0;
            cboHocPhi.SelectedIndex = 0;
            loadDsSinhVien();
            //loadDsSV2();


            // sau khi laod xong tất cả
            dangLoad = false;
        }
        public void loadComboBoxKhoa()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select MAKHOA, TENKHOA from khoa";
            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);

            // thêm 1 hàng tất cả vào đầu bảng
            DataRow dataRow = dt.NewRow();
            dataRow["MAKHOA"] = "";
            dataRow["TENKHOA"]="Tất Cả";
            dt.Rows.InsertAt(dataRow, 0);
            //
            cboKhoa.DataSource = dt;

            cboKhoa.DisplayMember = "TENKHOA";
            cboKhoa.ValueMember = "MAKHOA";

        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKhoa.SelectedIndex > 0)
            {
                //load cboLop voi dk makhoa
                loadCboLopVoiMaKhoa(cboKhoa.SelectedValue.ToString().Trim());
                
            }
            else
            {
                loadCboLop();
            }
            locDanhSach();
        }

        private void cboLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            locDanhSach();
        }
        public void loadCboLopVoiMaKhoa(string maKhoa)
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select MALOP, TENLOP from lop where MAKHOA=@makhoa";
            cmd.Parameters.AddWithValue("@makhoa", maKhoa);
            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);


            DataRow dataRow = dt.NewRow();
            dataRow["MALOP"] = "";
            dataRow["TENLOP"] = "Tất Cả";
            dt.Rows.InsertAt(dataRow, 0);


            cboLop.DataSource = dt;
            cboLop.DisplayMember = "TENLOP";
            cboLop.ValueMember = "MALOP";
        }

        public void loadCboLop()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select MALOP, TENLOP from lop";
            
            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);


            DataRow dataRow = dt.NewRow();
            dataRow["MALOP"] = "";
            dataRow["TENLOP"] = "Tất Cả";
            dt.Rows.InsertAt(dataRow, 0);


            cboLop.DataSource = dt;
            cboLop.DisplayMember = "TENLOP";
            cboLop.ValueMember = "MALOP";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        public void loadDsSinhVien()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "select * from sinhvien";
            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);
            dsSinhVien.DataSource = dt;
            dsSinhVien.Columns["HINHANH"].Visible = false;
            //tạo cot chhuwa hinh anh
            //DataGridViewImageColumn cotAnh = new DataGridViewImageColumn();
            //cotAnh.Name = "ANH";
            //cotAnh.HeaderText = "Hình Ảnh";
            //dsSinhVien.Columns.Add(cotAnh);

            //cotAnh.DefaultCellStyle.NullValue = null;
            //dsSinhVien.Columns["ANH"].Width = 100;
            //dsSinhVien.RowTemplate.Height = 100;




            //cotAnh.ImageLayout = DataGridViewImageCellLayout.Zoom;
            //dsSinhVien.Columns["ANH"].ValueType = typeof(Image);


            dsSinhVien.Columns["MASV"].Width = 50;
            dsSinhVien.Columns["HOTENSV"].Width = 150;
            dsSinhVien.Columns["DIACHI"].Width = 80;
            dsSinhVien.Columns["GIOITINH"].Width = 60;
            dsSinhVien.Columns["SDT"].Width = 80;
            dsSinhVien.Columns["HOCPHI"].Width = 100;
            dsSinhVien.Columns["NGAYSINH"].Width = 80;
            dsSinhVien.Columns["MALOP"].Width = 100;

            DataGridViewButtonColumn btnSua = new DataGridViewButtonColumn();
            btnSua.Name = "SUA";
            btnSua.Text = "Sửa";
            btnSua.HeaderText = "Thao Tác";
            btnSua.UseColumnTextForButtonValue = true;
            btnSua.FlatStyle = FlatStyle.Flat;
            //btnSua.Width = 80;
            dsSinhVien.Columns.Add(btnSua);

            dsSinhVien.Columns["SUA"].Width = 50;

            DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn();
            btnXoa.Name = "XOA";
            btnXoa.Text = "Xóa";
            btnXoa.HeaderText = "Thao Tác";
            btnXoa.UseColumnTextForButtonValue = true;
            btnXoa.FlatStyle = FlatStyle.Flat;
            //btnXoa.Width = 80;
            dsSinhVien.Columns.Add(btnXoa);

            dsSinhVien.Columns["XOA"].Width = 50;

            dsSinhVien.Columns["SUA"].DisplayIndex =
    dsSinhVien.Columns.Count - 2;
            dsSinhVien.Columns["XOA"].DisplayIndex =
    dsSinhVien.Columns.Count - 1;

            //int i = 0;
            //foreach(DataRow r in dt.Rows)
            //{
            //    string tenAnh = r["HINHANH"].ToString();
            //    if (string.IsNullOrEmpty(tenAnh))
            //    {
            //        continue;
            //    }
            //    MessageBox.Show(tenAnh);
            //    string duongDanAnh = Path.Combine(Application.StartupPath, "HinhAnh", tenAnh);
            //    if (File.Exists(duongDanAnh))
            //    {
            //        Image img = Image.FromFile(duongDanAnh);
            //        dsSinhVien.Rows[i].Cells["ANH"].Value = new Bitmap(img);

            //    }
            //    i++;
            //}
            
            //duyet qua cac dong de load hinh ảnh
            //foreach (DataGridViewRow row in dsSinhVien.Rows)
            //{
            //    string tenAnh = row.Cells["HINHANH"].Value?.ToString();
            //    if (tenAnh == null)
            //    {
            //        continue;
            //    }
            //    string duongDanAnh = Path.Combine(Application.StartupPath, "HinhAnh", tenAnh);
            //    if (File.Exists(duongDanAnh))
            //    {
            //        Image img = Image.FromFile(duongDanAnh);
            //        row.Cells["ANH"].Value = new Bitmap(img);

            //    }

            //}
        }

        //public void loadDsSV2()
        //{
        //    MySqlConnection conn = CSDLMYSQL.getKetNoi();
        //    conn.Open();
        //    MySqlCommand cmd = conn.CreateCommand();
        //    cmd.CommandText = "select * from sinhvien";
        //    MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
        //    DataTable dt = new DataTable();
        //    dap.Fill(dt);
        //    dsSinhVien.DataSource = dt;
        //    dsSinhVien.Columns["HINHANH"].Visible = false;
        //    //tạo cot chhuwa hinh anh
        //    DataGridViewImageColumn cotAnh = new DataGridViewImageColumn();
        //    cotAnh.Name = "ANH";
        //    cotAnh.HeaderText = "Hình Ảnh";
        //    cotAnh.ImageLayout = DataGridViewImageCellLayout.Zoom;
        //    dsSinhVien.Columns.Add(cotAnh);


        //    foreach (DataGridViewRow row in dsSinhVien.Rows)
        //    {
        //        string tenAnh = row.Cells["HINHANH"].Value?.ToString();
        //        if (tenAnh == null)
        //        {
        //            continue;
        //        }
        //        string duongDanAnh = Path.Combine(Application.StartupPath, "HinhAnh", tenAnh);
        //        if (File.Exists(duongDanAnh))
        //        {
        //            Image img = Image.FromFile(duongDanAnh);
        //            row.Cells["ANH"].Value = new Bitmap(img);

        //        }

        //    }
        //}

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dsSinhVien.DataSource;

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel Files|*.xlsx";
            save.FileName = "DanhSach.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws =wb.Worksheets.Add(dt, "DanhSach");
                    // co dãn theo nd
                    ws.Columns().AdjustToContents();
                    //
                    wb.SaveAs(save.FileName);
                }
                ThongBao tb = new ThongBao("Xuất File Thành Công Rooif Nha",1);
                
                tb.ShowDialog();
                //MessageBox.Show("Xuất Excel thành công!","Thành Công",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
        // loc danh sách vói combobox duoc chon
        public void  locDanhSach() {

            if (dangLoad)
            {
                return;
            }
            string dieuKien = "";
            if (cboKhoa.SelectedIndex == 0)
            {
                if (dieuKien != "")
                {
                    dieuKien += " AND ";
                }
                dieuKien += " 1=1 ";
            }
            if (cboLop.SelectedIndex == 0) {
                if (dieuKien != "")
                {
                    dieuKien += " AND ";
                }
                dieuKien += " 1=1 ";
            }
            // kt có chọn KHoa không
            if(cboKhoa.SelectedIndex > 0)
            {
                if(dieuKien != "")
                {
                    dieuKien += " AND ";
                }
                dieuKien += " K.MAKHOA = @maKHoa ";
            }
            //kt co chon lop
            if (cboLop.SelectedIndex > 0)
            {
                if (dieuKien != "")
                {
                    dieuKien += " AND ";
                }
                dieuKien += " SV.MALOP = @maLop ";
            }
            // kt có chọn giới tính
            if (cboGioiTinh.SelectedIndex > 0)
            {
                if (dieuKien != "")
                {
                    dieuKien += " AND ";
                }
                dieuKien += " SV.GIOITINH = @gioiTinh ";
            }
            //kt co chon tình trang hoc phí
            if (cboHocPhi.SelectedIndex > 0)
            {
                if (dieuKien != "")
                {
                    dieuKien += " AND ";
                }
                dieuKien += " SV.HOCPHI = @hocPhi ";
            }

            string sql = "SELECT SV.*,K.TENKHOA from sinhvien SV,lop L , khoa K where L.MALOP=SV.MALOP AND L.MAKHOA=K.MAKHOA AND"  + dieuKien;
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            MySqlCommand cmd = new MySqlCommand(sql);
            cmd.Connection = conn;
            if (cboKhoa.SelectedIndex > 0)
            {
                cmd.Parameters.AddWithValue("@maKhoa",cboKhoa.SelectedValue.ToString());
            }
            if (cboLop.SelectedIndex > 0)
            {
                cmd.Parameters.AddWithValue("@maLop", cboLop.SelectedValue.ToString());
            }
            if (cboGioiTinh.SelectedIndex > 0)
            {
                cmd.Parameters.AddWithValue("@gioiTinh", cboGioiTinh.SelectedItem.ToString());
            }
            if (cboHocPhi.SelectedIndex > 0)
            {
                cmd.Parameters.AddWithValue("@hocPhi", cboHocPhi.SelectedItem.ToString());
            }

            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);
            dsSinhVien.DataSource = dt;
            dsSinhVien.Columns["MASV"].Width = 50;

            dsSinhVien.Columns["XOA"].DisplayIndex =
    dsSinhVien.Columns.Count - 1;
            dsSinhVien.Columns["SUA"].DisplayIndex =
    dsSinhVien.Columns.Count - 2;


            //MessageBox.Show(sql);

        }

        private void cboGioiTinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            locDanhSach();
        }

        private void cboHocPhi_SelectedIndexChanged(object sender, EventArgs e)
        {
            locDanhSach();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            cboKhoa.SelectedIndex = 0;
            cboLop.SelectedIndex = 0;
            cboGioiTinh.SelectedIndex = 0;
            cboHocPhi.SelectedIndex = 0;
        }

        private void guna2Button3_Click_1(object sender, EventArgs e)
        {
            cboKhoa.SelectedIndex = 0;
            cboLop.SelectedIndex = 0;
            cboGioiTinh.SelectedIndex = 0;
            cboHocPhi.SelectedIndex = 0;
        }

        private void dsSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dsSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewRow rowDuocChon = dsSinhVien.Rows[e.RowIndex];
            if (rowDuocChon.IsNewRow) {
                MessageBox.Show("dm");
            
            }
            string tenCot = dsSinhVien.Columns[e.ColumnIndex].Name;
            
            //MessageBox.Show(tenCot);
            if (tenCot == "SUA")
            {
                MessageBox.Show("Thuc hien Sua");

                string masv = rowDuocChon.Cells["MASV"].Value.ToString();
                string hotensv = rowDuocChon.Cells["HOTENSV"].Value.ToString();
                string sdt = rowDuocChon.Cells["SDT"].Value.ToString();
                string diachi = rowDuocChon.Cells["DIACHI"].Value.ToString();
                string gioitinh = rowDuocChon.Cells["GIOITINH"].Value.ToString();
                DateTime ngaysinh = DateTime.Parse(rowDuocChon.Cells["NGAYSINH"].Value.ToString());
                string malop = rowDuocChon.Cells["MALOP"].Value.ToString();
                //string tenkhoa = rowDuocChon.Cells["MAKHOA"].Value.ToString();
                //MessageBox.Show(masv + hotensv + sdt + gioitinh);
                FormCapNhatSinhVien sv = new FormCapNhatSinhVien(masv, hotensv, gioitinh, sdt, diachi, ngaysinh, malop);
                sv.Show();

                return;
              
            }
            if(tenCot == "XOA")
            {
                MessageBox.Show("Thuc hien Xoa");
                return;
            }
        }
    }
}

using ClosedXML.Excel;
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
    public partial class UCAdminGiangVien : UserControl
    {
        bool dangLoad = true;
        public UCAdminGiangVien()
        {
            InitializeComponent();
        }

        private void UCAdminGiangVien_Load(object sender, EventArgs e)
        {
            loadDSGiangVien();
            loadComBoBoxMAKHOA();

            dangLoad = false;
        }
        // LOAD DANH SÁCH GIẢNG VIÊN
        public void loadDSGiangVien()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT gv.MAGV, gv.HOTENGV,gv.SDT,gv.EMAIL,gv.CHUCVU,k.TENKHOA FROM giangvien gv,khoa k WHERE gv.MAKHOA=k.MAKHOA";
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            
            DSGiangVien.DataSource= dt;
            DSGiangVien.Columns["MAGV"].HeaderText = "Mã Giảng Viên";
            DSGiangVien.Columns["HOTENGV"].HeaderText = "Họ Và tên";
            DSGiangVien.Columns["SDT"].HeaderText = "Số Điện Thoại";
            DSGiangVien.Columns["EMAIL"].HeaderText = "Email Giảng Viên";
            DSGiangVien.Columns["CHUCVU"].HeaderText = "Chức Vụ";
            DSGiangVien.Columns["TENKHOA"].HeaderText = "Tên Khoa";

            DSGiangVien.Columns["MAGV"].Width = 100;
            


        }

        private void DSGiangVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewRow rowDuocChon = DSGiangVien.Rows[e.RowIndex];
            if (rowDuocChon.IsNewRow)
            {
                return;
            }
            txtMAGV.Text = rowDuocChon.Cells["MAGV"].Value.ToString();
            txtHOTEN.Text = rowDuocChon.Cells["HOTENGV"].Value.ToString();
            txtEMAIL.Text = rowDuocChon.Cells["EMAIL"].Value.ToString();
            txtCHUCVU.Text = rowDuocChon.Cells["CHUCVU"].Value.ToString();
            txtSDT.Text = rowDuocChon.Cells["SDT"].Value.ToString();
            txtKHOA.Text = rowDuocChon.Cells["TENKHOA"].Value.ToString();

        }

        private void txtTIMKIEM_TextChanged(object sender, EventArgs e)
        {
            string noiDungTim=txtTIMKIEM.Text.Trim();
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT gv.MAGV, gv.HOTENGV,gv.SDT,gv.EMAIL,gv.CHUCVU,k.TENKHOA FROM giangvien gv,khoa k WHERE gv.MAKHOA=k.MAKHOA AND ( gv.MAGV LIKE @ndTIM OR gv.HOTENGV LIKE @ndTIM )";
            cmd.Parameters.AddWithValue("@ndTIM", "%" + noiDungTim + "%");
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DSGiangVien.DataSource = dt;

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            //lam moi
            txtMAGV.Clear();
            txtHOTEN.Clear();
            txtEMAIL.Clear();
            txtCHUCVU.Clear();
            txtKHOA.Clear();
            txtSDT.Clear();

            loadDSGiangVien();
        }

        private void guna2GradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
        //
        public void loadComBoBoxMAKHOA()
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

            DataRow r = dt.NewRow();
            r["MAKHOA"] = "TATCA";
            r["TENKHOA"] = "Tất Cả";
            dt.Rows.InsertAt(r, 0);
            cbMAKHOATIMKIEM.DataSource = dt;
            cbMAKHOATIMKIEM.DisplayMember = "TENKHOA";
            cbMAKHOATIMKIEM.ValueMember = "MAKHOA";
            cbMAKHOATIMKIEM.SelectedIndex = 0;

        }

        private void cbMAKHOATIMKIEM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoad)
            {
                return;
            }
            if (cbMAKHOATIMKIEM.SelectedIndex == 0)
            {
                loadDSGiangVien();
                return;
            }
            string maKhoa=cbMAKHOATIMKIEM.SelectedValue.ToString();

            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = new MySqlCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT gv.MAGV, gv.HOTENGV,gv.SDT,gv.EMAIL,gv.CHUCVU,k.TENKHOA FROM giangvien gv,khoa k WHERE gv.MAKHOA=k.MAKHOA AND k.MAKHOA=@mk";
            cmd.Parameters.AddWithValue("@mk",maKhoa);
            MySqlDataAdapter dap = new MySqlDataAdapter();
            dap.SelectCommand = cmd;
            DataTable dt = new DataTable();
            dap.Fill(dt);
            DSGiangVien.DataSource = dt;

        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable) DSGiangVien.DataSource;

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel Files|*.xlsx";
            save.FileName = "DanhSachGiangVien.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add(dt, "DanhSach");
                    // co dãn theo nd
                    ws.Columns().AdjustToContents();
                    //
                    wb.SaveAs(save.FileName);
                }
                ThongBao tb = new ThongBao("Xuất File Thành Công Rooif Nha", 1);

                tb.ShowDialog();
                //MessageBox.Show("Xuất Excel thành công!","Thành Công",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
    }
}

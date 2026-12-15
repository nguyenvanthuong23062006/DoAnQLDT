using Guna.UI2.WinForms;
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
    public partial class FormNhapDiem : Form
    {
        public string maPC;
        public string maLOP;
        public FormNhapDiem(string mapc, string malop)
        {
            InitializeComponent();
            this.maPC = mapc;
            this.maLOP = malop;
        }

        private void FormNhapDiem_Load(object sender, EventArgs e)
        {
            loadDanhSachLopHoc();
        }
        public void loadDanhSachLopHoc()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT PC.MAPC,GV.HOTENGV,mh.TENMH,SV.MASV,PC.MALOP,SV.HOTENSV,D.DIEMCOT1,D.DIEMCOT2,D.DIEMTHI,D.DIEMTB,D.XEPLOAI FROM phanconggiangday PC,giangvien GV,sinhvien SV,diemsinhvien d,monhoc mh WHERE GV.MAGV=PC.MAGV AND SV.MALOP=PC.MALOP AND D.MAPC=PC.MAPC and D.MASV=SV.MASV AND PC.MAMH=mh.MAMH AND PC.MAPC=@mapc";
            cmd.Parameters.AddWithValue("@mapc", maPC);
            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);
            dsNhapDiemSV.DataSource = dt;

            dsNhapDiemSV.Columns["DIEMTHI"].DefaultCellStyle.Alignment
                =DataGridViewContentAlignment.MiddleCenter;
            dsNhapDiemSV.Columns["DIEMCOT1"].DefaultCellStyle.Alignment
                = DataGridViewContentAlignment.MiddleCenter;
            dsNhapDiemSV.Columns["DIEMCOT2"].DefaultCellStyle.Alignment
                = DataGridViewContentAlignment.MiddleCenter;
            dsNhapDiemSV.Columns["DIEMTB"].DefaultCellStyle.Alignment
                = DataGridViewContentAlignment.MiddleCenter;


            //không cho chon các cot mapc ten gv....
            dsNhapDiemSV.Columns["MAPC"].ReadOnly = true;
            dsNhapDiemSV.Columns["HOTENGV"].ReadOnly = true;
            dsNhapDiemSV.Columns["TENMH"].ReadOnly = true;
            dsNhapDiemSV.Columns["MASV"].ReadOnly = true;
            dsNhapDiemSV.Columns["HOTENSV"].ReadOnly = true;
            dsNhapDiemSV.Columns["MALOP"].ReadOnly = true;
            dsNhapDiemSV.Columns["DIEMTB"].ReadOnly = true;
            dsNhapDiemSV.Columns["XEPLOAI"].ReadOnly = true;

            dsNhapDiemSV.Columns["DIEMCOT1"].DefaultCellStyle.BackColor = Color.LightYellow;
            foreach (DataGridViewRow row in dsNhapDiemSV.Rows)
            {
                row.Cells["DIEMCOT1"].Style.BackColor = Color.LightYellow;
                row.Cells["DIEMCOT2"].Style.BackColor = Color.LightYellow;
                row.Cells["DIEMTHI"].Style.BackColor = Color.LightYellow;
            }


            //them cot 1
            //        DataGridViewTextBoxColumn cotDiem1 = new DataGridViewTextBoxColumn();
            //        cotDiem1.HeaderText = "Điểm Cột 1";
            //        cotDiem1.Name = "COT1";
            //        cotDiem1.ReadOnly = false;
            //        //cotDiem1.ValueType = typeof(double);
            //        dsNhapDiemSV.Columns.Add(cotDiem1);
            //        //cot 2
            //        DataGridViewTextBoxColumn cotDiem2 = new DataGridViewTextBoxColumn();
            //        cotDiem2.HeaderText = "Điểm Cột 2";
            //        cotDiem2.Name = "COT2";
            //        cotDiem2.ReadOnly = false;
            //        dsNhapDiemSV.Columns.Add(cotDiem2);

            //        DataGridViewTextBoxColumn cotDiemThi = new DataGridViewTextBoxColumn();
            //        cotDiemThi.HeaderText = "Điểm Thi";
            //        cotDiemThi.Name = "DIEMTHI";
            //        cotDiemThi.ReadOnly = false;
            //        dsNhapDiemSV.Columns.Add(cotDiemThi);


            //        dsNhapDiemSV.Columns["COT1"].DefaultCellStyle.Alignment =
            //DataGridViewContentAlignment.MiddleCenter;
            //        dsNhapDiemSV.Columns["COT2"].DefaultCellStyle.Alignment =
            //DataGridViewContentAlignment.MiddleCenter;
            //dsNhapDiemSV.Columns["DIEMCOT1"].DefaultCellStyle.BackColor = Color.LightYellow;

            //DataGridViewTextBoxColumn colDiem = new DataGridViewTextBoxColumn();

            //colDiem.Name = "DIEM";
            //colDiem.HeaderText = "Điểm";
            //colDiem.DataPropertyName = "DIEMCOT1";
            //colDiem.ValueType = typeof(double);

            //colDiem.DefaultCellStyle.BackColor = Color.LightYellow;
            //colDiem.DefaultCellStyle.ForeColor = Color.Black;

            //colDiem.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            //colDiem.DefaultCellStyle.SelectionForeColor = Color.Black;

            //dsNhapDiemSV.Columns.Add(colDiem);
            //dsNhapDiemSV.Columns["DIEM"].ReadOnly = false;
            //dsNhapDiemSV.Columns["DIEM"].DefaultCellStyle.Alignment =
            //    DataGridViewContentAlignment.MiddleCenter;
        }

        private void dsNhapDiemSV_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            string tenCot = dsNhapDiemSV.Columns[dsNhapDiemSV.CurrentCell.ColumnIndex].Name;
            TextBox tb = e.Control as TextBox;
            if (tenCot == "DIEMCOT1" || tenCot=="DIEMCOT2" || tenCot=="DIEMTHI")
            {
                tb.KeyPress -= txt_KeyPress;
                tb.KeyPress += txt_KeyPress;
            }
            else
            {
                tb.KeyPress -= txt_KeyPress;
            }

        }
        public void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dsNhapDiemSV_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // KHI NHẬP ĐIÊM THI DIEMTB TU DONG CAP NHAT VÀ XEP LAOAI
            if (e.RowIndex < 0)
            {
                return;
            }
            string tenCot = dsNhapDiemSV.Columns[e.ColumnIndex].Name;
            if(tenCot=="DIEMCOT1" || tenCot=="DIEMCOT2" || tenCot == "DIEMTHI")
            {
                DataGridViewRow row = dsNhapDiemSV.Rows[e.RowIndex];

                // nếu không nhập vào gia trị thì set = 0 
                if (string.IsNullOrEmpty(row.Cells["DIEMCOT1"].Value.ToString()))
                {
                    row.Cells["DIEMCOT1"].Value = 0;
                    return;
                }
                if (string.IsNullOrEmpty(row.Cells["DIEMCOT2"].Value.ToString()))
                {
                    row.Cells["DIEMCOT2"].Value = 0;
                    return;
                }
                if (string.IsNullOrEmpty(row.Cells["DIEMTHI"].Value.ToString()))
                {
                    row.Cells["DIEMTHI"].Value = 0;
                    return;
                }

                double diem1 = double.Parse(row.Cells["DIEMCOT1"].Value.ToString());
                double diem2 = double.Parse(row.Cells["DIEMCOT2"].Value.ToString());
                double diemThi = double.Parse(row.Cells["DIEMTHI"].Value.ToString());
                double tong= diem1 + diem2 + (diemThi * 2);
                double diemTB = tong / 4;

                row.Cells["DIEMTB"].Value= Math.Round(diemTB,2);
                //xếp loại

                if (diemTB > 9)
                {
                    row.Cells["XEPLOAI"].Value = "Xuất Xắc";
                }
                else if (diemTB > 8)
                {
                    row.Cells["XEPLOAI"].Value = "Giỏi";
                }
                else if (diemTB > 7) {
                    row.Cells["XEPLOAI"].Value = "Khá";

                }
                else if (diemTB >=5){
                    row.Cells["XEPLOAI"].Value = "Trung Bình";

                }
                else
                {
                    row.Cells["XEPLOAI"].Value = "Yếu";
                }
            }

        }
        //LUU DIEM VAOD CSDL
        //LUU DIEM VAOD CSDL
        //LUU DIEM VAOD CSDL

        private void btnLUUDIEMTATCA_Click(object sender, EventArgs e)
        {
            foreach(DataGridViewRow row in dsNhapDiemSV.Rows)
            {
                string maPC = row.Cells["MAPC"].Value.ToString();
                string maSV = row.Cells["MASV"].Value.ToString();
                string xepLoai= row.Cells["XEPLOAI"].Value.ToString();

                double diemCot1 = double.Parse(row.Cells["DIEMCOT1"].Value.ToString());
                double diemCot2 = double.Parse(row.Cells["DIEMCOT2"].Value.ToString());
                double diemThi = double.Parse(row.Cells["DIEMTHI"].Value.ToString());
                double diemTb= double.Parse(row.Cells["DIEMTB"].Value.ToString());

                capNhatDiem(maPC,maSV, xepLoai,diemCot1,diemCot2,diemThi,diemTb);


            }
            MessageBox.Show("Cập ntc");
        }

        public void capNhatDiem(string maPC, string maSV, string xepLoai, double d1, double d2, double dt, double dTB) {

            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "update diemsinhvien set DIEMCOT1=@d1,DIEMCOT2=@d2,DIEMTHI=@dT,DIEMTB=@dTB,XEPLOAI=@xL where MAPC=@mapc and MASV=@masv";
            cmd.Parameters.AddWithValue("@mapc", maPC);
            cmd.Parameters.AddWithValue("@masv", maSV);
            cmd.Parameters.AddWithValue("@d1", d1);
            cmd.Parameters.AddWithValue("@d2", d2);
            cmd.Parameters.AddWithValue("@dT", dt);
            cmd.Parameters.AddWithValue("@dTB", dTB);
            cmd.Parameters.AddWithValue("@xL", xepLoai);
            cmd.ExecuteNonQuery();
        }

        

    }
}

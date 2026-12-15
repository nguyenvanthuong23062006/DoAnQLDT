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
    public partial class UCGiangVienChiTietGiangDay : UserControl
    {
        public string maGV="TT07";
        public UCGiangVienChiTietGiangDay()
        {
            InitializeComponent();
        }

        private void UCGiangVienChiTietGiangDay_Load(object sender, EventArgs e)
        {
            laodDSChiTiet();
        }
        public void laodDSChiTiet()
        {
            MySqlConnection conn = CSDLMYSQL.getKetNoi();
            conn.Open();
            MySqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT pc.MAPC,gv.HOTENGV,mh.TENMH,hk.TENHK,pc.MALOP FROM phanconggiangday pc , giangvien gv,monhoc mh ,hocky hk WHERE pc.MAGV=gv.MAGV and pc.MAMH=mh.MAMH and hk.MAHK=pc.MAHK and pc.MAGV=@magv";
            cmd.Parameters.AddWithValue("@magv", maGV);
            MySqlDataAdapter dap = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            dap.Fill(dt);
            dsPCChiTiet.DataSource = dt;
            dsPCChiTiet.Columns["MAPC"].Width = 70;
            DataGridViewButtonColumn btnSua = new DataGridViewButtonColumn();
            btnSua.Name = "LOAD";
            btnSua.Text = "Load SD Lớp";
            btnSua.HeaderText = "Thao Tác";
            btnSua.UseColumnTextForButtonValue = true;
            //btnSua.FlatStyle = FlatStyle.Flat;
            //btnSua.Width = 80;
            dsPCChiTiet.Columns.Add(btnSua);

            //dsPCChiTiet.Columns["SUA"].Width = 50;

            DataGridViewButtonColumn btnXoa = new DataGridViewButtonColumn();
            btnXoa.Name = "NHAPDIEM";
            btnXoa.Text = "Nhập Điểm";
            btnXoa.HeaderText = "Thao Tác";
            btnXoa.UseColumnTextForButtonValue = true;

            //btnXoa.FlatStyle = FlatStyle.System;
            //btnXoa.Width = 80;
            dsPCChiTiet.Columns.Add(btnXoa);

            //dsPCChiTiet.Columns[""].Width = 50;

    //        dsPCChiTiet.Columns["SUA"].DisplayIndex =
    //dsPCChiTiet.Columns.Count - 2;
    //        dsPCChiTiet.Columns["XOA"].DisplayIndex =
    //dsPCChiTiet.Columns.Count - 1;

        }

        private void dsPCChiTiet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow rowDuocChon = dsPCChiTiet.Rows[e.RowIndex];
            if (rowDuocChon.IsNewRow)
            {
                return;
            }
            MessageBox.Show(rowDuocChon.Cells["TENMH"].Value.ToString());
            DataGridViewColumn cotDuocChon = dsPCChiTiet.Columns[e.ColumnIndex];
            string maPC = rowDuocChon.Cells["MAPC"].Value.ToString();
            string maLop = rowDuocChon.Cells["MALOP"].Value.ToString();
            //MessageBox.Show(cotDuocChon.Name);

            if (cotDuocChon.Name == "NHAPDIEM")
            {
                MessageBox.Show("thuc bie  hap diem");
                FormNhapDiem nhapDiem = new FormNhapDiem(maPC,"b");
                nhapDiem.ShowDialog();
                return;
            }
            if (cotDuocChon.Name == "LOAD")
            {
                MessageBox.Show("Thuc hiem load ds");

                capNhatDanhSach(maPC,maLop);
                return;
            }

        }

        public void capNhatDanhSach(string mapc,string malop)
        {
            
            MySqlConnection conn2 = CSDLMYSQL.getKetNoi();
            conn2.Open();
            MySqlCommand cmd2 = new MySqlCommand();
            cmd2 = conn2.CreateCommand();
            cmd2.CommandText = "SELECT pc.MAPC ,sv.MASV FROM phanconggiangday pc,sinhvien sv WHERE pc.MALOP=sv.MALOP and pc.MALOP=@malop2 and pc.MAPC=@mapc2";
            cmd2.Parameters.AddWithValue("@malop2", malop);
            cmd2.Parameters.AddWithValue("@mapc2", mapc);
            MySqlDataAdapter dap2 = new MySqlDataAdapter();
            dap2.SelectCommand = cmd2;
            DataTable dataTable = new DataTable();
            dap2.Fill(dataTable);
            string nd = "";
            foreach (DataRow r in dataTable.Rows)
            {

                string maPC2 = r["MAPC"].ToString();
                string maSV2 = r["MASV"].ToString();
                if (ktTonTaiMAPCvaMASV(maPC2, maSV2))
                {
                    MessageBox.Show("ton tại");
                }
                else
                {
                    themMAPCvaMASVvaoDIEM(maPC2, maSV2);
                    MessageBox.Show("Them câp nhat sinh viên than cong");
                }

            }
        }
        //kt TonTAi 
        public bool ktTonTaiMAPCvaMASV(string mapc,string masv)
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
        //them vào bangDiemsv
        public void themMAPCvaMASVvaoDIEM(string mapc, string masv)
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
    }
}

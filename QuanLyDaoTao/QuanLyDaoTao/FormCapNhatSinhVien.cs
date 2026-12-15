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
    public partial class FormCapNhatSinhVien : Form
    {
       public string maSV;
        public string hoTenSV;
        public string gioiTinh;
        public string soDienThoai;
        public string diaChi;
        public DateTime ngaySinh;
        public string maLop;
        public string tenKhoa;


        public FormCapNhatSinhVien(string maSV,string hoTenSV,string gioiTinh,string soDienThoai,string diaChi,DateTime ngaySinh,string maLop)
        {
            InitializeComponent();
            this.maSV = maSV;
            this.hoTenSV = hoTenSV;
            this.gioiTinh = gioiTinh;
            this.soDienThoai = soDienThoai;
            this.diaChi = diaChi;
            this.ngaySinh = ngaySinh;
            this.maLop = maLop;
            
        }

        private void FormCapNhatSinhVien_Load(object sender, EventArgs e)
        {

            loadSinhVienCapNhat();
        }
        public void loadSinhVienCapNhat()
        {
            txtMASV.Text = maSV;
            txtHOTENSV.Text = hoTenSV;
            txtSDT.Text = soDienThoai;
            txtNGAYSINH.Value=ngaySinh;
            txtDIACHI.Text = diaChi;
            if (gioiTinh == "Nam")
            {
                radGTNAM.Checked = true;
            }
            else
            {
                radGTNU.Checked = true;
                
            }
            
        }
    }
}

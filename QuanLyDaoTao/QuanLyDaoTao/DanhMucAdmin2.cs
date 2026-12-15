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
    public partial class DanhMucAdmin2 : Form
    {
        //UCAdminSinhVien sv1;
        public DanhMucAdmin2()
        {
            InitializeComponent();
        }

        private void DanhMucAdmin2_Load(object sender, EventArgs e)
        {
            
        }

        private void ucAdminSinhVien1_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            panelNoiDungPhai.Controls.Clear();
            UCAdminGiangVien gv = new UCAdminGiangVien();
            panelNoiDungPhai.Controls.Add(gv);
        }

        private void btnSinhVien_Click(object sender, EventArgs e)
        {
            panelNoiDungPhai.Controls.Clear();
            UCAdminSinhVien sv = new UCAdminSinhVien();

            sv.Dock = DockStyle.Fill;
            panelNoiDungPhai.Controls.Add(sv);
        }

        private void ucAdminSinhVien1_Load_1(object sender, EventArgs e)
        {

        }

       

        private void btnPhanCongGV_Click(object sender, EventArgs e)
        {
            panelNoiDungPhai.Controls.Clear();
            UCAdminPhanCongGV pc = new UCAdminPhanCongGV();
            panelNoiDungPhai.Controls.Add(pc);
        }
    }
}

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
    public partial class DanhMucGiangVien : Form
    {
        public DanhMucGiangVien()
        {
            InitializeComponent();
        }

        private void DanhMucGiangVien_Load(object sender, EventArgs e)
        {
            UCGiangVienChiTietGiangDay gv = new UCGiangVienChiTietGiangDay();
            panelNDPhai.Controls.Add(gv);
            gv.Dock = DockStyle.Fill;
        }
    }
}

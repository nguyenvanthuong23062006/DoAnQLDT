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
    public partial class ThongBao : Form
    {
        string tieuDe;
        int maTrangThai;
        public ThongBao(string title,int maTrangThai)
        {
            InitializeComponent();
            this.tieuDe = title;
            this.maTrangThai = maTrangThai;

        }

        private void ThongBao_Load(object sender, EventArgs e)
        {
            ndThongBao.Text = tieuDe;
            if (maTrangThai == 0)
            {
                lgTrangThai.Image = Properties.Resources.thatbai;
            }
            else
            {
                lgTrangThai.Image = Properties.Resources.thanhcong;
            }
            //ndThongBao.TextAlignment = ContentAlignment.MiddleCenter;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

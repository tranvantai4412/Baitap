using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai01
{
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }

        private void Bai3_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
            switch (btnSoNguyen.TabIndex)
            {
                case 0:
                    txtKetQua.Text = "Không";
                    break;
                case 1:
                    txtKetQua.Text = "Một";
                    break;
                case 2:
                    txtKetQua.Text = "Hai";
                    break;
                case 3:
                    txtKetQua.Text = "Ba";
                    break;
                case 4:
                    txtKetQua.Text = "Bốn";
                    break;
                case 5:
                    txtKetQua.Text = "Năm";
                    break;
                case 6:
                    txtKetQua.Text = "Sáu";
                    break;
                case 7:
                    txtKetQua.Text = "Bảy";
                    break;
                case 8:
                    txtKetQua.Text = "Tám";
                    break;
                case 9:
                    txtKetQua.Text = "Chín";
                    break;

            }
        }

        private void banThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            btnSoNguyen.Text = "";
            txtKetQua.Text = "";
        }
    }
}

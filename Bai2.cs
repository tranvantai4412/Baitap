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
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            if (txtSothunhat.Text == "" || txtSothuhai.Text == "" || txtSothuba.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đúng số nguyên!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                int so1 = int.Parse(txtSothunhat.Text);
                int so2 = int.Parse(txtSothuhai.Text);
                int so3 = int.Parse(txtSothuba.Text);


                int max = so1;
                int min = so1;

                if (so2 > max) max = so2;
                if (so3 > max) max = so3;

                if (so2 < min) min = so2;
                if (so3 < min) min = so3;


                txtMax.Text = max.ToString();
                txtMin.Text = min.ToString();
            }
        }

        private void banThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSothunhat.Text = "";
            txtSothuhai.Text = "";
            txtSothuba.Text = "";
            txtMin.Text = "";
            txtMax.Text = "";
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

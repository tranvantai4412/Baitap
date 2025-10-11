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
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a, b;
            int sum = 0;
            if (!int.TryParse(txtSoA.Text, out a) || !int.TryParse(txtSoB.Text, out b))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                return;
            }
            else
            {
                sum = a + b;
            }
            txtKetQua.Text = sum.ToString();
        }
    }
}

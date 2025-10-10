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
    public partial class Bai5 : Form
    {
        public Bai5()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void cboLuaChon_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            if(cboLuaChon.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng lựa chọn cách tính!");
                return;
            }
            int a, b;
            if (cboLuaChon.SelectedIndex == 0)
            {
               
                if (!int.TryParse(txtSoA.Text, out a) || !int.TryParse(txtSoB.Text, out b))
                {
                    MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                    return;
                }

                int x = a - b;

                if (x <= 0)
                {
                    MessageBox.Show("Hiệu A - B phải lớn hơn 0 để in bảng cửu chương!");
                    return;
                }

                for (int i = 1; i <= 10; i++)
                {
                   int  kq = x * i;

                    // Tạo chuỗi kết quả của một dòng
                    string line = x.ToString() + " x " + i.ToString() + " = " + kq.ToString();
                    txtKetQua.AppendText(line + Environment.NewLine);
                }
            }
            else if (cboLuaChon.SelectedIndex == 1)
            {

                if (!int.TryParse(txtSoA.Text, out a) || !int.TryParse(txtSoB.Text, out b))
                {
                    MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                    return;
                }

                int x = a - b;

                if (x <= 0)
                {
                    MessageBox.Show("Giai thừa A - B phải lớn hơn 0 để tính!");
                    return;
                }
                int Giaithua = 1;
                for (int i = x; i > 0; i--)
                {
                    Giaithua *= i;
                }
                int sum = 0;
                for(int i =  1; i <= b; i++)
                {
                    sum += (int)Math.Pow(a, i);
                }
                txtKetQua.Clear();
                txtKetQua.AppendText("(A - B)! = " + Giaithua + Environment.NewLine);
                txtKetQua.AppendText("A^1 + A^2 + A^B = " + sum + Environment.NewLine);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSoA.Text = "";
            txtSoB.Text = "";
            txtKetQua.Text = "";
        }

        private void banThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

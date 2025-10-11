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
    public partial class Bai3_1 : Form
    {
        public Bai3_1()
        {
            InitializeComponent();
        }

        private void txtKetQua_Click(object sender, EventArgs e)
        {

        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
            int input;
            if (!int.TryParse(txtSoNguyen.Text, out input))
            {
                MessageBox.Show(" Vui lòng nhập đúng số nguyên");
                return;
            }

            if (input < 0 || input > 999999999999)
            {
                MessageBox.Show("Vui lòng nhập số nguyên có tối đa 12 chữ số và lớn 0!");
                return;
            }

            if (input == 0)
            {
                lblKetQua.Text = "Không";
                return;
            }

            lblKetQua.Text = DocSoTien(input);
        }

        private string DocSoTien(long number)
        {
            string[] donviNhom = { "", "nghìn", "triệu", "tỷ" };

            List<string> result = new List<string>();
            int i = 0;

            while (number > 0)
            {
                int group = (int)(number % 1000);
                if (group > 0)
                {
                    string groupText = DocBaSo(group);
                    if (!string.IsNullOrEmpty(donviNhom[i]))
                        groupText += " " + donviNhom[i];
                    result.Insert(0, groupText);
                }
                number /= 1000;
                i++;
            }

            return string.Join(", ", result).Trim();
        }

        // Đọc một nhóm 3 chữ số
        private string DocBaSo(int number)
        {
            string[] so = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

            int tram = number / 100;
            int chuc = (number / 10) % 10;
            int donvi = number % 10;

            List<string> result = new List<string>();

            if (tram > 0)
            {
                result.Add(so[tram] + " trăm");
            }

            if (chuc > 1)
            {
                result.Add(so[chuc] + " mươi");
                if (donvi == 1) result.Add("mốt");
                else if (donvi == 5) result.Add("lăm");
                else if (donvi > 0) result.Add(so[donvi]);
            }
            else if (chuc == 1)
            {
                result.Add("mười");
                if (donvi == 5) result.Add("lăm");
                else if (donvi > 0) result.Add(so[donvi]);
            }
            else if (chuc == 0 && donvi > 0)
            {
                if (tram > 0) result.Add("linh");
                if (donvi == 5 && tram > 0) result.Add("lăm");
                else result.Add(so[donvi]);
            }

            return string.Join(" ", result);
        }

        private void banThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSoNguyen.Text = "";
            lblKetQua.Text = "";
        }

        private void Bai3_1_Load(object sender, EventArgs e)
        {

        }
    }
}

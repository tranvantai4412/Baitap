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
    public partial class Bai8 : Form
    {
        public Bai8()
        {
            InitializeComponent();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            if (lstMonAn.Items.Count == 0)
            {
                MessageBox.Show("Danh sách rỗng! Vui lòng thêm món ăn.");
                return;
            }

            int index = rnd.Next(0, lstMonAn.Items.Count);
            string ketQua = lstMonAn.Items[index].ToString();

            txtKetQua.Text = ketQua;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string mon = txtMonAn.Text.Trim();

            if (string.IsNullOrEmpty(mon))
            {
                MessageBox.Show("Vui lòng nhập món ăn!");
                return;
            }

            lstMonAn.Items.Add(mon);
            txtMonAn.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lstMonAn.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!");
                return;
            }

            lstMonAn.Items.RemoveAt(lstMonAn.SelectedIndex);
        }

        private void banThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

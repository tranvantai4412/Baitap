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
    public partial class Bai4 : Form
    {
        public Bai4()
        {
            InitializeComponent();
        }

        // Thông tin phim: tên phim -> (giá chuẩn, danh sách phòng)
        Dictionary<string, (int gia, List<int> phong)> dsPhim = new Dictionary<string, (int, List<int>)>
        { 
            { "Đào, phở và piano", (45000, new List<int>{1,2,3}) },
            { "Mai", (100000, new List<int>{2,3}) },
            { "Gặp lại chị bầu", (70000, new List<int>{1}) },
            { "Tarot", (90000, new List<int>{3}) }
        };

        // Quản lý ghế đã bán: phòng -> danh sách ghế
        Dictionary<int, HashSet<string>> gheDaBan = new Dictionary<int, HashSet<string>>
        {
            {1, new HashSet<string>()},
            {2, new HashSet<string>()},
            {3, new HashSet<string>()}
        };

        private int TinhGiaVe(string ghe, int giaChuan)
        {
            // Vé vớt
            if (ghe == "A1" || ghe == "A5" || ghe == "C1" || ghe == "C5")
                return giaChuan / 4;
            // Vé VIP
            else if (ghe == "B2" || ghe == "B3" || ghe == "B4")
                return giaChuan * 2;
            // Vé thường
            else
                return giaChuan;
        }

        private void cboPhim_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            // Cập nhật phòng chiếu theo phim
            cboPhong.Items.Clear();
            var phim = cboPhim.SelectedItem.ToString();
            foreach (var p in dsPhim[phim].phong)
            {
                cboPhong.Items.Add("Phòng " + p);
            }
        }

        private void cboPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            clbGhe.Items.Clear();
            int phong = int.Parse(cboPhong.SelectedItem.ToString().Split(' ')[1]);

            string[] ghe = { "A1","A2","A3","A4","A5",
                     "B1","B2","B3","B4","B5",
                     "C1","C2","C3","C4","C5" };

            foreach (var g in ghe)
            {
                if (gheDaBan[phong].Contains(g))
                    clbGhe.Items.Add(g + " (Đã bán)", false);
                else
                    clbGhe.Items.Add(g, false);
            }
        }

        private void btnMua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (cboPhim.SelectedIndex == -1 || cboPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn phim và phòng chiếu!");
                return;
            }

            string phim = cboPhim.SelectedItem.ToString();
            int giaChuan = dsPhim[phim].gia;
            int phong = int.Parse(cboPhong.SelectedItem.ToString().Split(' ')[1]);

            List<string> gheChon = new List<string>();
            int tongTien = 0;

            for (int i = 0; i < clbGhe.Items.Count; i++)
            {
                if (clbGhe.GetItemChecked(i))
                {
                    string ghe = clbGhe.Items[i].ToString();
                    if (ghe.Contains("Đã bán"))
                    {
                        MessageBox.Show("Ghế đã bán!");
                        continue; // bỏ qua ghế đã bán
                    }
                    gheChon.Add(ghe);
                    tongTien += TinhGiaVe(ghe, giaChuan);

                    // Đánh dấu ghế đã bán
                    gheDaBan[phong].Add(ghe);
                }
            }

            if (gheChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!");
                return;
            }

            // Xuất kết quả
            txtKetQua.AppendText("Khách hàng: " + txtHoTen.Text + Environment.NewLine);
            txtKetQua.AppendText("Phim: " + phim + Environment.NewLine);
            txtKetQua.AppendText("Phòng: " + phong + Environment.NewLine);
            txtKetQua.AppendText("Ghế: " + string.Join(", ", gheChon) + Environment.NewLine);
            txtKetQua.AppendText("Tổng tiền: " + tongTien.ToString("N0") + "đ" + Environment.NewLine);
            txtKetQua.AppendText("---------------------------------" + Environment.NewLine);

            // Reload lại danh sách ghế
            cboPhong_SelectedIndexChanged(null, null);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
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

        // Quản lý khách mua vé: tên khách -> danh sách (phòng, số vé)
        Dictionary<string, (int phong, int soVe)> khachDaMua = new Dictionary<string, (int, int)>();

        private int TinhGiaVe(string ghe, int giaChuan)
        {
            if (ghe == "A1" || ghe == "A5" || ghe == "C1" || ghe == "C5")
                return giaChuan / 4; // Vé vớt
            else if (ghe == "B2" || ghe == "B3" || ghe == "B4")
                return giaChuan * 2; // Vé VIP
            else
                return giaChuan; // Vé thường
        }

        private void cboPhim_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            // Khi chọn phim mới, reset dữ liệu mua vé
            khachDaMua.Clear();
            foreach (var key in gheDaBan.Keys.ToList())
                gheDaBan[key].Clear();

            //txtKetQua.Clear();
            cboPhong.Items.Clear();
            clbGhe.Items.Clear();

            // Cập nhật danh sách phòng
            var phim = cboPhim.SelectedItem.ToString();
            foreach (var p in dsPhim[phim].phong)
            {
                cboPhong.Items.Add("Phòng " + p);
            }
        }

        private void cboPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhong.SelectedIndex == -1) return;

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
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (cboPhim.SelectedIndex == -1 || cboPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn phim và phòng chiếu!");
                return;
            }

            string tenKhach = txtHoTen.Text.Trim();
            string phim = cboPhim.SelectedItem.ToString();
            int giaChuan = dsPhim[phim].gia;
            int phong = int.Parse(cboPhong.SelectedItem.ToString().Split(' ')[1]);

            List<string> gheChon = new List<string>();
            int tongTien = 0;

            // Đếm số ghế được chọn
            for (int i = 0; i < clbGhe.Items.Count; i++)
            {
                if (clbGhe.GetItemChecked(i))
                {
                    string ghe = clbGhe.Items[i].ToString();
                    if (ghe.Contains("Đã bán"))
                    {
                        MessageBox.Show("Ghế đã bán!");
                        return;
                    }

                    gheChon.Add(ghe);
                }
            }

            if (gheChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!");
                return;
            }

            // Kiểm tra giới hạn vé
            if (khachDaMua.ContainsKey(tenKhach))
            {
                var (phongCu, soVeCu) = khachDaMua[tenKhach];

                if (phongCu != phong)
                {
                    MessageBox.Show("Bạn không thể mua vé ở hai phòng khác nhau trong cùng 1 phim!");
                    return;
                }

                // Cộng dồn số vé
                khachDaMua[tenKhach] = (phong, soVeCu + gheChon.Count);
            }
            else
            {
                if (gheChon.Count > 2)
                {
                    MessageBox.Show("Không thể mua quá 2 vé!");
                    return;
                }

                khachDaMua[tenKhach] = (phong, gheChon.Count);
            }

            // Tính tiền và đánh dấu ghế
            foreach (var ghe in gheChon)
            {
                gheDaBan[phong].Add(ghe);
                tongTien += TinhGiaVe(ghe, giaChuan);
            }

            // Xuất kết quả
            txtKetQua.AppendText("Khách hàng: " + tenKhach + Environment.NewLine);
            txtKetQua.AppendText("Phim: " + phim + Environment.NewLine);
            txtKetQua.AppendText("Phòng: " + phong + Environment.NewLine);
            txtKetQua.AppendText("Ghế: " + string.Join(", ", gheChon) + Environment.NewLine);
            txtKetQua.AppendText("Tổng tiền: " + tongTien.ToString("N0") + "đ" + Environment.NewLine);
            txtKetQua.AppendText("---------------------------------" + Environment.NewLine);

            // Cập nhật lại danh sách ghế
            cboPhong_SelectedIndexChanged(null, null);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

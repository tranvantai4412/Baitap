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
    public partial class Bai7 : Form
    {
        public Bai7()
        {
            InitializeComponent();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            string input = txtNhap.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập dữ liệu!");
                return;
            }

            // 2. Tách chuỗi theo dấu phẩy
            string[] parts = input.Split(',');

            if (parts.Length < 2)
            {
                MessageBox.Show("Sai định dạng! Phải có họ tên và ít nhất 1 điểm.");
                return;
            }

            // 3. Lấy họ tên
            string hoTen = parts[0].Trim();

            // 4. Lấy danh sách điểm, kiểm tra hợp lệ
            List<double> diem = new List<double>();
            bool valid = true;

            for (int i = 1; i < parts.Length; i++)
            {
                double d;
                if (!double.TryParse(parts[i].Trim(), out d))
                {
                    valid = false;
                    break;
                }
                diem.Add(d);
            }

            if (!valid)
            {
                MessageBox.Show("Sai định dạng điểm. Vui lòng nhập số thực hợp lệ!");
                return;
            }

            // 5. Xóa TextBox kết quả cũ
            txtKetQua.Clear();

            // 6. Xuất họ tên
            txtKetQua.AppendText("Họ và tên: " + hoTen + Environment.NewLine);

            // 7. Xuất danh sách điểm
            for (int i = 0; i < diem.Count; i++)
            {
                txtKetQua.AppendText("Môn " + (i + 1).ToString() + ": " + diem[i].ToString() + "   ");
                if ((i + 1) % 5 == 0) txtKetQua.AppendText(Environment.NewLine); // xuống dòng sau 5 môn
            }
            txtKetQua.AppendText(Environment.NewLine);

            // 8. Tính điểm trung bình
            double diemTB = diem.Average();
            txtKetQua.AppendText("Điểm trung bình: " + diemTB.ToString("0.00") + Environment.NewLine);

            // 9. Tìm môn cao nhất, thấp nhất
            double diemCaoNhat = diem.Max();
            double diemThapNhat = diem.Min();
            txtKetQua.AppendText("Điểm cao nhất: " + diemCaoNhat + Environment.NewLine);
            txtKetQua.AppendText("Điểm thấp nhất: " + diemThapNhat + Environment.NewLine);

            // 10. Số môn đậu (>=5), không đậu (<5)
            int monDau = diem.Count(d => d >= 5);
            int monKhongDau = diem.Count - monDau;
            txtKetQua.AppendText("Số môn đậu: " + monDau + ", Không đậu: " + monKhongDau + Environment.NewLine);

            // 11. Xếp loại sinh viên theo ĐTB và ràng buộc
            string xeploai = "";
            if (diemTB >= 8 && diem.All(d => d >= 6.5)) xeploai = "Giỏi";
            else if (diemTB >= 6.5 && diem.All(d => d >= 5)) xeploai = "Khá";
            else if (diemTB >= 5 && diem.All(d => d >= 3.5)) xeploai = "Trung bình";
            else if (diemTB >= 3.5 && diem.All(d => d >= 2)) xeploai = "Yếu";
            else xeploai = "Kém";

            txtKetQua.AppendText("Xếp loại: " + xeploai);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtNhap.Text = "";
            txtKetQua.Text = "";
        }

        private void banThoat_Click(object sender, EventArgs e)
        {
            Close();    
        }
    }
}

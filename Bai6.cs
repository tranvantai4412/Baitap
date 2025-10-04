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
    public partial class Bai6 : Form
    {
        public Bai6()
        {
            InitializeComponent();
        }

        private void Bai6_Load(object sender, EventArgs e)
        {

        }
        private void banThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            int ngay, thang, nam;

            if (!int.TryParse(txtNgay.Text, out ngay) ||
                !int.TryParse(txtThang.Text, out thang) ||
                !int.TryParse(txtNam.Text, out nam))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                return;
            }

            // Kiểm tra giá trị hợp lệ của ngày và tháng
            if (thang < 1 || thang > 12 || ngay < 1 || ngay > 31)
            {
                MessageBox.Show("Ngày hoặc tháng không hợp lệ!");
                return;
            }

            string cungHoangDao = "";

            switch (thang)
            {
                case 1:
                    if (ngay <= 19) cungHoangDao = "Bảo Bình";
                    else cungHoangDao = "Ma Kết";
                    break;
                case 2:
                    if (ngay <= 20) cungHoangDao = "Song Ngư";
                    else cungHoangDao = "Bảo Bình";
                    break;
                case 3:
                    if (ngay <= 20) cungHoangDao = "Song Ngư";
                    else cungHoangDao = "Bạch Dương";
                    break;
                case 4:
                    if (ngay <= 20) cungHoangDao = "Bạch Dương";
                    else cungHoangDao = "Kim Ngưu";
                    break;
                case 5:
                    if (ngay <= 21) cungHoangDao = "Kim Ngưu";
                    else cungHoangDao = "Song Tử";
                    break;
                case 6:
                    if (ngay <= 21) cungHoangDao = "Song Tử";
                    else cungHoangDao = "Cự Giải";
                    break;
                case 7:
                    if (ngay <= 22) cungHoangDao = "Cự Giải";
                    else cungHoangDao = "Sư Tử";
                    break;
                case 8:
                    if (ngay <= 22) cungHoangDao = "Sư Tử";
                    else cungHoangDao = "Xử Nữ";
                    break;
                case 9:
                    if (ngay <= 23) cungHoangDao = "Xử Nữ";
                    else cungHoangDao = "Thiên Bình";
                    break;
                case 10:
                    if (ngay <= 23) cungHoangDao = "Thiên Bình";
                    else cungHoangDao = "Thần Nông";
                    break;
                case 11:
                    if (ngay <= 21) cungHoangDao = "Thần Nông";
                    else cungHoangDao = "Nhân Mã";
                    break;
                case 12:
                    if (ngay <= 20) cungHoangDao = "Nhân Mã";
                    else cungHoangDao = "Ma Kết";
                    break;
            }

            txtKetQua.Text = cungHoangDao;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtKetQua.Text = "";
            txtNgay.Text = "";
            txtThang.Text = "";
            txtNam.Text = "";
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmPhieuNhap : Form
    {
        private TextBox txtGhiChu;
        private Button btnLuu;
        PhieuNhap obj = new PhieuNhap();

        public frmPhieuNhap() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Text = "Phiếu Nhập Hàng";
            this.Size = new Size(400, 200);

            Label lbl = new Label() { Text = "Ghi chú nhập:", Location = new Point(30, 30) };
            txtGhiChu = new TextBox() { Location = new Point(130, 27), Width = 200 };

            btnLuu = new Button() { Text = "Lưu Phiếu Nhập", Location = new Point(130, 70), Width = 150, Height = 40 };
            btnLuu.Click += (s, e) => {
                obj.ThemPhieuNhap(frmMain.tenDNMain, txtGhiChu.Text);
                MessageBox.Show("Đã tạo phiếu nhập kho!");
                this.Close();
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txtGhiChu);
            this.Controls.Add(btnLuu);
        }
    }
}
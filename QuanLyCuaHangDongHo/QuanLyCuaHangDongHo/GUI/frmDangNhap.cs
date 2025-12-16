using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmDangNhap : Form
    {
                private TextBox txtTenDN;
        private TextBox txtMK;
        private Button btnDangNhap;
        private Button btnThoat;
        private Label lblUser;
        private Label lblPass;

        DangNhap dn = new DangNhap();

        public frmDangNhap()
        {
            InitializeUI();

        }

        private void InitializeUI()
        {
            this.Text = "Đăng Nhập Hệ Thống";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblUser = new Label() { Text = "Tên đăng nhập:", Location = new Point(30, 40), AutoSize = true };
            txtTenDN = new TextBox() { Location = new Point(140, 35), Width = 200 };

            lblPass = new Label() { Text = "Mật khẩu:", Location = new Point(30, 80), AutoSize = true };
            txtMK = new TextBox() { Location = new Point(140, 75), Width = 200, PasswordChar = '*' };

            btnDangNhap = new Button() { Text = "Đăng nhập", Location = new Point(140, 130), Size = new Size(90, 35) };
            btnThoat = new Button() { Text = "Thoát", Location = new Point(250, 130), Size = new Size(90, 35) };

                        btnDangNhap.Click += BtnDangNhap_Click;
            btnThoat.Click += (s, e) => { Application.Exit(); };

                        this.Controls.Add(lblUser); this.Controls.Add(txtTenDN);
            this.Controls.Add(lblPass); this.Controls.Add(txtMK);
            this.Controls.Add(btnDangNhap); this.Controls.Add(btnThoat);
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            string u = txtTenDN.Text.Trim();
            string p = txtMK.Text.Trim();

            if (dn.KiemTraDangNhap(u, p))
            {
                MessageBox.Show("Đăng nhập thành công!");
                frmMain.tenDNMain = u;

                                if (this.MdiParent != null)
                {
                    ((frmMain)this.MdiParent).QuyenDangNhap(true);
                }
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai thông tin đăng nhập!");
            }
        }
    }
}
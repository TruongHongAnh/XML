using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmDoiMatKhau : Form
    {
                private TextBox txtMatKhauCu;
        private TextBox txtMatKhauMoi;
        private TextBox txtNhapLai;
        private Button btnDongY;
        private Button btnThoat;

                DoiMatKhau logic = new DoiMatKhau();

        public frmDoiMatKhau()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
                        this.Text = "Đổi Mật Khẩu";
            this.Size = new Size(400, 260);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;             this.MaximizeBox = false;
            this.BackColor = Color.White;

                        Label lblTitle = new Label()
            {
                Text = "ĐỔI MẬT KHẨU",
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Blue,
                Height = 40
            };
            this.Controls.Add(lblTitle);

                                    this.Controls.Add(MakeLabel("Mật khẩu cũ:", 30, 50));
            txtMatKhauCu = MakePassBox(140, 47);

                        this.Controls.Add(MakeLabel("Mật khẩu mới:", 30, 90));
            txtMatKhauMoi = MakePassBox(140, 87);

                        this.Controls.Add(MakeLabel("Nhập lại mới:", 30, 130));
            txtNhapLai = MakePassBox(140, 127);

                        btnDongY = new Button() { Text = "Đồng ý", Location = new Point(80, 170), Width = 90, Height = 35, BackColor = Color.Gold };
            btnThoat = new Button() { Text = "Thoát", Location = new Point(190, 170), Width = 90, Height = 35, BackColor = Color.WhiteSmoke };

                        btnDongY.Click += BtnDongY_Click;
            btnThoat.Click += (s, e) => this.Close();

            this.Controls.Add(txtMatKhauCu);
            this.Controls.Add(txtMatKhauMoi);
            this.Controls.Add(txtNhapLai);
            this.Controls.Add(btnDongY);
            this.Controls.Add(btnThoat);
        }

                private void BtnDongY_Click(object sender, EventArgs e)
        {
            string user = frmMain.tenDNMain;             string passOld = txtMatKhauCu.Text;
            string passNew = txtMatKhauMoi.Text;
            string passConfirm = txtNhapLai.Text;

                        if (passOld == "" || passNew == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

                        if (passNew != passConfirm)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Lỗi");
                txtNhapLai.Clear();
                txtNhapLai.Focus();
                return;
            }

                        if (logic.KiemTraMK(user, passOld))
            {
                                logic.Doi(user, passNew);
                MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.");

                                this.Close();
                            }
            else
            {
                MessageBox.Show("Mật khẩu cũ không chính xác!", "Lỗi");
                txtMatKhauCu.SelectAll();
                txtMatKhauCu.Focus();
            }
        }

                private Label MakeLabel(string text, int x, int y)
        {
            return new Label() { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9) };
        }

                private TextBox MakePassBox(int x, int y)
        {
            return new TextBox() { Location = new Point(x, y), Width = 180, PasswordChar = '*' };         }
    }
}
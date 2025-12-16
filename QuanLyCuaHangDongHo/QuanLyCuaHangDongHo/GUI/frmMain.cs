using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmMain : Form
    {
                private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong, mnuNhanSu, mnuKinhDoanh, mnuChamCong, mnuBaoCao, mnuTroGiup, mnuChuyenDoi;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblHoTen;
        private Panel pnlWelcome;
        private Label lblWelcomeTitle, lblUserRole;

        HeThong HT = new HeThong();
        Main M = new Main();
        public static string tenDNMain = "";

        public frmMain() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ CỬA HÀNG ĐỒNG HỒ";
            this.WindowState = FormWindowState.Maximized;
            this.IsMdiContainer = true;
            this.BackColor = Color.WhiteSmoke;

                        menuStrip1 = new MenuStrip();
            menuStrip1.BackColor = Color.Gold;
            menuStrip1.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                        mnuHeThong = new ToolStripMenuItem("Hệ thống");
            mnuHeThong.DropDownItems.Add("Đăng nhập", null, (s, e) => MoFormDangNhap());
            mnuHeThong.DropDownItems.Add("Đổi mật khẩu", null, (s, e) => MoFormCon(new frmDoiMatKhau()));
            mnuHeThong.DropDownItems.Add("-");
            mnuHeThong.DropDownItems.Add("Đăng xuất", null, (s, e) => DangXuat());
            mnuHeThong.DropDownItems.Add("Thoát", null, (s, e) => Application.Exit());

                        mnuNhanSu = new ToolStripMenuItem("Quản lý nhân sự");
            mnuNhanSu.DropDownItems.Add("Hồ sơ Nhân viên", null, (s, e) => MoFormCon(new frmNhanVien()));
            mnuNhanSu.DropDownItems.Add("Tài khoản đăng nhập", null, (s, e) => MoFormCon(new frmTaiKhoan()));

                        mnuKinhDoanh = new ToolStripMenuItem("Kinh doanh");
            mnuKinhDoanh.DropDownItems.Add("Danh mục Đồng hồ", null, (s, e) => MoFormCon(new frmDongHo()));
            mnuKinhDoanh.DropDownItems.Add("Nhà cung cấp", null, (s, e) => MoFormCon(new frmNhaCungCap()));
            mnuKinhDoanh.DropDownItems.Add("-");
            mnuKinhDoanh.DropDownItems.Add("Bán hàng (Hóa đơn)", null, (s, e) => MoFormCon(new frmHoaDon()));
            mnuKinhDoanh.DropDownItems.Add("Nhập hàng (Phiếu nhập)", null, (s, e) => MoFormCon(new frmPhieuNhap()));

                        mnuChamCong = new ToolStripMenuItem("Chấm công");
            mnuChamCong.Click += (s, e) => MoFormCon(new frmChamCong());

                        mnuChuyenDoi = new ToolStripMenuItem("Chuyển đổi dữ liệu");
            mnuChuyenDoi.DropDownItems.Add("Từ SQL-XML", null, (s, e) => { if (CheckLogin()) { HT.TaoXML(); MessageBox.Show("Đã tạo XML!"); } });
            mnuChuyenDoi.DropDownItems.Add("Từ XML-SQL", null, (s, e) => { if (CheckLogin()) { HT.CapNhapSQL(); MessageBox.Show("Đã cập nhật SQL!"); } });

                        mnuTroGiup = new ToolStripMenuItem("Trợ giúp");
            mnuTroGiup.Click += (s, e) => MessageBox.Show("Đồ án Môn XML - Nhóm ABC");

            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuNhanSu, mnuKinhDoanh, mnuChamCong, mnuChuyenDoi, mnuTroGiup });
            this.MainMenuStrip = menuStrip1;
            this.Controls.Add(menuStrip1);

                        statusStrip1 = new StatusStrip();
            lblHoTen = new ToolStripStatusLabel("...");
            statusStrip1.Items.Add(lblHoTen);
            this.Controls.Add(statusStrip1);

                        pnlWelcome = new Panel() { Dock = DockStyle.Left, Width = 250, BackColor = Color.WhiteSmoke, Padding = new Padding(10) };
            Label lblHeader = new Label() { Text = "Thông tin người dùng", Dock = DockStyle.Top, Font = new Font("Arial", 10, FontStyle.Underline), Height = 25 };
            lblUserRole = new Label() { Text = "...", Dock = DockStyle.Top, ForeColor = Color.Gray, Height = 25 };
            lblWelcomeTitle = new Label() { Text = "...", Dock = DockStyle.Top, Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.Blue, Height = 40 };
            pnlWelcome.Controls.AddRange(new Control[] { lblWelcomeTitle, lblUserRole, lblHeader });
            this.Controls.Add(pnlWelcome);

            this.MdiChildActivate += (s, e) => { pnlWelcome.Visible = (this.ActiveMdiChild == null); };
            this.Load += (s, e) => { QuyenDangNhap(false); MoFormDangNhap(); };
        }

        public void QuyenDangNhap(bool isLogin)
        {
            mnuNhanSu.Enabled = isLogin;
            mnuKinhDoanh.Enabled = isLogin;
            mnuChamCong.Enabled = isLogin;
            mnuChuyenDoi.Enabled = isLogin;

            if (isLogin)
            {
                string ten = M.HoTen(tenDNMain);
                lblHoTen.Text = "User: " + tenDNMain;
                lblWelcomeTitle.Text = ten;
                lblUserRole.Text = "Đang hoạt động";
            }
            else
            {
                lblHoTen.Text = "Chưa đăng nhập";
                lblWelcomeTitle.Text = "";
                lblUserRole.Text = "";
            }
        }

        private bool CheckLogin()
        {
            if (tenDNMain == "") { MessageBox.Show("Vui lòng đăng nhập!"); return false; }
            return true;
        }
        private void DangXuat() { tenDNMain = ""; foreach (Form f in this.MdiChildren) f.Close(); QuyenDangNhap(false); MoFormDangNhap(); }
        private void MoFormDangNhap()
        {
            foreach (Form f in this.MdiChildren) { if (f is frmDangNhap) { f.Activate(); return; } }
            new frmDangNhap() { MdiParent = this }.Show();
        }
        private void MoFormCon(Form f)
        {
            if (!CheckLogin()) return;
            f.MdiParent = this; f.StartPosition = FormStartPosition.CenterScreen; f.Show();
        }
    }
}
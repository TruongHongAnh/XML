using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmTaiKhoan : Form
    {
        private TextBox txtMa, txtPass;
        private ComboBox cbbQuyen;
        private DataGridView dgv;
        private Button btnThem, btnSua, btnXoa;
        FileXml Fxml = new FileXml();

        public frmTaiKhoan() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Text = "Quản Lý Tài Khoản Đăng Nhập";
            this.Size = new Size(800, 500);
            this.BackColor = Color.White;

            Label lblTitle = new Label() { Text = "TÀI KHOẢN NHÂN VIÊN", Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Blue, Height = 50 };
            this.Controls.Add(lblTitle);

            Panel pnl = new Panel() { Dock = DockStyle.Top, Height = 120, BackColor = Color.AliceBlue };

            pnl.Controls.Add(MakeLabel("Mã NV:", 50, 30));
            txtMa = MakeTextBox(110, 27, 150);

            pnl.Controls.Add(MakeLabel("Mật khẩu:", 300, 30));
            txtPass = MakeTextBox(370, 27, 150);

            pnl.Controls.Add(MakeLabel("Quyền:", 550, 30));
            cbbQuyen = new ComboBox() { Location = new Point(600, 27), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbbQuyen.Items.Add("1 - Quản lý");
            cbbQuyen.Items.Add("2 - Nhân viên");
            cbbQuyen.SelectedIndex = 1;

            int btnY = 70;
            btnThem = MakeButton("Cấp TK", 200, btnY, Color.White);
            btnSua = MakeButton("Đổi Pass", 300, btnY, Color.White);
            btnXoa = MakeButton("Xóa TK", 400, btnY, Color.White);

            btnThem.Click += (s, e) => {
                string q = cbbQuyen.SelectedIndex == 0 ? "1" : "2";
                string xml = "<TaiKhoan><MaNhanVien>" + txtMa.Text + "</MaNhanVien><MatKhau>" + txtPass.Text + "</MatKhau><Quyen>" + q + "</Quyen></TaiKhoan>";
                Fxml.Them("TaiKhoan.xml", xml); LoadData();
            };
            btnSua.Click += (s, e) => {
                string q = cbbQuyen.SelectedIndex == 0 ? "1" : "2";
                string xml = "<MaNhanVien>" + txtMa.Text + "</MaNhanVien><MatKhau>" + txtPass.Text + "</MatKhau><Quyen>" + q + "</Quyen>";
                Fxml.Sua("TaiKhoan.xml", "TaiKhoan", "MaNhanVien", txtMa.Text, xml); LoadData();
            };
            btnXoa.Click += (s, e) => { Fxml.Xoa("TaiKhoan.xml", "TaiKhoan", "MaNhanVien", txtMa.Text); LoadData(); };

            pnl.Controls.AddRange(new Control[] { txtMa, txtPass, cbbQuyen, btnThem, btnSua, btnXoa });

            dgv = new DataGridView() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.WhiteSmoke };
            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    try
                    {
                        txtMa.Text = dgv.Rows[e.RowIndex].Cells["MaNhanVien"].Value.ToString();
                        txtPass.Text = dgv.Rows[e.RowIndex].Cells["MatKhau"].Value.ToString();
                        string q = dgv.Rows[e.RowIndex].Cells["Quyen"].Value.ToString();
                        cbbQuyen.SelectedIndex = (q == "1") ? 0 : 1;
                    }
                    catch { }
                }
            };

            this.Controls.Add(dgv); this.Controls.Add(pnl); this.Controls.Add(lblTitle);
            this.Load += (s, e) => LoadData();
        }

        void LoadData()
        {
            DataTable dt = Fxml.HienThi("TaiKhoan.xml");
            if (dt == null || dt.Columns.Count == 0)
            {
                try { new HeThong().TaoXML(); dt = Fxml.HienThi("TaiKhoan.xml"); } catch { }
                if (dt.Columns.Count == 0)
                {
                    dt = new DataTable(); dt.Columns.Add("MaNhanVien"); dt.Columns.Add("MatKhau"); dt.Columns.Add("Quyen");
                }
            }
            dgv.DataSource = dt;
        }

        Label MakeLabel(string t, int x, int y) => new Label() { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
        TextBox MakeTextBox(int x, int y, int w) => new TextBox() { Location = new Point(x, y), Width = w };
        Button MakeButton(string t, int x, int y, Color c) => new Button() { Text = t, Location = new Point(x, y), Size = new Size(90, 35), BackColor = c, FlatStyle = FlatStyle.Standard };
    }
}
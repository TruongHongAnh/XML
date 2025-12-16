using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmNhanVien : Form
    {
        private TextBox txtMa, txtTen, txtDiaChi, txtSDT, txtEmail;
        private DateTimePicker dtpNgaySinh;
        private DataGridView dgv;
        private Button btnThem, btnSua, btnXoa, btnBaoCao;

        NhanVien obj = new NhanVien();
        FileXml Fxml = new FileXml();

        public frmNhanVien() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Text = "Quản Lý Hồ Sơ Nhân Viên";
            this.Size = new Size(950, 600);
            this.BackColor = Color.White;

                        Label lblTitle = new Label() { Text = "QUẢN LÝ NHÂN VIÊN", Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Blue, Height = 50 };
            this.Controls.Add(lblTitle);

                        Panel pnlInput = new Panel() { Dock = DockStyle.Top, Height = 180, BackColor = Color.AliceBlue };

            pnlInput.Controls.Add(MakeLabel("Mã NV:", 50, 20));
            txtMa = MakeTextBox(130, 17, 150);

            pnlInput.Controls.Add(MakeLabel("Họ Tên:", 50, 60));
            txtTen = MakeTextBox(130, 57, 200);

            pnlInput.Controls.Add(MakeLabel("Ngày sinh:", 50, 100));
            dtpNgaySinh = new DateTimePicker() { Location = new Point(130, 97), Width = 200, Format = DateTimePickerFormat.Short };

            pnlInput.Controls.Add(MakeLabel("Địa chỉ:", 400, 20));
            txtDiaChi = MakeTextBox(470, 17, 250);

            pnlInput.Controls.Add(MakeLabel("SĐT:", 400, 60));
            txtSDT = MakeTextBox(470, 57, 150);

            pnlInput.Controls.Add(MakeLabel("Email:", 400, 100));
            txtEmail = MakeTextBox(470, 97, 200);

                        int btnY = 140;
            btnThem = MakeButton("Thêm", 250, btnY, Color.White);
            btnSua = MakeButton("Sửa", 350, btnY, Color.White);
            btnXoa = MakeButton("Xóa", 450, btnY, Color.White);
            btnBaoCao = MakeButton("In Báo Cáo", 600, btnY, Color.LightSkyBlue);

                        btnThem.Click += (s, e) => {
                if (obj.KiemTraNV(txtMa.Text)) { MessageBox.Show("Mã đã tồn tại!"); return; }
                obj.ThemNV(txtMa.Text, txtTen.Text, dtpNgaySinh.Value.ToString("yyyy-MM-dd"), txtDiaChi.Text, txtSDT.Text, txtEmail.Text, DateTime.Now.ToString("yyyy-MM-dd"));
                LoadData(); MessageBox.Show("Đã thêm!");
            };
            btnSua.Click += (s, e) => {
                obj.SuaNV(txtMa.Text, txtTen.Text, dtpNgaySinh.Value.ToString("yyyy-MM-dd"), txtDiaChi.Text, txtSDT.Text, txtEmail.Text, DateTime.Now.ToString("yyyy-MM-dd"));
                LoadData(); MessageBox.Show("Đã sửa!");
            };
            btnXoa.Click += (s, e) => { obj.XoaNV(txtMa.Text); LoadData(); MessageBox.Show("Đã xóa!"); };
            btnBaoCao.Click += (s, e) => Fxml.TimKiemXSLT("NhanVien", "BaoCaoNhanVien", "NhanVien");

            pnlInput.Controls.AddRange(new Control[] { txtMa, txtTen, dtpNgaySinh, txtDiaChi, txtSDT, txtEmail, btnThem, btnSua, btnXoa, btnBaoCao });

                        dgv = new DataGridView() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.WhiteSmoke };
            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    try
                    {
                        txtMa.Text = dgv.Rows[e.RowIndex].Cells["MaNhanVien"].Value.ToString();
                        txtTen.Text = dgv.Rows[e.RowIndex].Cells["TenNhanVien"].Value.ToString();
                        txtDiaChi.Text = dgv.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
                        txtSDT.Text = dgv.Rows[e.RowIndex].Cells["SDT"].Value.ToString();
                        txtEmail.Text = dgv.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                    }
                    catch { }
                }
            };

            this.Controls.Add(dgv); this.Controls.Add(pnlInput); this.Controls.Add(lblTitle);
            this.Load += (s, e) => LoadData();
        }

        void LoadData()
        {
            DataTable dt = Fxml.HienThi("NhanVien.xml");
            if (dt == null || dt.Columns.Count == 0)
            {
                try { new HeThong().TaoXML(); dt = Fxml.HienThi("NhanVien.xml"); } catch { }
                if (dt.Columns.Count == 0)
                {                     dt = new DataTable(); dt.Columns.Add("MaNhanVien"); dt.Columns.Add("TenNhanVien"); dt.Columns.Add("NgaySinh");
                    dt.Columns.Add("DiaChi"); dt.Columns.Add("SDT"); dt.Columns.Add("Email"); dt.Columns.Add("NgayVaoLam");
                }
            }
            dgv.DataSource = dt;
        }

        Label MakeLabel(string t, int x, int y) => new Label() { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
        TextBox MakeTextBox(int x, int y, int w) => new TextBox() { Location = new Point(x, y), Width = w };
        Button MakeButton(string t, int x, int y, Color c) => new Button() { Text = t, Location = new Point(x, y), Size = new Size(90, 35), BackColor = c, FlatStyle = FlatStyle.Standard };
    }
}
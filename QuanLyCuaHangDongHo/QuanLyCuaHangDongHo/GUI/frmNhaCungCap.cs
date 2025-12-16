using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmNhaCungCap : Form
    {
        private TextBox txtMa, txtTen, txtDiaChi, txtSDT, txtEmail;
        private DataGridView dgv;
        private Button btnThem, btnSua, btnXoa;
        NhaCungCap obj = new NhaCungCap();
        FileXml Fxml = new FileXml();

        public frmNhaCungCap() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Text = "Quản Lý Nhà Cung Cấp";
            this.Size = new Size(900, 550);
            this.BackColor = Color.White;

            Label lblTitle = new Label() { Text = "DANH SÁCH NHÀ CUNG CẤP", Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Blue, Height = 50 };
            this.Controls.Add(lblTitle);

            Panel pnl = new Panel() { Dock = DockStyle.Top, Height = 150, BackColor = Color.AliceBlue };

            pnl.Controls.Add(MakeLabel("Mã NCC:", 50, 20));
            txtMa = MakeTextBox(130, 17, 150);

            pnl.Controls.Add(MakeLabel("Tên NCC:", 350, 20));
            txtTen = MakeTextBox(430, 17, 250);

            pnl.Controls.Add(MakeLabel("Địa chỉ:", 50, 60));
            txtDiaChi = MakeTextBox(130, 57, 200);

            pnl.Controls.Add(MakeLabel("SĐT:", 350, 60));
            txtSDT = MakeTextBox(430, 57, 150);

            pnl.Controls.Add(MakeLabel("Email:", 600, 60));
            txtEmail = MakeTextBox(650, 57, 180);

            // ... (Đoạn code cũ) ...
            int btnY = 100;
            btnThem = MakeButton("Thêm", 200, btnY, Color.White); // Dời sang trái chút
            btnSua = MakeButton("Sửa", 300, btnY, Color.White);
            btnXoa = MakeButton("Xóa", 400, btnY, Color.White);

            // --- THÊM NÚT NÀY ĐỂ DÙNG FILE NhaCungCap.xslt ---
            Button btnIn = MakeButton("In DS", 500, btnY, Color.LightBlue);
            btnIn.Click += (s, e) => Fxml.TimKiemXSLT("NhaCungCap", "BaoCaoNCC", "NhaCungCap");
            // ------------------------------------------------

            btnThem.Click += (s, e) => { obj.ThemNCC(txtMa.Text, txtTen.Text, txtDiaChi.Text, txtSDT.Text, txtEmail.Text, ""); LoadData(); };
            btnSua.Click += (s, e) => { obj.SuaNCC(txtMa.Text, txtTen.Text, txtDiaChi.Text, txtSDT.Text, txtEmail.Text, ""); LoadData(); };
            btnXoa.Click += (s, e) => { obj.XoaNCC(txtMa.Text); LoadData(); };

            // Nhớ thêm btnIn vào dòng này:
            pnl.Controls.AddRange(new Control[] { txtMa, txtTen, txtDiaChi, txtSDT, txtEmail, btnThem, btnSua, btnXoa, btnIn });
            // ...

            dgv = new DataGridView() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.WhiteSmoke };
            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0)
                {
                    try
                    {
                        txtMa.Text = dgv.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString();
                        txtTen.Text = dgv.Rows[e.RowIndex].Cells["TenNCC"].Value.ToString();
                        txtDiaChi.Text = dgv.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
                        txtSDT.Text = dgv.Rows[e.RowIndex].Cells["SDT"].Value.ToString();
                        txtEmail.Text = dgv.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                    }
                    catch { }
                }
            };

            this.Controls.Add(dgv); this.Controls.Add(pnl); this.Controls.Add(lblTitle);
            this.Load += (s, e) => LoadData();

        }

        void LoadData()
        {
            DataTable dt = obj.LoadTable();
            if (dt == null || dt.Columns.Count == 0)
            {
                try { new HeThong().TaoXML(); dt = obj.LoadTable(); } catch { }
                if (dt.Columns.Count == 0)
                {
                    dt = new DataTable(); dt.Columns.Add("MaNCC"); dt.Columns.Add("TenNCC"); dt.Columns.Add("DiaChi"); dt.Columns.Add("SDT"); dt.Columns.Add("Email"); dt.Columns.Add("MoTa");
                }
            }
            dgv.DataSource = dt;
        }

        Label MakeLabel(string t, int x, int y) => new Label() { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
        TextBox MakeTextBox(int x, int y, int w) => new TextBox() { Location = new Point(x, y), Width = w };
        Button MakeButton(string t, int x, int y, Color c) => new Button() { Text = t, Location = new Point(x, y), Size = new Size(80, 35), BackColor = c, FlatStyle = FlatStyle.Standard };
        

    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmDongHo : Form
    {
        private TextBox txtMa, txtTen, txtDVT, txtGia, txtSL;
        private ComboBox cbbNCC;
        private DataGridView dgv;
        private Button btnThem, btnSua, btnXoa, btnBaoCao;

        DongHo obj = new DongHo();
        FileXml Fxml = new FileXml();

        public frmDongHo()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Quản lý Danh mục Đồng Hồ";
            this.Size = new Size(950, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

                        Label lblTitle = new Label();
            lblTitle.Text = "QUẢN LÝ THÔNG TIN ĐỒNG HỒ";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.Blue;
            lblTitle.Dock = DockStyle.Top;             lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Height = 50;

                        Panel pnlInput = new Panel();
            pnlInput.Dock = DockStyle.Top;             pnlInput.Height = 160;
            pnlInput.BackColor = Color.AliceBlue;

                        pnlInput.Controls.Add(MakeLabel("Mã ĐH:", 50, 20));
            txtMa = MakeTextBox(130, 17, 150);

            pnlInput.Controls.Add(MakeLabel("Tên ĐH:", 350, 20));
            txtTen = MakeTextBox(430, 17, 300);

            pnlInput.Controls.Add(MakeLabel("Đơn vị:", 50, 60));
            txtDVT = MakeTextBox(130, 57, 150); txtDVT.Text = "Cái";

            pnlInput.Controls.Add(MakeLabel("Nhà CC:", 350, 60));
            cbbNCC = new ComboBox() { Location = new Point(430, 57), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlInput.Controls.Add(MakeLabel("Đơn giá:", 50, 100));
            txtGia = MakeTextBox(130, 97, 150);

            pnlInput.Controls.Add(MakeLabel("Số lượng:", 350, 100));
            txtSL = MakeTextBox(430, 97, 150);

                        int btnY = 120;
            btnThem = MakeButton("Thêm", 250, btnY, Color.White);
            btnSua = MakeButton("Sửa", 350, btnY, Color.White);
            btnXoa = MakeButton("Xóa", 450, btnY, Color.White);
            btnBaoCao = MakeButton("In Báo Cáo", 600, btnY, Color.LightSkyBlue);

                        btnThem.Click += (s, e) => XuLyThem();
            btnSua.Click += (s, e) => { obj.SuaDongHo(txtMa.Text, txtTen.Text, txtDVT.Text, txtGia.Text, txtSL.Text, cbbNCC.SelectedValue.ToString()); LoadData(); MessageBox.Show("Đã sửa!"); };
            btnXoa.Click += (s, e) => { obj.XoaDongHo(txtMa.Text); LoadData(); MessageBox.Show("Đã xóa!"); };
            btnBaoCao.Click += (s, e) => Fxml.TimKiemXSLT("DongHo", "BaoCaoDongHo", "DongHo");

            pnlInput.Controls.AddRange(new Control[] { txtMa, txtTen, txtDVT, txtGia, txtSL, cbbNCC, btnThem, btnSua, btnXoa, btnBaoCao });

                        dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;             dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.WhiteSmoke;
            dgv.CellClick += Dgv_CellClick;

                                                                        this.Controls.Add(dgv);
            this.Controls.Add(pnlInput);
            this.Controls.Add(lblTitle);

                        this.Load += (s, e) => { LoadNCC(); LoadData(); };
        }

        void LoadData()
        {
                        DataTable dt = Fxml.HienThi("DongHo.xml");

                        if (dt == null || dt.Columns.Count == 0)
            {
                                try { new HeThong().TaoXML(); dt = Fxml.HienThi("DongHo.xml"); } catch { }

                                if (dt.Columns.Count == 0)
                {
                    dt = new DataTable("DongHo");
                    dt.Columns.Add("MaDongHo"); dt.Columns.Add("TenDongHo");
                    dt.Columns.Add("DonViTinh"); dt.Columns.Add("DonGia");
                    dt.Columns.Add("SoLuong"); dt.Columns.Add("MaNCC");
                }
            }

            dgv.DataSource = dt;
        }

        void LoadNCC()
        {
            try
            {
                DataTable dt = Fxml.HienThi("NhaCungCap.xml");
                if (dt.Rows.Count > 0)
                {
                    cbbNCC.DataSource = dt;
                    cbbNCC.DisplayMember = "TenNCC";
                    cbbNCC.ValueMember = "MaNCC";
                }
            }
            catch { }
        }

        void XuLyThem()
        {
            if (txtMa.Text == "" || txtTen.Text == "") { MessageBox.Show("Thiếu thông tin!"); return; }
            try
            {
                if (obj.KiemTraMaDongHo(txtMa.Text)) { MessageBox.Show("Mã này đã tồn tại!"); return; }

                obj.ThemDongHo(txtMa.Text, txtTen.Text, txtDVT.Text, txtGia.Text, txtSL.Text, cbbNCC.SelectedValue?.ToString() ?? "");
                LoadData();
                MessageBox.Show("Thêm thành công! (Đã lưu vào XML)");
                txtMa.Text = ""; txtTen.Text = "";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    txtMa.Text = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
                    txtTen.Text = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
                    txtDVT.Text = dgv.Rows[e.RowIndex].Cells[2].Value.ToString();
                    txtGia.Text = dgv.Rows[e.RowIndex].Cells[3].Value.ToString();
                    txtSL.Text = dgv.Rows[e.RowIndex].Cells[4].Value.ToString();
                    cbbNCC.SelectedValue = dgv.Rows[e.RowIndex].Cells[5].Value.ToString();
                }
                catch { }
            }
        }

                Label MakeLabel(string t, int x, int y) => new Label() { Text = t, Location = new Point(x, y), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
        TextBox MakeTextBox(int x, int y, int w) => new TextBox() { Location = new Point(x, y), Width = w };
        Button MakeButton(string t, int x, int y, Color c) => new Button() { Text = t, Location = new Point(x, y), Size = new Size(90, 35), BackColor = c, FlatStyle = FlatStyle.Standard };
    }
}
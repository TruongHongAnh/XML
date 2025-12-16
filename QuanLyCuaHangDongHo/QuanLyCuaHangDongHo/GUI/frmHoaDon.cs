using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmHoaDon : Form
    {
        private ComboBox cbbDongHo;
        private TextBox txtSoLuong, txtTongTien;
        private DataGridView dgvGioHang;
        private Button btnThem, btnThanhToan;
        private DataTable dtGioHang;

        FileXml Fxml = new FileXml();
        HoaDon objHD = new HoaDon();
        ChiTietHoaDon objCTHD = new ChiTietHoaDon();

        public frmHoaDon() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Text = "Lập Hóa Đơn Bán Hàng";
            this.Size = new Size(800, 600);

            Panel pnl = new Panel() { Dock = DockStyle.Top, Height = 100 };

            pnl.Controls.Add(new Label() { Text = "Chọn Đồng Hồ:", Location = new Point(20, 30) });
            cbbDongHo = new ComboBox() { Location = new Point(120, 27), Width = 200 };

            pnl.Controls.Add(new Label() { Text = "Số lượng:", Location = new Point(350, 30) });
            txtSoLuong = new TextBox() { Location = new Point(410, 27), Width = 100, Text = "1" };

            btnThem = new Button() { Text = "Thêm vào giỏ", Location = new Point(530, 25), Width = 100, BackColor = Color.LightGreen };
            btnThem.Click += BtnThem_Click;

            pnl.Controls.AddRange(new Control[] { cbbDongHo, txtSoLuong, btnThem });

            Panel pnlBot = new Panel() { Dock = DockStyle.Bottom, Height = 80 };
            pnlBot.Controls.Add(new Label() { Text = "Tổng Tiền:", Location = new Point(400, 30), Font = new Font("Arial", 12, FontStyle.Bold) });
            txtTongTien = new TextBox() { Location = new Point(500, 27), Width = 150, ReadOnly = true, Text = "0" };
            btnThanhToan = new Button() { Text = "THANH TOÁN", Location = new Point(660, 20), Width = 100, Height = 40, BackColor = Color.Orange };
            btnThanhToan.Click += BtnThanhToan_Click;

            pnlBot.Controls.AddRange(new Control[] { txtTongTien, btnThanhToan });

            dgvGioHang = new DataGridView() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            this.Controls.Add(dgvGioHang);
            this.Controls.Add(pnl);
            this.Controls.Add(pnlBot);

            this.Load += FrmHoaDon_Load;
        }

        private void FrmHoaDon_Load(object sender, EventArgs e)
        {
            cbbDongHo.DataSource = Fxml.HienThi("DongHo.xml");
            cbbDongHo.DisplayMember = "TenDongHo";
            cbbDongHo.ValueMember = "MaDongHo";

            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaDongHo");
            dtGioHang.Columns.Add("TenDongHo");
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
            dgvGioHang.DataSource = dtGioHang;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string ma = cbbDongHo.SelectedValue.ToString();
            string ten = cbbDongHo.Text;
            int sl = int.Parse(txtSoLuong.Text);
            decimal gia = decimal.Parse(Fxml.LayGiaTri("DongHo.xml", "MaDongHo", ma, "DonGia"));

            dtGioHang.Rows.Add(ma, ten, sl, gia, sl * gia);

            decimal tong = 0;
            foreach (DataRow dr in dtGioHang.Rows) tong += (decimal)dr["ThanhTien"];
            txtTongTien.Text = tong.ToString();
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0) return;
            string maNV = frmMain.tenDNMain;
            objHD.TaoHoaDon(maNV, decimal.Parse(txtTongTien.Text));

                        string soHD = Fxml.HienThi("HoaDon.xml").Rows.Count.ToString();

            foreach (DataRow dr in dtGioHang.Rows)
            {
                objCTHD.ThemChiTiet(soHD, dr["MaDongHo"].ToString(), int.Parse(dr["SoLuong"].ToString()), decimal.Parse(dr["DonGia"].ToString()));
            }
            MessageBox.Show("Thanh toán xong!");
            dtGioHang.Clear(); txtTongTien.Text = "0";
        }
    }
}
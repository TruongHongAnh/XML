using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.GUI
{
    public partial class frmChamCong : Form
    {
        private ComboBox cbbNV;
        private DateTimePicker dtp;
        private Button btnCham;
        ChamCong obj = new ChamCong();
        FileXml Fxml = new FileXml();

        public frmChamCong() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Text = "Chấm Công Nhân Viên";
            this.Size = new Size(400, 250);

            this.Controls.Add(new Label() { Text = "Chọn NV:", Location = new Point(30, 30) });
            cbbNV = new ComboBox() { Location = new Point(120, 27), Width = 200 };

            this.Controls.Add(new Label() { Text = "Ngày làm:", Location = new Point(30, 70) });
            dtp = new DateTimePicker() { Location = new Point(120, 67), Width = 200 };

            btnCham = new Button() { Text = "Xác nhận đi làm", Location = new Point(120, 110), Width = 150, Height = 40, BackColor = Color.Cyan };
            btnCham.Click += (s, e) => {
                string ma = cbbNV.SelectedValue.ToString();
                if (obj.KiemTraChamCong(ma, dtp.Value.Day, dtp.Value.Month, dtp.Value.Year))
                    MessageBox.Show("Đã chấm công rồi!");
                else
                {
                    obj.XacNhanDiLam(ma, dtp.Value.Day, dtp.Value.Month, dtp.Value.Year);
                    MessageBox.Show("Chấm công thành công!");
                }
            };

            this.Controls.Add(cbbNV); this.Controls.Add(dtp); this.Controls.Add(btnCham);
            this.Load += (s, e) => {
                cbbNV.DataSource = Fxml.HienThi("NhanVien.xml");
                cbbNV.DisplayMember = "TenNhanVien";
                cbbNV.ValueMember = "MaNhanVien";
            };
        }
    }
}
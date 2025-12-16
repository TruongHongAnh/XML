using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class HoaDon
    {
        FileXml Fxml = new FileXml();

        public void TaoHoaDon(string MaNhanVien, decimal TongTien)
        {
            string ngayLap = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string noiDung = "<HoaDon>" +
                    "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
                    "<NgayLap>" + ngayLap + "</NgayLap>" +
                    "<TongTien>" + TongTien + "</TongTien>" +
                    "</HoaDon>";
            Fxml.Them("HoaDon.xml", noiDung);
        }

        public DataTable LayDanhSachHoaDon()
        {
            return Fxml.HienThi("HoaDon.xml");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class PhieuNhap
    {
        FileXml Fxml = new FileXml();

        public bool KiemTraMaPhieu(string MaPhieu)
        {
            string filePath = Application.StartupPath + "\\PhieuNhap.xml";
            if (!System.IO.File.Exists(filePath)) return false;
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            XmlNode node = doc.SelectSingleNode("NewDataSet/PhieuNhap[MaPhieuNhap='" + MaPhieu + "']");
            return node != null;
        }

        public void ThemPhieuNhap(string MaNhanVien, string GhiChu)
        {

            string ngayNhap = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string noiDung = "<PhieuNhap>" +
                    "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
                    "<NgayNhap>" + ngayNhap + "</NgayNhap>" +
                    "<GhiChu>" + GhiChu + "</GhiChu>" +
                    "</PhieuNhap>";
            Fxml.Them("PhieuNhap.xml", noiDung);
        }
    }
}
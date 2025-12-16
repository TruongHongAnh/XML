using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class ChamCong
    {
        FileXml Fxml = new FileXml();

        public void XacNhanDiLam(string MaNhanVien, int Ngay, int Thang, int Nam)
        {
            string trangThai = "Đi làm";
            string noiDung = "<ChamCong>" +
            "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
            "<Ngay>" + Ngay + "</Ngay>" +
            "<Thang>" + Thang + "</Thang>" +
            "<Nam>" + Nam + "</Nam>" +
            "<TrangThai>" + trangThai + "</TrangThai>" +
            "</ChamCong>";
            Fxml.Them("ChamCong.xml", noiDung);
        }

        public bool KiemTraChamCong(string MaNhanVien, int Ngay, int Thang, int Nam)
        {
            string filePath = Application.StartupPath + "\\ChamCong.xml";
            if (!System.IO.File.Exists(filePath)) return false;

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlNode node = doc.SelectSingleNode("NewDataSet/ChamCong[MaNhanVien='" + MaNhanVien + "' and Ngay='" + Ngay + "' and Thang='" + Thang + "']");
            return node != null;
        }
    }
}
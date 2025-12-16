using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class NhanVien
    {
        FileXml Fxml = new FileXml();

        public bool KiemTraNV(string MaNhanVien)
        {
            string filePath = Application.StartupPath + "\\NhanVien.xml";
            if (!System.IO.File.Exists(filePath)) return false;

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlNode node = doc.SelectSingleNode("NewDataSet/NhanVien[MaNhanVien='" + MaNhanVien + "']");
            return node != null;
        }

        public void ThemNV(string MaNhanVien, string TenNhanVien, string NgaySinh, string DiaChi, string SDT, string Email, string NgayVaoLam)
        {
            string noiDung = "<NhanVien>" +
                    "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
                    "<TenNhanVien>" + TenNhanVien + "</TenNhanVien>" +
                    "<NgaySinh>" + NgaySinh + "</NgaySinh>" +
                    "<DiaChi>" + DiaChi + "</DiaChi>" +
                    "<SDT>" + SDT + "</SDT>" +
                    "<Email>" + Email + "</Email>" +
                    "<NgayVaoLam>" + NgayVaoLam + "</NgayVaoLam>" +
                    "</NhanVien>";
            Fxml.Them("NhanVien.xml", noiDung);
        }

        public void SuaNV(string MaNhanVien, string TenNhanVien, string NgaySinh, string DiaChi, string SDT, string Email, string NgayVaoLam)
        {
            string noiDung =
                    "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
                    "<TenNhanVien>" + TenNhanVien + "</TenNhanVien>" +
                    "<NgaySinh>" + NgaySinh + "</NgaySinh>" +
                    "<DiaChi>" + DiaChi + "</DiaChi>" +
                    "<SDT>" + SDT + "</SDT>" +
                    "<Email>" + Email + "</Email>" +
                    "<NgayVaoLam>" + NgayVaoLam + "</NgayVaoLam>";
            Fxml.Sua("NhanVien.xml", "NhanVien", "MaNhanVien", MaNhanVien, noiDung);
        }

        public void XoaNV(string MaNhanVien)
        {
            Fxml.Xoa("NhanVien.xml", "NhanVien", "MaNhanVien", MaNhanVien);
        }

        public void XacNhanDiLam(string MaNhanVien, int Ngay, int Thang, int Nam)
        {
            string noiDung = "<ChamCong>" +
            "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
            "<Ngay>" + Ngay + "</Ngay>" +
            "<Thang>" + Thang + "</Thang>" +
            "<Nam>" + Nam + "</Nam>" +
            "</ChamCong>";
            Fxml.Them("ChamCong.xml", noiDung);
        }
    }
}
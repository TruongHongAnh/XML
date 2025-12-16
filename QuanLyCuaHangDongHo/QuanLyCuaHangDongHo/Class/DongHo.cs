using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class DongHo
    {
        FileXml Fxml = new FileXml();

        public bool KiemTraMaDongHo(string maDongHo)
        {
            string filePath = Application.StartupPath + "\\DongHo.xml";
            if (!System.IO.File.Exists(filePath)) return false;

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlNode node = doc.SelectSingleNode("NewDataSet/DongHo[MaDongHo='" + maDongHo + "']");
            return node != null;
        }

        public void ThemDongHo(string MaDongHo, string TenDongHo, string DonViTinh, string DonGia, string SoLuong, string MaNCC)
        {
            string noiDung = "<DongHo>" +
                    "<MaDongHo>" + MaDongHo + "</MaDongHo>" +
                    "<TenDongHo>" + TenDongHo + "</TenDongHo>" +
                    "<DonViTinh>" + DonViTinh + "</DonViTinh>" +
                    "<DonGia>" + DonGia + "</DonGia>" +
                    "<SoLuong>" + SoLuong + "</SoLuong>" +
                    "<MaNCC>" + MaNCC + "</MaNCC>" +
                    "</DongHo>";
            Fxml.Them("DongHo.xml", noiDung);
        }

        public void SuaDongHo(string MaDongHo, string TenDongHo, string DonViTinh, string DonGia, string SoLuong, string MaNCC)
        {
            string noiDung =
                    "<MaDongHo>" + MaDongHo + "</MaDongHo>" +
                    "<TenDongHo>" + TenDongHo + "</TenDongHo>" +
                    "<DonViTinh>" + DonViTinh + "</DonViTinh>" +
                    "<DonGia>" + DonGia + "</DonGia>" +
                    "<SoLuong>" + SoLuong + "</SoLuong>" +
                    "<MaNCC>" + MaNCC + "</MaNCC>";

            Fxml.Sua("DongHo.xml", "DongHo", "MaDongHo", MaDongHo, noiDung);
        }

        public void XoaDongHo(string MaDongHo)
        {
            Fxml.Xoa("DongHo.xml", "DongHo", "MaDongHo", MaDongHo);
        }
    }
}
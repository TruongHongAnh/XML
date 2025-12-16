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
    class NhaCungCap
    {
        FileXml Fxml = new FileXml();

        public bool KiemTraMaNCC(string MaNCC)
        {
            string filePath = Application.StartupPath + "\\NhaCungCap.xml";
            if (!System.IO.File.Exists(filePath)) return false;

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlNode node = doc.SelectSingleNode("NewDataSet/NhaCungCap[MaNCC='" + MaNCC + "']");
            return node != null;
        }

        public void ThemNCC(string MaNCC, string TenNCC, string DiaChi, string SDT, string Email, string MoTa)
        {
            string noiDung = "<NhaCungCap>" +
                    "<MaNCC>" + MaNCC + "</MaNCC>" +
                    "<TenNCC>" + TenNCC + "</TenNCC>" +
                    "<DiaChi>" + DiaChi + "</DiaChi>" +
                    "<SDT>" + SDT + "</SDT>" +
                    "<Email>" + Email + "</Email>" +
                    "<MoTa>" + MoTa + "</MoTa>" +
                    "</NhaCungCap>";
            Fxml.Them("NhaCungCap.xml", noiDung);
        }

        public void SuaNCC(string MaNCC, string TenNCC, string DiaChi, string SDT, string Email, string MoTa)
        {
            string noiDung =
                    "<MaNCC>" + MaNCC + "</MaNCC>" +
                    "<TenNCC>" + TenNCC + "</TenNCC>" +
                    "<DiaChi>" + DiaChi + "</DiaChi>" +
                    "<SDT>" + SDT + "</SDT>" +
                    "<Email>" + Email + "</Email>" +
                    "<MoTa>" + MoTa + "</MoTa>";
            Fxml.Sua("NhaCungCap.xml", "NhaCungCap", "MaNCC", MaNCC, noiDung);
        }

        public void XoaNCC(string MaNCC)
        {
            Fxml.Xoa("NhaCungCap.xml", "NhaCungCap", "MaNCC", MaNCC);
        }

        public DataTable LoadTable()
        {
            return Fxml.HienThi("NhaCungCap.xml");
        }

    }
}
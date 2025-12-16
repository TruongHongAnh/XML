using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Windows.Forms;
using System.Data;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class DangNhap
    {
        FileXml Fxml = new FileXml();

        public bool KiemTraDangNhap(string MaNhanVien, string MatKhau)
        {
            string filePath = Application.StartupPath + "\\TaiKhoan.xml";
            if (!System.IO.File.Exists(filePath)) return false;

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            XmlNode nodeUser = doc.SelectSingleNode("NewDataSet/TaiKhoan[MaNhanVien='" + MaNhanVien + "']");
            if (nodeUser == null) return false;

            XmlNode nodePass = doc.SelectSingleNode("NewDataSet/TaiKhoan[MaNhanVien='" + MaNhanVien + "' and MatKhau='" + MatKhau + "']");

            return nodePass != null;
        }

        public void DoiMatKhau(string MaNhanVien, string MatKhauMoi)
        {
            Fxml.Sua("TaiKhoan.xml", "TaiKhoan", "MaNhanVien", MaNhanVien,
                "<MaNhanVien>" + MaNhanVien + "</MaNhanVien><MatKhau>" + MatKhauMoi + "</MatKhau>");
        }
    }
}
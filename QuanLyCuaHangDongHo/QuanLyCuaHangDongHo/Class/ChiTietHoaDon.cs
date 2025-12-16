using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class ChiTietHoaDon
    {
        FileXml Fxml = new FileXml();

        public void ThemChiTiet(string SoHoaDon, string MaDongHo, int SoLuong, decimal DonGia)
        {
            string noiDung = "<ChiTietHoaDon>" +
                    "<SoHoaDon>" + SoHoaDon + "</SoHoaDon>" +
                    "<MaDongHo>" + MaDongHo + "</MaDongHo>" +
                    "<SoLuong>" + SoLuong + "</SoLuong>" +
                    "<DonGia>" + DonGia + "</DonGia>" +
                    "</ChiTietHoaDon>";
            Fxml.Them("ChiTietHoaDon.xml", noiDung);
        }
    }
}
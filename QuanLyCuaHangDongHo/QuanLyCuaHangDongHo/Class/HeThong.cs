using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class HeThong
    {
        FileXml Fxml = new FileXml();

        public void TaoXML()
        {
            Fxml.TaoXML("ChamCong");
            Fxml.TaoXML("ChiTietHoaDon");
            Fxml.TaoXML("ChiTietPhieuNhap"); 
            Fxml.TaoXML("DongHo");           
            Fxml.TaoXML("HoaDon");
            Fxml.TaoXML("NhanVien");
            Fxml.TaoXML("NhaCungCap");
            Fxml.TaoXML("PhieuNhap");
            Fxml.TaoXML("TaiKhoan");
        }

        void CapNhapTungBang(string tenBang)
        {
            string duongDan = tenBang + ".xml";
            DataTable table = Fxml.HienThi(duongDan);
            if (table.Rows.Count == 0) return;

            for (int i = 0; i < table.Rows.Count; i++)
            {
                string sql = "insert into " + tenBang + " values(";
                for (int j = 0; j < table.Columns.Count; j++)
                {
                    string val = table.Rows[i][j].ToString().Trim();

                    if (string.IsNullOrEmpty(val))
                        sql += "NULL";
                    else
                        sql += "N'" + val + "'";

                    if (j < table.Columns.Count - 1)
                        sql += ",";
                }
                sql += ")";
                Fxml.InsertOrUpDateSQL(sql);
            }
        }

        public void CapNhapSQL()
        {

            Fxml.InsertOrUpDateSQL("DELETE FROM ChiTietHoaDon");
            Fxml.InsertOrUpDateSQL("DELETE FROM ChiTietPhieuNhap");
            Fxml.InsertOrUpDateSQL("DELETE FROM ChamCong");
            Fxml.InsertOrUpDateSQL("DELETE FROM TaiKhoan");
            Fxml.InsertOrUpDateSQL("DELETE FROM HoaDon");
            Fxml.InsertOrUpDateSQL("DELETE FROM PhieuNhap");
            Fxml.InsertOrUpDateSQL("DELETE FROM DongHo");
            Fxml.InsertOrUpDateSQL("DELETE FROM NhanVien");
            Fxml.InsertOrUpDateSQL("DELETE FROM NhaCungCap");


            Fxml.InsertOrUpDateSQL("DBCC CHECKIDENT ('HoaDon', RESEED, 0)");


            CapNhapTungBang("NhaCungCap");
            CapNhapTungBang("NhanVien");
            CapNhapTungBang("DongHo");
            CapNhapTungBang("PhieuNhap");
            CapNhapTungBang("HoaDon");
            CapNhapTungBang("TaiKhoan");
            CapNhapTungBang("ChamCong");
            CapNhapTungBang("ChiTietHoaDon");
            CapNhapTungBang("ChiTietPhieuNhap");
        }
    }
}
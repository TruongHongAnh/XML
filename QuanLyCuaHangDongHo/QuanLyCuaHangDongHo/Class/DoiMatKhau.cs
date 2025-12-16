using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QuanLyCuaHangDongHo.Class;

namespace QuanLyCuaHangDongHo.Class
{
    class DoiMatKhau
    {
        DangNhap dn = new DangNhap();

        public bool KiemTraMK(string MaNhanVien, string MatKhauCu)
        {
            return dn.KiemTraDangNhap(MaNhanVien, MatKhauCu);
        }

        public void Doi(string MaNhanVien, string MatKhauMoi)
        {
            dn.DoiMatKhau(MaNhanVien, MatKhauMoi);
        }
    }
}
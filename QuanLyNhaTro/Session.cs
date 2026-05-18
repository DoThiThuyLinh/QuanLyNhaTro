using QuanLyNhaTro.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyNhaTro
{
    internal static class Session
    {
        public static int MaTaiKhoan { get; set; }
        public static string TenDangNhap { get; set; } = "";
        public static string Email { get; set; } = "";
        public static string VaiTro { get; set; } = "";

        public static void LuuTaiKhoan(TaiKhoanDTO taiKhoan)
        {
            MaTaiKhoan = taiKhoan.MaTaiKhoan;
            TenDangNhap = taiKhoan.TenDangNhap;
            Email = taiKhoan.Email;
            VaiTro = taiKhoan.VaiTro;
        }

        public static void DangXuat()
        {
            MaTaiKhoan = 0;
            TenDangNhap = "";
            Email = "";
            VaiTro = "";
        }
    }
}

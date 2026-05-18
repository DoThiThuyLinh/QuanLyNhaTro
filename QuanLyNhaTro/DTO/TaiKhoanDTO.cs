using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyNhaTro.DTO
{
    internal class TaiKhoanDTO
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; } = "";
        public string Email { get; set; } = "";
        public string MatKhau { get; set; } = "";
        public string VaiTro { get; set; } = "";
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
    }
}

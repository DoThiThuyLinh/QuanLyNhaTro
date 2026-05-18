using System;

namespace QuanLyNhaTro.DTO
{
    public class HoaDonDTO
    {
        public string MaHoaDon { get; set; } = "";
        public string MaPhongTro { get; set; } = "";

        public DateTime ThangNam { get; set; }
        public DateTime NgayLap { get; set; }

        public decimal TienPhong { get; set; }
        public decimal TienDien { get; set; }
        public decimal TienNuoc { get; set; }
        public decimal TienVeSinh { get; set; }
        public decimal TienInternet { get; set; }
        public decimal TienDichVuKhac { get; set; }

        public decimal TienHoanCoc { get; set; }
        public decimal TienBoiThuongThem { get; set; }

        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = "";
        public string GhiChu { get; set; } = "";
    }
}
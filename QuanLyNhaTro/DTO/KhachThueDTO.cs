using System;

namespace QuanLyNhaTro.DTO
{
    public class KhachThueDTO
    {
        public string MaKhachThue { get; set; } = "";
        public string MaPhongTro { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string SoDienThoai { get; set; } = "";
        public string CMNDCCCD { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "";
        public string QueQuan { get; set; } = "";
        public string GhiChu { get; set; } = "";

        public string TrangThaiKhachThue { get; set; } = "Đang ở";
        public DateTime? NgayRoiPhong { get; set; }
    }
}
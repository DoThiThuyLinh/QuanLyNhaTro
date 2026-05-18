using System;

namespace QuanLyNhaTro.DTO
{
    public class HopDongDTO
    {
        public string MaHopDong { get; set; } = "";
        public string MaPhongTro { get; set; } = "";
        public string MaKhachThue { get; set; } = "";
        public string TenKhachThue { get; set; } = "";

        public decimal TienCoc { get; set; }
        public DateTime NgayKy { get; set; }
        public DateTime NgayHetHan { get; set; }

        public string TrangThai { get; set; } = "";
        public string GhiChu { get; set; } = "";

        public DateTime? NgayKetThucThucTe { get; set; }
        public decimal TienKhauTruCoc { get; set; }

        // Tiền hoàn lại sau khi trừ cọc.
        // Tên trong DB/code hiện tại là TienCocCanTru.
        public decimal TienCocCanTru { get; set; }

        // Tiền khách phải bồi thường thêm ngoài tiền cọc.
        public decimal TienBoiThuongThem { get; set; }

        public string TrangThaiCoc { get; set; } = "";
        public string LyDoKhauTruCoc { get; set; } = "";
    }
}
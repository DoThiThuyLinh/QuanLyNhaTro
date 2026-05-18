using System;

namespace QuanLyNhaTro.DTO
{
    public class DienNuocDTO
    {
        public string MaDienNuoc { get; set; } = "";
        public string MaPhongTro { get; set; } = "";
        public DateTime ThangNam { get; set; }

        public int SoDienCu { get; set; }
        public int SoDienMoi { get; set; }
        public int TieuThuDien { get; set; }
        public decimal TienDien { get; set; }

        public int SoNuocCu { get; set; }
        public int SoNuocMoi { get; set; }
        public int TieuThuNuoc { get; set; }
        public decimal TienNuoc { get; set; }

        public decimal DonGiaDien { get; set; }
        public decimal DonGiaNuoc { get; set; }
    }
}
#pragma warning disable
using Microsoft.Data.SqlClient;
using QuanLyNhaTro.DTO;
using System;
using System.Data;

namespace QuanLyNhaTro.DAL
{
    public class HoaDonDAL
    {
        private DatabaseConnect db = new DatabaseConnect();

        public DataTable LayDanhSachHoaDon()
        {
            string sql = @"
                SELECT
                    MaHoaDon,
                    MaPhongTro,
                    ThangNam,
                    NgayLap,
                    TienPhong,
                    TienDien,
                    TienNuoc,
                    TienVeSinh,
                    TienInternet,
                    TienDichVuKhac,
                    TienHoanCoc,
                    TienBoiThuongThem,
                    TongTien,
                    TrangThai,
                    GhiChu
                FROM HoaDon
                ORDER BY MaHoaDon";

            return db.LayDuLieu(sql);
        }

        public DataTable TimKiemHoaDon(string tuKhoa)
        {
            string sql = @"
                SELECT
                    MaHoaDon,
                    MaPhongTro,
                    ThangNam,
                    NgayLap,
                    TienPhong,
                    TienDien,
                    TienNuoc,
                    TienVeSinh,
                    TienInternet,
                    TienDichVuKhac,
                    TienHoanCoc,
                    TienBoiThuongThem,
                    TongTien,
                    TrangThai,
                    GhiChu
                FROM HoaDon
                WHERE
                    MaHoaDon LIKE @TuKhoa
                    OR MaPhongTro LIKE @TuKhoa
                    OR CONVERT(NVARCHAR, ThangNam, 103) LIKE @TuKhoa
                    OR CONVERT(NVARCHAR, NgayLap, 103) LIKE @TuKhoa
                    OR CAST(TienPhong AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienDien AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienNuoc AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienVeSinh AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienInternet AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienDichVuKhac AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienHoanCoc AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienBoiThuongThem AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TongTien AS NVARCHAR) LIKE @TuKhoa
                    OR TrangThai LIKE @TuKhoa
                    OR GhiChu LIKE @TuKhoa
                ORDER BY MaHoaDon";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@TuKhoa", "%" + tuKhoa + "%")
            );
        }

        public int LaySoThuTuMaHoaDonLonNhat()
        {
            string sql = @"
                SELECT ISNULL(
                    MAX(TRY_CONVERT(INT, SUBSTRING(MaHoaDon, 4, LEN(MaHoaDon)))),
                    0
                )
                FROM HoaDon
                WHERE MaHoaDon LIKE N'HDO%'";

            object? result = db.ExecuteScalar(sql);

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToInt32(result);
        }

        public bool KiemTraMaHoaDonTonTai(string maHoaDon)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HoaDon
                WHERE MaHoaDon = @MaHoaDon";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaHoaDon", maHoaDon)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool KiemTraMaPhongTroTonTai(string maPhongTro)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM PhongTro
                WHERE MaPhongTro = @MaPhongTro";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro)
            );

            return Convert.ToInt32(result) > 0;
        }

        public string LayTrangThaiHoaDon(string maHoaDon)
        {
            string sql = @"
                SELECT TrangThai
                FROM HoaDon
                WHERE MaHoaDon = @MaHoaDon";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaHoaDon", maHoaDon)
            );

            if (result == null || result == DBNull.Value)
                return "";

            return result.ToString() ?? "";
        }

        public bool KiemTraHoaDonTheoPhongThangTonTai(
            string maPhongTro,
            DateTime thangNam,
            string maHoaDonLoaiTru)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HoaDon
                WHERE MaPhongTro = @MaPhongTro
                  AND MONTH(ThangNam) = MONTH(@ThangNam)
                  AND YEAR(ThangNam) = YEAR(@ThangNam)
                  AND MaHoaDon <> @MaHoaDonLoaiTru";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@ThangNam", thangNam.Date),
                new SqlParameter("@MaHoaDonLoaiTru", maHoaDonLoaiTru)
            );

            return Convert.ToInt32(result) > 0;
        }

        public DataTable LayThongTinPhongVaDienNuoc(string maPhongTro, DateTime thangNam)
        {
            string sql = @"
                SELECT
                    pt.MaPhongTro,
                    pt.GiaThue,
                    ISNULL(dn.TienDien, 0) AS TienDien,
                    ISNULL(dn.TienNuoc, 0) AS TienNuoc
                FROM PhongTro pt
                LEFT JOIN DienNuoc dn
                    ON pt.MaPhongTro = dn.MaPhongTro
                   AND MONTH(dn.ThangNam) = MONTH(@ThangNam)
                   AND YEAR(dn.ThangNam) = YEAR(@ThangNam)
                WHERE pt.MaPhongTro = @MaPhongTro";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@ThangNam", thangNam.Date)
            );
        }

        public DataTable LayTienKetThucHopDongTheoPhongThang(string maPhongTro, DateTime thangNam)
        {
            string sql = @"
                SELECT TOP 1
                    MaHopDong,
                    MaPhongTro,
                    ISNULL(TienCocCanTru, 0) AS TienHoanCoc,
                    ISNULL(TienBoiThuongThem, 0) AS TienBoiThuongThem,
                    ISNULL(LyDoKhauTruCoc, N'') AS LyDoKhauTruCoc,
                    NgayKetThucThucTe
                FROM HopDong
                WHERE MaPhongTro = @MaPhongTro
                  AND TrangThai = N'Đã kết thúc'
                  AND NgayKetThucThucTe IS NOT NULL
                  AND MONTH(NgayKetThucThucTe) = MONTH(@ThangNam)
                  AND YEAR(NgayKetThucThucTe) = YEAR(@ThangNam)
                ORDER BY NgayKetThucThucTe DESC, MaHopDong DESC";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@ThangNam", thangNam.Date)
            );
        }

        public bool ThemHoaDon(HoaDonDTO hoaDon)
        {
            string sql = @"
                INSERT INTO HoaDon
                (
                    MaHoaDon,
                    MaPhongTro,
                    ThangNam,
                    NgayLap,
                    TienPhong,
                    TienDien,
                    TienNuoc,
                    TienVeSinh,
                    TienInternet,
                    TienDichVuKhac,
                    TienHoanCoc,
                    TienBoiThuongThem,
                    TongTien,
                    TrangThai,
                    GhiChu
                )
                VALUES
                (
                    @MaHoaDon,
                    @MaPhongTro,
                    @ThangNam,
                    @NgayLap,
                    @TienPhong,
                    @TienDien,
                    @TienNuoc,
                    @TienVeSinh,
                    @TienInternet,
                    @TienDichVuKhac,
                    @TienHoanCoc,
                    @TienBoiThuongThem,
                    @TongTien,
                    @TrangThai,
                    @GhiChu
                )";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaHoaDon", hoaDon.MaHoaDon),
                new SqlParameter("@MaPhongTro", hoaDon.MaPhongTro),
                new SqlParameter("@ThangNam", hoaDon.ThangNam.Date),
                new SqlParameter("@NgayLap", hoaDon.NgayLap.Date),
                new SqlParameter("@TienPhong", hoaDon.TienPhong),
                new SqlParameter("@TienDien", hoaDon.TienDien),
                new SqlParameter("@TienNuoc", hoaDon.TienNuoc),
                new SqlParameter("@TienVeSinh", hoaDon.TienVeSinh),
                new SqlParameter("@TienInternet", hoaDon.TienInternet),
                new SqlParameter("@TienDichVuKhac", hoaDon.TienDichVuKhac),
                new SqlParameter("@TienHoanCoc", hoaDon.TienHoanCoc),
                new SqlParameter("@TienBoiThuongThem", hoaDon.TienBoiThuongThem),
                new SqlParameter("@TongTien", hoaDon.TongTien),
                new SqlParameter("@TrangThai", hoaDon.TrangThai),
                new SqlParameter("@GhiChu", GiaTriDb(hoaDon.GhiChu))
            );
        }

        public bool CapNhatHoaDon(HoaDonDTO hoaDon)
        {
            string sql = @"
                UPDATE HoaDon
                SET
                    MaPhongTro = @MaPhongTro,
                    ThangNam = @ThangNam,
                    NgayLap = @NgayLap,
                    TienPhong = @TienPhong,
                    TienDien = @TienDien,
                    TienNuoc = @TienNuoc,
                    TienVeSinh = @TienVeSinh,
                    TienInternet = @TienInternet,
                    TienDichVuKhac = @TienDichVuKhac,
                    TienHoanCoc = @TienHoanCoc,
                    TienBoiThuongThem = @TienBoiThuongThem,
                    TongTien = @TongTien,
                    TrangThai = @TrangThai,
                    GhiChu = @GhiChu
                WHERE MaHoaDon = @MaHoaDon
                  AND TrangThai NOT IN (N'Đã thanh toán', N'Đã hủy')";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaHoaDon", hoaDon.MaHoaDon),
                new SqlParameter("@MaPhongTro", hoaDon.MaPhongTro),
                new SqlParameter("@ThangNam", hoaDon.ThangNam.Date),
                new SqlParameter("@NgayLap", hoaDon.NgayLap.Date),
                new SqlParameter("@TienPhong", hoaDon.TienPhong),
                new SqlParameter("@TienDien", hoaDon.TienDien),
                new SqlParameter("@TienNuoc", hoaDon.TienNuoc),
                new SqlParameter("@TienVeSinh", hoaDon.TienVeSinh),
                new SqlParameter("@TienInternet", hoaDon.TienInternet),
                new SqlParameter("@TienDichVuKhac", hoaDon.TienDichVuKhac),
                new SqlParameter("@TienHoanCoc", hoaDon.TienHoanCoc),
                new SqlParameter("@TienBoiThuongThem", hoaDon.TienBoiThuongThem),
                new SqlParameter("@TongTien", hoaDon.TongTien),
                new SqlParameter("@TrangThai", hoaDon.TrangThai),
                new SqlParameter("@GhiChu", GiaTriDb(hoaDon.GhiChu))
            );
        }

        public bool ThanhToanHoaDon(string maHoaDon)
        {
            string sql = @"
                UPDATE HoaDon
                SET TrangThai = N'Đã thanh toán'
                WHERE MaHoaDon = @MaHoaDon
                  AND TrangThai = N'Chưa thanh toán'";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaHoaDon", maHoaDon)
            );
        }

        private object GiaTriDb(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
                return DBNull.Value;

            return giaTri.Trim();
        }
    }
}
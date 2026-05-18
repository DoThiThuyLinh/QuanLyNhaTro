using Microsoft.Data.SqlClient;
using QuanLyNhaTro.DTO;
using System;
using System.Data;

namespace QuanLyNhaTro.DAL
{
    public class HopDongDAL
    {
        private DatabaseConnect db = new DatabaseConnect();

        public bool CapNhatHopDongHetHanTuDong()
        {
            string sql = @"
                UPDATE HopDong
                SET TrangThai = N'Hết hạn'
                WHERE TrangThai = N'Còn hiệu lực'
                  AND NgayHetHan < CAST(GETDATE() AS DATE)";

            return db.ThucThiLenh(sql);
        }

        public DataTable LayDanhSachHopDong()
        {
            string sql = @"
                SELECT
                    hd.MaHopDong,
                    hd.MaPhongTro,
                    hd.MaKhachThue,
                    kt.HoTen AS TenKhachThue,
                    hd.TienCoc,
                    hd.NgayKy,
                    hd.NgayHetHan,
                    hd.TrangThai,
                    hd.GhiChu,
                    hd.NgayKetThucThucTe,
                    hd.TienKhauTruCoc,
                    hd.TienCocCanTru,
                    hd.TienBoiThuongThem,
                    hd.TrangThaiCoc,
                    hd.LyDoKhauTruCoc
                FROM HopDong hd
                INNER JOIN KhachThue kt
                    ON hd.MaKhachThue = kt.MaKhachThue
                ORDER BY hd.MaHopDong";

            return db.LayDuLieu(sql);
        }

        public DataTable TimKiemHopDong(string tuKhoa)
        {
            string sql = @"
                SELECT
                    hd.MaHopDong,
                    hd.MaPhongTro,
                    hd.MaKhachThue,
                    kt.HoTen AS TenKhachThue,
                    hd.TienCoc,
                    hd.NgayKy,
                    hd.NgayHetHan,
                    hd.TrangThai,
                    hd.GhiChu,
                    hd.NgayKetThucThucTe,
                    hd.TienKhauTruCoc,
                    hd.TienCocCanTru,
                    hd.TienBoiThuongThem,
                    hd.TrangThaiCoc,
                    hd.LyDoKhauTruCoc
                FROM HopDong hd
                INNER JOIN KhachThue kt
                    ON hd.MaKhachThue = kt.MaKhachThue
                WHERE
                    hd.MaHopDong LIKE @TuKhoa
                    OR hd.MaPhongTro LIKE @TuKhoa
                    OR hd.MaKhachThue LIKE @TuKhoa
                    OR kt.HoTen LIKE @TuKhoa
                    OR CAST(hd.TienCoc AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(hd.TienKhauTruCoc AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(hd.TienCocCanTru AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(hd.TienBoiThuongThem AS NVARCHAR) LIKE @TuKhoa
                    OR CONVERT(NVARCHAR, hd.NgayKy, 103) LIKE @TuKhoa
                    OR CONVERT(NVARCHAR, hd.NgayHetHan, 103) LIKE @TuKhoa
                    OR hd.TrangThai LIKE @TuKhoa
                    OR hd.GhiChu LIKE @TuKhoa
                ORDER BY hd.MaHopDong";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@TuKhoa", "%" + tuKhoa + "%")
            );
        }

        public DataTable LayDanhSachKhachThue()
        {
            string sql = @"
                SELECT
                    MaKhachThue,
                    HoTen
                FROM KhachThue
                WHERE ISNULL(TrangThaiKhachThue, N'Đang ở') = N'Đang ở'
                ORDER BY HoTen";

            return db.LayDuLieu(sql);
        }

        public DataTable LayDanhSachPhongTro()
        {
            string sql = @"
                SELECT MaPhongTro
                FROM PhongTro
                WHERE TrangThaiPhong NOT IN (N'Đang sửa chữa', N'Ngừng sử dụng')
                ORDER BY MaPhongTro";

            return db.LayDuLieu(sql);
        }

        public int LaySoThuTuMaHopDongLonNhat()
        {
            string sql = @"
                SELECT ISNULL(
                    MAX(TRY_CONVERT(INT, SUBSTRING(MaHopDong, 3, LEN(MaHopDong)))),
                    0
                )
                FROM HopDong
                WHERE MaHopDong LIKE N'HD%'";

            object? result = db.ExecuteScalar(sql);

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToInt32(result);
        }

        public bool KiemTraMaHopDongTonTai(string maHopDong)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HopDong
                WHERE MaHopDong = @MaHopDong";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaHopDong", maHopDong)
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

        public bool KiemTraMaKhachThueTonTai(string maKhachThue)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM KhachThue
                WHERE MaKhachThue = @MaKhachThue";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaKhachThue", maKhachThue)
            );

            return Convert.ToInt32(result) > 0;
        }

        public string LayTrangThaiPhong(string maPhongTro)
        {
            string sql = @"
                SELECT TrangThaiPhong
                FROM PhongTro
                WHERE MaPhongTro = @MaPhongTro";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro)
            );

            return result?.ToString() ?? "";
        }

        public string LayTrangThaiHopDong(string maHopDong)
        {
            string sql = @"
                SELECT TrangThai
                FROM HopDong
                WHERE MaHopDong = @MaHopDong";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaHopDong", maHopDong)
            );

            return result?.ToString() ?? "";
        }

        public string LayMaPhongTroTheoHopDong(string maHopDong)
        {
            string sql = @"
                SELECT MaPhongTro
                FROM HopDong
                WHERE MaHopDong = @MaHopDong";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaHopDong", maHopDong)
            );

            return result?.ToString() ?? "";
        }

        public string LayMaPhongTroTheoKhachThue(string maKhachThue)
        {
            string sql = @"
                SELECT MaPhongTro
                FROM KhachThue
                WHERE MaKhachThue = @MaKhachThue
                  AND ISNULL(TrangThaiKhachThue, N'Đang ở') = N'Đang ở'";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaKhachThue", maKhachThue)
            );

            if (result == null || result == DBNull.Value)
                return "";

            return result.ToString() ?? "";
        }

        public bool KiemTraPhongCoHopDongHieuLuc(
            string maPhongTro,
            string maHopDongLoaiTru)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HopDong
                WHERE MaPhongTro = @MaPhongTro
                  AND MaHopDong <> @MaHopDongLoaiTru
                  AND TrangThai = N'Còn hiệu lực'";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@MaHopDongLoaiTru", maHopDongLoaiTru)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool KiemTraKhachCoHopDongHieuLuc(
            string maKhachThue,
            string maHopDongLoaiTru)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HopDong
                WHERE MaKhachThue = @MaKhachThue
                  AND MaHopDong <> @MaHopDongLoaiTru
                  AND TrangThai = N'Còn hiệu lực'";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaKhachThue", maKhachThue),
                new SqlParameter("@MaHopDongLoaiTru", maHopDongLoaiTru)
            );

            return Convert.ToInt32(result) > 0;
        }

        public int LaySoNguoiToiDaCuaPhong(string maPhongTro)
        {
            string sql = @"
                SELECT SoNguoiToiDa
                FROM PhongTro
                WHERE MaPhongTro = @MaPhongTro";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro)
            );

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToInt32(result);
        }

        public int DemSoKhachTrongPhong(string maPhongTro)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM KhachThue
                WHERE MaPhongTro = @MaPhongTro
                  AND ISNULL(TrangThaiKhachThue, N'Đang ở') = N'Đang ở'";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro)
            );

            return Convert.ToInt32(result);
        }

        public bool ThemHopDong(HopDongDTO hopDong)
        {
            string sql = @"
                INSERT INTO HopDong
                (
                    MaHopDong,
                    MaPhongTro,
                    MaKhachThue,
                    TienCoc,
                    NgayKy,
                    NgayHetHan,
                    TrangThai,
                    GhiChu,
                    TienKhauTruCoc,
                    TienCocCanTru,
                    TienBoiThuongThem,
                    TrangThaiCoc
                )
                VALUES
                (
                    @MaHopDong,
                    @MaPhongTro,
                    @MaKhachThue,
                    @TienCoc,
                    @NgayKy,
                    @NgayHetHan,
                    @TrangThai,
                    @GhiChu,
                    0,
                    0,
                    0,
                    N'Chưa xử lý'
                )";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaHopDong", hopDong.MaHopDong),
                new SqlParameter("@MaPhongTro", hopDong.MaPhongTro),
                new SqlParameter("@MaKhachThue", hopDong.MaKhachThue),
                new SqlParameter("@TienCoc", hopDong.TienCoc),
                new SqlParameter("@NgayKy", hopDong.NgayKy.Date),
                new SqlParameter("@NgayHetHan", hopDong.NgayHetHan.Date),
                new SqlParameter("@TrangThai", hopDong.TrangThai),
                new SqlParameter("@GhiChu", GiaTriDb(hopDong.GhiChu))
            );
        }

        public bool CapNhatHopDong(HopDongDTO hopDong)
        {
            string sql = @"
                UPDATE HopDong
                SET
                    MaPhongTro = @MaPhongTro,
                    MaKhachThue = @MaKhachThue,
                    TienCoc = @TienCoc,
                    NgayKy = @NgayKy,
                    NgayHetHan = @NgayHetHan,
                    TrangThai = @TrangThai,
                    GhiChu = @GhiChu
                WHERE MaHopDong = @MaHopDong";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaHopDong", hopDong.MaHopDong),
                new SqlParameter("@MaPhongTro", hopDong.MaPhongTro),
                new SqlParameter("@MaKhachThue", hopDong.MaKhachThue),
                new SqlParameter("@TienCoc", hopDong.TienCoc),
                new SqlParameter("@NgayKy", hopDong.NgayKy.Date),
                new SqlParameter("@NgayHetHan", hopDong.NgayHetHan.Date),
                new SqlParameter("@TrangThai", hopDong.TrangThai),
                new SqlParameter("@GhiChu", GiaTriDb(hopDong.GhiChu))
            );
        }

        public bool CapNhatTrangThaiPhong(string maPhongTro, string trangThaiMoi)
        {
            string sql = @"
                UPDATE PhongTro
                SET TrangThaiPhong = @TrangThaiPhong
                WHERE MaPhongTro = @MaPhongTro
                  AND TrangThaiPhong NOT IN (N'Đang sửa chữa', N'Ngừng sử dụng')";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@TrangThaiPhong", trangThaiMoi),
                new SqlParameter("@MaPhongTro", maPhongTro)
            );
        }

        public DataTable LayThongTinKetThucHopDong(string maHopDong)
        {
            string sql = @"
                SELECT
                    hd.MaHopDong,
                    hd.MaPhongTro,
                    hd.MaKhachThue,
                    kt.HoTen AS TenKhachThue,
                    hd.TienCoc,
                    hd.NgayKy,
                    hd.NgayHetHan,
                    hd.TrangThai,
                    hd.GhiChu,
                    hd.NgayKetThucThucTe,
                    hd.TienKhauTruCoc,
                    hd.TienCocCanTru,
                    hd.TienBoiThuongThem,
                    hd.TrangThaiCoc,
                    hd.LyDoKhauTruCoc
                FROM HopDong hd
                INNER JOIN KhachThue kt
                    ON hd.MaKhachThue = kt.MaKhachThue
                WHERE hd.MaHopDong = @MaHopDong";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@MaHopDong", maHopDong)
            );
        }

        public bool CapNhatKetThucHopDong(HopDongDTO hopDong)
        {
            string sql = @"
                UPDATE HopDong
                SET
                    TrangThai = N'Đã kết thúc',
                    NgayKetThucThucTe = @NgayKetThucThucTe,
                    TienKhauTruCoc = @TienKhauTruCoc,
                    TienCocCanTru = @TienCocCanTru,
                    TienBoiThuongThem = @TienBoiThuongThem,
                    TrangThaiCoc = @TrangThaiCoc,
                    LyDoKhauTruCoc = @LyDoKhauTruCoc
                WHERE MaHopDong = @MaHopDong";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaHopDong", hopDong.MaHopDong),
                new SqlParameter("@NgayKetThucThucTe", (object?)hopDong.NgayKetThucThucTe ?? DBNull.Value),
                new SqlParameter("@TienKhauTruCoc", hopDong.TienKhauTruCoc),
                new SqlParameter("@TienCocCanTru", hopDong.TienCocCanTru),
                new SqlParameter("@TienBoiThuongThem", hopDong.TienBoiThuongThem),
                new SqlParameter("@TrangThaiCoc", hopDong.TrangThaiCoc),
                new SqlParameter("@LyDoKhauTruCoc", GiaTriDb(hopDong.LyDoKhauTruCoc))
            );
        }

        public bool ChoKhachRoiPhongTheoPhong(string maPhongTro, string maHopDong)
        {
            string ghiChuRoiPhong =
                "Rời phòng khi kết thúc hợp đồng " + maHopDong +
                " ngày " + DateTime.Now.ToString("dd/MM/yyyy");

            string sql = @"
                UPDATE KhachThue
                SET
                    MaPhongTro = NULL,
                    TrangThaiKhachThue = N'Đã rời',
                    NgayRoiPhong = CAST(GETDATE() AS DATE),
                    GhiChu =
                        CASE
                            WHEN GhiChu IS NULL OR LTRIM(RTRIM(GhiChu)) = N''
                                THEN @GhiChuRoiPhong
                            ELSE GhiChu + CHAR(13) + CHAR(10) + @GhiChuRoiPhong
                        END
                WHERE MaPhongTro = @MaPhongTro
                  AND ISNULL(TrangThaiKhachThue, N'Đang ở') = N'Đang ở'";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@GhiChuRoiPhong", ghiChuRoiPhong)
            );
        }

        public DataTable LayDanhSachKhachThueTheoPhong(string maPhongTro)
        {
            string sql = @"
                SELECT
                    MaKhachThue,
                    HoTen
                FROM KhachThue
                WHERE MaPhongTro = @MaPhongTro
                  AND ISNULL(TrangThaiKhachThue, N'Đang ở') = N'Đang ở'
                ORDER BY HoTen";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro)
            );
        }

        public DataTable LayThongTinInHopDong(string maHopDong)
        {
            string sql = @"
                SELECT
                    hd.MaHopDong,
                    hd.MaPhongTro,
                    hd.MaKhachThue,
                    kt.HoTen AS TenKhachThue,
                    kt.SoDienThoai,
                    kt.CMNDCCCD,
                    kt.NgaySinh,
                    kt.QueQuan,
                    pt.Tang,
                    pt.SoPhong,
                    pt.GiaThue,
                    hd.TienCoc,
                    hd.NgayKy,
                    hd.NgayHetHan,
                    hd.TrangThai,
                    hd.GhiChu,
                    hd.TienBoiThuongThem
                FROM HopDong hd
                INNER JOIN KhachThue kt
                    ON hd.MaKhachThue = kt.MaKhachThue
                INNER JOIN PhongTro pt
                    ON hd.MaPhongTro = pt.MaPhongTro
                WHERE hd.MaHopDong = @MaHopDong";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@MaHopDong", maHopDong)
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
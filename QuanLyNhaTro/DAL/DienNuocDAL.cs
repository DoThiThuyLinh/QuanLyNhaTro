using Microsoft.Data.SqlClient;
using QuanLyNhaTro.DTO;
using System;
using System.Data;

namespace QuanLyNhaTro.DAL
{
    public class DienNuocDAL
    {
        private DatabaseConnect db = new DatabaseConnect();

        public DataTable LayBangDien()
        {
            string sql = @"
                SELECT
                    MaDienNuoc,
                    MaPhongTro,
                    ThangNam,
                    FORMAT(ThangNam, 'MM/yyyy') AS ThangNamText,

                    SoDienCu,
                    SoDienMoi,
                    DonGiaDien,
                    TieuThuDien,
                    TienDien,

                    SoNuocCu,
                    SoNuocMoi,
                    DonGiaNuoc,
                    TieuThuNuoc,
                    TienNuoc
                FROM DienNuoc
                ORDER BY ThangNam DESC, MaPhongTro";

            return db.LayDuLieu(sql);
        }

        public DataTable LayBangNuoc()
        {
            string sql = @"
                SELECT
                    MaDienNuoc,
                    MaPhongTro,
                    ThangNam,
                    FORMAT(ThangNam, 'MM/yyyy') AS ThangNamText,

                    SoDienCu,
                    SoDienMoi,
                    DonGiaDien,
                    TieuThuDien,
                    TienDien,

                    SoNuocCu,
                    SoNuocMoi,
                    DonGiaNuoc,
                    TieuThuNuoc,
                    TienNuoc
                FROM DienNuoc
                ORDER BY ThangNam DESC, MaPhongTro";

            return db.LayDuLieu(sql);
        }

        public DataTable TimKiemBangDien(string tuKhoa)
        {
            string sql = @"
                SELECT
                    MaDienNuoc,
                    MaPhongTro,
                    ThangNam,
                    FORMAT(ThangNam, 'MM/yyyy') AS ThangNamText,

                    SoDienCu,
                    SoDienMoi,
                    DonGiaDien,
                    TieuThuDien,
                    TienDien,

                    SoNuocCu,
                    SoNuocMoi,
                    DonGiaNuoc,
                    TieuThuNuoc,
                    TienNuoc
                FROM DienNuoc
                WHERE
                    MaDienNuoc LIKE @TuKhoa
                    OR MaPhongTro LIKE @TuKhoa
                    OR FORMAT(ThangNam, 'MM/yyyy') LIKE @TuKhoa
                    OR CAST(SoDienCu AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(SoDienMoi AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(DonGiaDien AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TieuThuDien AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienDien AS NVARCHAR) LIKE @TuKhoa
                ORDER BY ThangNam DESC, MaPhongTro";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@TuKhoa", "%" + tuKhoa + "%")
            );
        }

        public DataTable TimKiemBangNuoc(string tuKhoa)
        {
            string sql = @"
                SELECT
                    MaDienNuoc,
                    MaPhongTro,
                    ThangNam,
                    FORMAT(ThangNam, 'MM/yyyy') AS ThangNamText,

                    SoDienCu,
                    SoDienMoi,
                    DonGiaDien,
                    TieuThuDien,
                    TienDien,

                    SoNuocCu,
                    SoNuocMoi,
                    DonGiaNuoc,
                    TieuThuNuoc,
                    TienNuoc
                FROM DienNuoc
                WHERE
                    MaDienNuoc LIKE @TuKhoa
                    OR MaPhongTro LIKE @TuKhoa
                    OR FORMAT(ThangNam, 'MM/yyyy') LIKE @TuKhoa
                    OR CAST(SoNuocCu AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(SoNuocMoi AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(DonGiaNuoc AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TieuThuNuoc AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(TienNuoc AS NVARCHAR) LIKE @TuKhoa
                ORDER BY ThangNam DESC, MaPhongTro";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@TuKhoa", "%" + tuKhoa + "%")
            );
        }

        public DataTable LayDanhSachMaPhongTro()
        {
            string sql = @"
                SELECT MaPhongTro
                FROM PhongTro
                ORDER BY MaPhongTro";

            return db.LayDuLieu(sql);
        }

        public int LaySoThuTuMaDienNuocLonNhat()
        {
            string sql = @"
                SELECT ISNULL(
                    MAX(TRY_CONVERT(INT, SUBSTRING(MaDienNuoc, 3, LEN(MaDienNuoc)))),
                    0
                )
                FROM DienNuoc
                WHERE MaDienNuoc LIKE N'DN%'";

            object? result = db.ExecuteScalar(sql);

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToInt32(result);
        }

        public bool KiemTraMaDienNuocTonTai(string maDienNuoc)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM DienNuoc
                WHERE MaDienNuoc = @MaDienNuoc";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaDienNuoc", maDienNuoc)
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

        public bool KiemTraPhongThangTonTai(
            string maPhongTro,
            DateTime thangNam,
            string maDienNuocLoaiTru)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM DienNuoc
                WHERE MaPhongTro = @MaPhongTro
                  AND YEAR(ThangNam) = YEAR(@ThangNam)
                  AND MONTH(ThangNam) = MONTH(@ThangNam)
                  AND MaDienNuoc <> @MaDienNuocLoaiTru";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@ThangNam", thangNam.Date),
                new SqlParameter("@MaDienNuocLoaiTru", maDienNuocLoaiTru)
            );

            return Convert.ToInt32(result) > 0;
        }

        public DataTable LayChiSoThangTruoc(string maPhongTro, DateTime thangNam)
        {
            DateTime thangTruoc = new DateTime(
                thangNam.Year,
                thangNam.Month,
                1
            ).AddMonths(-1);

            string sql = @"
                SELECT TOP 1
                    SoDienMoi,
                    SoNuocMoi
                FROM DienNuoc
                WHERE MaPhongTro = @MaPhongTro
                  AND YEAR(ThangNam) = YEAR(@ThangTruoc)
                  AND MONTH(ThangNam) = MONTH(@ThangTruoc)";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@ThangTruoc", thangTruoc)
            );
        }

        public DataTable LayChiSoThangSau(string maPhongTro, DateTime thangNam)
        {
            DateTime thangSau = new DateTime(
                thangNam.Year,
                thangNam.Month,
                1
            ).AddMonths(1);

            string sql = @"
                SELECT TOP 1
                    SoDienCu,
                    SoNuocCu
                FROM DienNuoc
                WHERE MaPhongTro = @MaPhongTro
                  AND YEAR(ThangNam) = YEAR(@ThangSau)
                  AND MONTH(ThangNam) = MONTH(@ThangSau)";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@ThangSau", thangSau)
            );
        }

        public bool KiemTraHoaDonDaThanhToan(string maPhongTro, DateTime thangNam)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HoaDon
                WHERE MaPhongTro = @MaPhongTro
                  AND YEAR(ThangNam) = YEAR(@ThangNam)
                  AND MONTH(ThangNam) = MONTH(@ThangNam)
                  AND TrangThai = N'Đã thanh toán'";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@ThangNam", thangNam.Date)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool KiemTraHoaDonDaThanhToanTheoMaDienNuoc(string maDienNuoc)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HoaDon hd
                INNER JOIN DienNuoc dn
                    ON hd.MaPhongTro = dn.MaPhongTro
                   AND YEAR(hd.ThangNam) = YEAR(dn.ThangNam)
                   AND MONTH(hd.ThangNam) = MONTH(dn.ThangNam)
                WHERE dn.MaDienNuoc = @MaDienNuoc
                  AND hd.TrangThai = N'Đã thanh toán'";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaDienNuoc", maDienNuoc)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool KiemTraCoDuLieuThangSauTheoMaDienNuoc(string maDienNuoc)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM DienNuoc dnHienTai
                INNER JOIN DienNuoc dnThangSau
                    ON dnThangSau.MaPhongTro = dnHienTai.MaPhongTro
                   AND YEAR(dnThangSau.ThangNam) = YEAR(DATEADD(MONTH, 1, dnHienTai.ThangNam))
                   AND MONTH(dnThangSau.ThangNam) = MONTH(DATEADD(MONTH, 1, dnHienTai.ThangNam))
                WHERE dnHienTai.MaDienNuoc = @MaDienNuoc";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaDienNuoc", maDienNuoc)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool ThemDienNuoc(DienNuocDTO dienNuoc)
        {
            string sql = @"
                INSERT INTO DienNuoc
                (
                    MaDienNuoc,
                    MaPhongTro,
                    ThangNam,

                    SoDienCu,
                    SoDienMoi,
                    TieuThuDien,
                    TienDien,

                    SoNuocCu,
                    SoNuocMoi,
                    TieuThuNuoc,
                    TienNuoc,

                    DonGiaDien,
                    DonGiaNuoc
                )
                VALUES
                (
                    @MaDienNuoc,
                    @MaPhongTro,
                    @ThangNam,

                    @SoDienCu,
                    @SoDienMoi,
                    @TieuThuDien,
                    @TienDien,

                    @SoNuocCu,
                    @SoNuocMoi,
                    @TieuThuNuoc,
                    @TienNuoc,

                    @DonGiaDien,
                    @DonGiaNuoc
                )";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaDienNuoc", dienNuoc.MaDienNuoc),
                new SqlParameter("@MaPhongTro", dienNuoc.MaPhongTro),
                new SqlParameter("@ThangNam", dienNuoc.ThangNam.Date),

                new SqlParameter("@SoDienCu", dienNuoc.SoDienCu),
                new SqlParameter("@SoDienMoi", dienNuoc.SoDienMoi),
                new SqlParameter("@TieuThuDien", dienNuoc.TieuThuDien),
                new SqlParameter("@TienDien", dienNuoc.TienDien),

                new SqlParameter("@SoNuocCu", dienNuoc.SoNuocCu),
                new SqlParameter("@SoNuocMoi", dienNuoc.SoNuocMoi),
                new SqlParameter("@TieuThuNuoc", dienNuoc.TieuThuNuoc),
                new SqlParameter("@TienNuoc", dienNuoc.TienNuoc),

                new SqlParameter("@DonGiaDien", dienNuoc.DonGiaDien),
                new SqlParameter("@DonGiaNuoc", dienNuoc.DonGiaNuoc)
            );
        }

        public bool CapNhatDienNuoc(DienNuocDTO dienNuoc)
        {
            string sql = @"
                UPDATE DienNuoc
                SET
                    MaPhongTro = @MaPhongTro,
                    ThangNam = @ThangNam,

                    SoDienCu = @SoDienCu,
                    SoDienMoi = @SoDienMoi,
                    TieuThuDien = @TieuThuDien,
                    TienDien = @TienDien,

                    SoNuocCu = @SoNuocCu,
                    SoNuocMoi = @SoNuocMoi,
                    TieuThuNuoc = @TieuThuNuoc,
                    TienNuoc = @TienNuoc,

                    DonGiaDien = @DonGiaDien,
                    DonGiaNuoc = @DonGiaNuoc
                WHERE MaDienNuoc = @MaDienNuoc";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaDienNuoc", dienNuoc.MaDienNuoc),
                new SqlParameter("@MaPhongTro", dienNuoc.MaPhongTro),
                new SqlParameter("@ThangNam", dienNuoc.ThangNam.Date),

                new SqlParameter("@SoDienCu", dienNuoc.SoDienCu),
                new SqlParameter("@SoDienMoi", dienNuoc.SoDienMoi),
                new SqlParameter("@TieuThuDien", dienNuoc.TieuThuDien),
                new SqlParameter("@TienDien", dienNuoc.TienDien),

                new SqlParameter("@SoNuocCu", dienNuoc.SoNuocCu),
                new SqlParameter("@SoNuocMoi", dienNuoc.SoNuocMoi),
                new SqlParameter("@TieuThuNuoc", dienNuoc.TieuThuNuoc),
                new SqlParameter("@TienNuoc", dienNuoc.TienNuoc),

                new SqlParameter("@DonGiaDien", dienNuoc.DonGiaDien),
                new SqlParameter("@DonGiaNuoc", dienNuoc.DonGiaNuoc)
            );
        }

        public bool XoaDienNuoc(string maDienNuoc)
        {
            string sql = @"
                DELETE FROM DienNuoc
                WHERE MaDienNuoc = @MaDienNuoc";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaDienNuoc", maDienNuoc)
            );
        }
    }
}
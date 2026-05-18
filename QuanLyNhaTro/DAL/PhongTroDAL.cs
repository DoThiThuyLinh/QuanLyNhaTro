#pragma warning disable
using Microsoft.Data.SqlClient;
using QuanLyNhaTro.DTO;
using System;
using System.Data;

namespace QuanLyNhaTro.DAL
{
    public class PhongTroDAL
    {
        private DatabaseConnect db = new DatabaseConnect();

        public DataTable LayDanhSachPhongTro()
        {
            string sql = @"
                SELECT
                    pt.MaPhongTro,
                    pt.Tang,
                    pt.SoPhong,
                    pt.GiaThue,
                    pt.TrangThaiPhong,
                    pt.SoNguoiToiDa,

                    ISNULL(
                        STUFF(
                            (
                                SELECT N', ' + kt.HoTen
                                FROM KhachThue kt
                                WHERE kt.MaPhongTro = pt.MaPhongTro
                                  AND ISNULL(kt.TrangThaiKhachThue, N'Đang ở') = N'Đang ở'
                                FOR XML PATH(''), TYPE
                            ).value('.', 'NVARCHAR(MAX)'),
                            1,
                            2,
                            N''
                        ),
                        N''
                    ) AS TenThanhVienPhong,

                    pt.MoTa,
                    pt.NgayTao
                FROM PhongTro pt
                ORDER BY pt.MaPhongTro";

            return db.LayDuLieu(sql);
        }

        public DataTable TimKiemPhongTro(string tuKhoa)
        {
            string sql = @"
                SELECT
                    pt.MaPhongTro,
                    pt.Tang,
                    pt.SoPhong,
                    pt.GiaThue,
                    pt.TrangThaiPhong,
                    pt.SoNguoiToiDa,

                    ISNULL(
                        STUFF(
                            (
                                SELECT N', ' + kt.HoTen
                                FROM KhachThue kt
                                WHERE kt.MaPhongTro = pt.MaPhongTro
                                  AND ISNULL(kt.TrangThaiKhachThue, N'Đang ở') = N'Đang ở'
                                FOR XML PATH(''), TYPE
                            ).value('.', 'NVARCHAR(MAX)'),
                            1,
                            2,
                            N''
                        ),
                        N''
                    ) AS TenThanhVienPhong,

                    pt.MoTa,
                    pt.NgayTao
                FROM PhongTro pt
                WHERE
                    pt.MaPhongTro LIKE @TuKhoa
                    OR CAST(pt.Tang AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(pt.SoPhong AS NVARCHAR) LIKE @TuKhoa
                    OR CAST(pt.GiaThue AS NVARCHAR) LIKE @TuKhoa
                    OR pt.TrangThaiPhong LIKE @TuKhoa
                    OR pt.MoTa LIKE @TuKhoa
                    OR EXISTS
                    (
                        SELECT 1
                        FROM KhachThue kt
                        WHERE kt.MaPhongTro = pt.MaPhongTro
                          AND ISNULL(kt.TrangThaiKhachThue, N'Đang ở') = N'Đang ở'
                          AND kt.HoTen LIKE @TuKhoa
                    )
                ORDER BY pt.MaPhongTro";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@TuKhoa", "%" + tuKhoa + "%")
            );
        }

        public int LaySoThuTuMaPhongLonNhat()
        {
            string sql = @"
                SELECT ISNULL(
                    MAX(
                        TRY_CONVERT(
                            INT, 
                            SUBSTRING(MaPhongTro, 3, LEN(MaPhongTro))
                        )
                    ), 
                    0
                )
                FROM PhongTro
                WHERE MaPhongTro LIKE N'PT%'";

            object? result = db.ExecuteScalar(sql);

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToInt32(result);
        }

        public DataTable LayDanhSachTrangThaiPhong()
        {
            string sql = @"
                SELECT DISTINCT TrangThaiPhong
                FROM PhongTro
                WHERE TrangThaiPhong IS NOT NULL
                  AND LTRIM(RTRIM(TrangThaiPhong)) <> N''
                ORDER BY TrangThaiPhong";

            return db.LayDuLieu(sql);
        }

        public bool KiemTraMaPhongTonTai(string maPhongTro)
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

        public bool KiemTraViTriPhongTonTai(int tang, int soPhong, string maPhongTro)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM PhongTro
                WHERE Tang = @Tang
                  AND SoPhong = @SoPhong
                  AND MaPhongTro <> @MaPhongTro";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@Tang", tang),
                new SqlParameter("@SoPhong", soPhong),
                new SqlParameter("@MaPhongTro", maPhongTro)
            );

            return Convert.ToInt32(result) > 0;
        }

        public int DemSoKhachDangOTrongPhong(string maPhongTro)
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

            if (result == null || result == DBNull.Value)
                return "";

            return result.ToString() ?? "";
        }

        public bool ThemPhongTro(PhongTroDTO phong)
        {
            string sql = @"
                INSERT INTO PhongTro
                (
                    MaPhongTro,
                    Tang,
                    SoPhong,
                    GiaThue,
                    TrangThaiPhong,
                    SoNguoiToiDa,
                    MoTa
                )
                VALUES
                (
                    @MaPhongTro,
                    @Tang,
                    @SoPhong,
                    @GiaThue,
                    @TrangThaiPhong,
                    @SoNguoiToiDa,
                    @MoTa
                )";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaPhongTro", phong.MaPhongTro),
                new SqlParameter("@Tang", phong.Tang),
                new SqlParameter("@SoPhong", phong.SoPhong),
                new SqlParameter("@GiaThue", phong.GiaThue),
                new SqlParameter("@TrangThaiPhong", phong.TrangThaiPhong),
                new SqlParameter("@SoNguoiToiDa", phong.SoNguoiToiDa),
                new SqlParameter("@MoTa", phong.MoTa ?? "")
            );
        }

        public bool CapNhatPhongTro(PhongTroDTO phong)
        {
            string sql = @"
                UPDATE PhongTro
                SET
                    Tang = @Tang,
                    SoPhong = @SoPhong,
                    GiaThue = @GiaThue,
                    TrangThaiPhong = @TrangThaiPhong,
                    SoNguoiToiDa = @SoNguoiToiDa,
                    MoTa = @MoTa
                WHERE MaPhongTro = @MaPhongTro";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaPhongTro", phong.MaPhongTro),
                new SqlParameter("@Tang", phong.Tang),
                new SqlParameter("@SoPhong", phong.SoPhong),
                new SqlParameter("@GiaThue", phong.GiaThue),
                new SqlParameter("@TrangThaiPhong", phong.TrangThaiPhong),
                new SqlParameter("@SoNguoiToiDa", phong.SoNguoiToiDa),
                new SqlParameter("@MoTa", phong.MoTa ?? "")
            );
        }

        public bool XoaPhongTro(string maPhongTro)
        {
            string sql = @"
                DELETE FROM PhongTro
                WHERE MaPhongTro = @MaPhongTro";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro)
            );
        }
    }
}
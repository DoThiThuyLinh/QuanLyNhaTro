using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace QuanLyNhaTro.DAL
{
    public class ThongKeBaoCaoDAL
    {
        private DatabaseConnect db = new DatabaseConnect();

        public DataTable LayThongKePhongTro()
        {
            string sql = @"
                SELECT
                    ISNULL(SUM(CASE 
                        WHEN LTRIM(RTRIM(ISNULL(TrangThaiPhong, N''))) = N'Trống' 
                        THEN 1 ELSE 0 
                    END), 0) AS SoPhongTrong,

                    ISNULL(SUM(CASE 
                        WHEN LTRIM(RTRIM(ISNULL(TrangThaiPhong, N''))) = N'Đang cho thuê' 
                        THEN 1 ELSE 0 
                    END), 0) AS SoPhongDangChoThue,

                    COUNT(*) AS TongPhong
                FROM PhongTro";

            return db.LayDuLieu(sql);
        }

        public DataTable LayThongKeKhachThue()
        {
            string sql = @"
                SELECT
                    ISNULL(SUM(CASE 
                        WHEN LTRIM(RTRIM(ISNULL(GioiTinh, N''))) = N'Nam' 
                        THEN 1 ELSE 0 
                    END), 0) AS SoKhachNam,

                    ISNULL(SUM(CASE 
                        WHEN LTRIM(RTRIM(ISNULL(GioiTinh, N''))) = N'Nữ' 
                        THEN 1 ELSE 0 
                    END), 0) AS SoKhachNu,

                    COUNT(*) AS TongKhach
                FROM KhachThue";

            return db.LayDuLieu(sql);
        }

        public DataTable LayThongKeHopDong()
        {
            string sql = @"
                SELECT
                    ISNULL(SUM(CASE 
                        WHEN LTRIM(RTRIM(ISNULL(TrangThai, N''))) = N'Còn hiệu lực' 
                        THEN 1 ELSE 0 
                    END), 0) AS SoHopDongConHieuLuc,

                    ISNULL(SUM(CASE 
                        WHEN LTRIM(RTRIM(ISNULL(TrangThai, N''))) = N'Hết hạn' 
                        THEN 1 ELSE 0 
                    END), 0) AS SoHopDongHetHan,

                    ISNULL(SUM(CASE 
                        WHEN LTRIM(RTRIM(ISNULL(TrangThai, N''))) = N'Đã kết thúc' 
                        THEN 1 ELSE 0 
                    END), 0) AS SoHopDongDaKetThuc,

                    ISNULL(SUM(CASE 
                        WHEN LTRIM(RTRIM(ISNULL(TrangThai, N''))) = N'Đã hủy' 
                        THEN 1 ELSE 0 
                    END), 0) AS SoHopDongDaHuy,

                    COUNT(*) AS TongHopDong
                FROM HopDong";

            return db.LayDuLieu(sql);
        }

        public DataTable LayDanhSachNamDoanhThu()
        {
            string sql = @"
                SELECT DISTINCT YEAR(ThangNam) AS Nam
                FROM HoaDon
                WHERE ThangNam IS NOT NULL
                ORDER BY Nam DESC";

            return db.LayDuLieu(sql);
        }

        public DataTable LayDoanhThuTheoThang(int nam)
        {
            string sql = @"
                WITH ThangTrongNam AS
                (
                    SELECT 1 AS Thang
                    UNION ALL SELECT 2
                    UNION ALL SELECT 3
                    UNION ALL SELECT 4
                    UNION ALL SELECT 5
                    UNION ALL SELECT 6
                    UNION ALL SELECT 7
                    UNION ALL SELECT 8
                    UNION ALL SELECT 9
                    UNION ALL SELECT 10
                    UNION ALL SELECT 11
                    UNION ALL SELECT 12
                ),
                DoanhThuHoaDon AS
                (
                    SELECT
                        MONTH(ThangNam) AS Thang,

                        SUM(ISNULL(TienPhong, 0)) AS TongTienPhong,
                        SUM(ISNULL(TienNuoc, 0)) AS TongTienNuoc,
                        SUM(ISNULL(TienDien, 0)) AS TongTienDien,

                        SUM(
                            ISNULL(TienVeSinh, 0)
                            + ISNULL(TienInternet, 0)
                            + ISNULL(TienDichVuKhac, 0)
                            + ISNULL(TienBoiThuongThem, 0)
                            - ISNULL(TienHoanCoc, 0)
                        ) AS TongTienDichVu,

                        SUM(ISNULL(TongTien, 0)) AS TongDoanhThu
                    FROM HoaDon
                    WHERE YEAR(ThangNam) = @Nam
                      AND LTRIM(RTRIM(ISNULL(TrangThai, N''))) = N'Đã thanh toán'
                    GROUP BY MONTH(ThangNam)
                )
                SELECT
                    RIGHT('0' + CAST(t.Thang AS VARCHAR(2)), 2)
                        + N' - ' + CAST(@Nam AS VARCHAR(4)) AS ThangNam,

                    ISNULL(dt.TongTienPhong, 0) AS TongTienPhong,
                    ISNULL(dt.TongTienNuoc, 0) AS TongTienNuoc,
                    ISNULL(dt.TongTienDien, 0) AS TongTienDien,
                    ISNULL(dt.TongTienDichVu, 0) AS TongTienDichVu,
                    ISNULL(dt.TongDoanhThu, 0) AS TongDoanhThu
                FROM ThangTrongNam t
                LEFT JOIN DoanhThuHoaDon dt
                    ON dt.Thang = t.Thang
                ORDER BY t.Thang";

            return db.LayDuLieu(
                sql,
                new SqlParameter("@Nam", nam)
            );
        }
    }
}
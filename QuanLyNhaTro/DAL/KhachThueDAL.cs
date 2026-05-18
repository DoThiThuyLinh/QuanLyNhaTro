using Microsoft.Data.SqlClient;
using QuanLyNhaTro.DTO;
using System;
using System.Data;

namespace QuanLyNhaTro.DAL
{
    public class KhachThueDAL
    {
        private DatabaseConnect db = new DatabaseConnect();

        public DataTable LayDanhSachKhachThue()
        {
            string sql = @"
                SELECT
                    MaKhachThue,
                    MaPhongTro,
                    HoTen,
                    SoDienThoai,
                    CMNDCCCD,
                    NgaySinh,
                    GioiTinh,
                    QueQuan,
                    GhiChu
                FROM KhachThue
                ORDER BY MaKhachThue";

            return db.LayDuLieu(sql);
        }

        public DataTable TimKiemKhachThue(string tuKhoa)
        {
            string sql = @"
                SELECT
                    MaKhachThue,
                    MaPhongTro,
                    HoTen,
                    SoDienThoai,
                    CMNDCCCD,
                    NgaySinh,
                    GioiTinh,
                    QueQuan,
                    GhiChu
                FROM KhachThue
                WHERE
                    MaKhachThue LIKE @TuKhoa
                    OR MaPhongTro LIKE @TuKhoa
                    OR HoTen LIKE @TuKhoa
                    OR SoDienThoai LIKE @TuKhoa
                    OR CMNDCCCD LIKE @TuKhoa
                    OR GioiTinh LIKE @TuKhoa
                    OR QueQuan LIKE @TuKhoa
                    OR GhiChu LIKE @TuKhoa
                ORDER BY MaKhachThue";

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

        public int LaySoThuTuMaKhachThueLonNhat()
        {
            string sql = @"
                SELECT ISNULL(
                    MAX(TRY_CONVERT(INT, SUBSTRING(MaKhachThue, 3, LEN(MaKhachThue)))),
                    0
                )
                FROM KhachThue
                WHERE MaKhachThue LIKE N'KT%'";

            object? result = db.ExecuteScalar(sql);

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToInt32(result);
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

        public bool KiemTraSoDienThoaiTonTai(string soDienThoai, string maKhachThue)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM KhachThue
                WHERE SoDienThoai = @SoDienThoai
                  AND MaKhachThue <> @MaKhachThue";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@SoDienThoai", soDienThoai),
                new SqlParameter("@MaKhachThue", maKhachThue)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool KiemTraCMNDCCCDTonTai(string cmndcccd, string maKhachThue)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM KhachThue
                WHERE CMNDCCCD = @CMNDCCCD
                  AND MaKhachThue <> @MaKhachThue";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@CMNDCCCD", cmndcccd),
                new SqlParameter("@MaKhachThue", maKhachThue)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool KiemTraKhachLaDaiDienHopDongHieuLuc(string maKhachThue)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HopDong
                WHERE MaKhachThue = @MaKhachThue
                  AND TrangThai = N'Còn hiệu lực'";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaKhachThue", maKhachThue)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool KiemTraKhachCoHopDongLienQuan(string maKhachThue)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HopDong
                WHERE MaKhachThue = @MaKhachThue";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaKhachThue", maKhachThue)
            );

            return Convert.ToInt32(result) > 0;
        }

        public int LaySoNguoiHienTaiTrongPhong(string maPhongTro, string maKhachThueLoaiTru)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM KhachThue
                WHERE MaPhongTro = @MaPhongTro
                  AND MaKhachThue <> @MaKhachThueLoaiTru";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhongTro", maPhongTro),
                new SqlParameter("@MaKhachThueLoaiTru", maKhachThueLoaiTru)
            );

            return Convert.ToInt32(result);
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

        public string LayMaPhongTroTheoKhachThue(string maKhachThue)
        {
            string sql = @"
                SELECT MaPhongTro
                FROM KhachThue
                WHERE MaKhachThue = @MaKhachThue";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@MaKhachThue", maKhachThue)
            );

            if (result == null || result == DBNull.Value)
                return "";

            return result.ToString() ?? "";
        }

        public bool ThemKhachThue(KhachThueDTO khachThue)
        {
            string sql = @"
                INSERT INTO KhachThue
                (
                    MaKhachThue,
                    MaPhongTro,
                    HoTen,
                    SoDienThoai,
                    CMNDCCCD,
                    NgaySinh,
                    GioiTinh,
                    QueQuan,
                    GhiChu
                )
                VALUES
                (
                    @MaKhachThue,
                    @MaPhongTro,
                    @HoTen,
                    @SoDienThoai,
                    @CMNDCCCD,
                    @NgaySinh,
                    @GioiTinh,
                    @QueQuan,
                    @GhiChu
                )";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaKhachThue", khachThue.MaKhachThue),
                new SqlParameter("@MaPhongTro", khachThue.MaPhongTro),
                new SqlParameter("@HoTen", khachThue.HoTen),
                new SqlParameter("@SoDienThoai", khachThue.SoDienThoai),
                new SqlParameter("@CMNDCCCD", khachThue.CMNDCCCD),
                new SqlParameter("@NgaySinh", khachThue.NgaySinh.Date),
                new SqlParameter("@GioiTinh", khachThue.GioiTinh),
                new SqlParameter("@QueQuan", GiaTriDb(khachThue.QueQuan)),
                new SqlParameter("@GhiChu", GiaTriDb(khachThue.GhiChu))
            );
        }

        public bool CapNhatKhachThue(KhachThueDTO khachThue)
        {
            string sql = @"
                UPDATE KhachThue
                SET
                    MaPhongTro = @MaPhongTro,
                    HoTen = @HoTen,
                    SoDienThoai = @SoDienThoai,
                    CMNDCCCD = @CMNDCCCD,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    QueQuan = @QueQuan,
                    GhiChu = @GhiChu
                WHERE MaKhachThue = @MaKhachThue";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaKhachThue", khachThue.MaKhachThue),
                new SqlParameter("@MaPhongTro", khachThue.MaPhongTro),
                new SqlParameter("@HoTen", khachThue.HoTen),
                new SqlParameter("@SoDienThoai", khachThue.SoDienThoai),
                new SqlParameter("@CMNDCCCD", khachThue.CMNDCCCD),
                new SqlParameter("@NgaySinh", khachThue.NgaySinh.Date),
                new SqlParameter("@GioiTinh", khachThue.GioiTinh),
                new SqlParameter("@QueQuan", GiaTriDb(khachThue.QueQuan)),
                new SqlParameter("@GhiChu", GiaTriDb(khachThue.GhiChu))
            );
        }

        public bool XoaKhachThue(string maKhachThue)
        {
            string sql = @"
                DELETE FROM KhachThue
                WHERE MaKhachThue = @MaKhachThue";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@MaKhachThue", maKhachThue)
            );
        }

        public bool CapNhatTrangThaiPhong(string maPhongTro)
        {
            string sqlDem = @"
                SELECT COUNT(*)
                FROM KhachThue
                WHERE MaPhongTro = @MaPhongTro";

            object? result = db.ExecuteScalar(
                sqlDem,
                new SqlParameter("@MaPhongTro", maPhongTro)
            );

            int soKhach = Convert.ToInt32(result);
            string trangThaiMoi = soKhach > 0 ? "Đang cho thuê" : "Trống";

            return CapNhatTrangThaiPhong(maPhongTro, trangThaiMoi);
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

        private object GiaTriDb(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
                return DBNull.Value;

            return giaTri.Trim();
        }
    }
}
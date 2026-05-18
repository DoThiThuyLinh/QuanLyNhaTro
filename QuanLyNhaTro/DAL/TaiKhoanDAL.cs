using Microsoft.Data.SqlClient;
using QuanLyNhaTro.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace QuanLyNhaTro.DAL
{
    internal class TaiKhoanDAL
    {
        private DatabaseConnect db = new DatabaseConnect();

        public bool KiemTraTenDangNhapTonTai(string tenDangNhap)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@TenDangNhap", tenDangNhap)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool KiemTraEmailTonTai(string email)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM TaiKhoan
                WHERE Email = @Email";

            object? result = db.ExecuteScalar(
                sql,
                new SqlParameter("@Email", email)
            );

            return Convert.ToInt32(result) > 0;
        }

        public bool DangKy(TaiKhoanDTO taiKhoan)
        {
            string sql = @"
                INSERT INTO TaiKhoan
                (
                    TenDangNhap,
                    Email,
                    MatKhau,
                    VaiTro,
                    TrangThai,
                    NgayTao
                )
                VALUES
                (
                    @TenDangNhap,
                    @Email,
                    @MatKhau,
                    @VaiTro,
                    @TrangThai,
                    GETDATE()
                )";

            return db.ThucThiLenh(
                sql,
                new SqlParameter("@TenDangNhap", taiKhoan.TenDangNhap),
                new SqlParameter("@Email", taiKhoan.Email),
                new SqlParameter("@MatKhau", taiKhoan.MatKhau),
                new SqlParameter("@VaiTro", taiKhoan.VaiTro),
                new SqlParameter("@TrangThai", taiKhoan.TrangThai)
            );
        }

        public TaiKhoanDTO? DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"
                SELECT 
                    MaTaiKhoan,
                    TenDangNhap,
                    Email,
                    MatKhau,
                    VaiTro,
                    TrangThai,
                    NgayTao
                FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap
                  AND MatKhau = @MatKhau";

            DataTable dt = db.LayDuLieu(
                sql,
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhau)
            );

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            TaiKhoanDTO taiKhoan = new TaiKhoanDTO
            {
                MaTaiKhoan = Convert.ToInt32(row["MaTaiKhoan"]),
                TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                Email = row["Email"].ToString() ?? "",
                MatKhau = row["MatKhau"].ToString() ?? "",
                VaiTro = row["VaiTro"].ToString() ?? "",
                TrangThai = Convert.ToBoolean(row["TrangThai"]),
                NgayTao = Convert.ToDateTime(row["NgayTao"])
            };

            return taiKhoan;
        }
        public TaiKhoanDTO? LayTaiKhoanTheoMa(int maTaiKhoan)
        {
            string sql = @"
        SELECT 
            MaTaiKhoan,
            TenDangNhap,
            Email,
            MatKhau,
            VaiTro,
            TrangThai,
            NgayTao
        FROM TaiKhoan
        WHERE MaTaiKhoan = @MaTaiKhoan";

            DataTable dt = db.LayDuLieu(
                sql,
                new Microsoft.Data.SqlClient.SqlParameter("@MaTaiKhoan", maTaiKhoan)
            );

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            TaiKhoanDTO taiKhoan = new TaiKhoanDTO
            {
                MaTaiKhoan = Convert.ToInt32(row["MaTaiKhoan"]),
                TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                Email = row["Email"].ToString() ?? "",
                MatKhau = row["MatKhau"].ToString() ?? "",
                VaiTro = row["VaiTro"].ToString() ?? "",
                TrangThai = Convert.ToBoolean(row["TrangThai"]),
                NgayTao = Convert.ToDateTime(row["NgayTao"])
            };

            return taiKhoan;
        }
    }
}

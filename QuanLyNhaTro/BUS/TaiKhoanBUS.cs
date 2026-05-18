using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace QuanLyNhaTro.BUS
{
    internal class TaiKhoanBUS
    {
        private TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        public bool DangKy(
            string tenDangNhap,
            string email,
            string matKhau,
            string xacNhanMatKhau,
            out string thongBao)
        {
            tenDangNhap = tenDangNhap.Trim();
            email = email.Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                thongBao = "Vui lòng nhập tên đăng nhập.";
                return false;
            }

            if (tenDangNhap.Length < 3)
            {
                thongBao = "Tên đăng nhập phải có ít nhất 3 ký tự.";
                return false;
            }

            if (tenDangNhap.Length > 50)
            {
                thongBao = "Tên đăng nhập không được vượt quá 50 ký tự.";
                return false;
            }

            if (!Regex.IsMatch(tenDangNhap, @"^[a-zA-Z0-9_]+$"))
            {
                thongBao = "Tên đăng nhập chỉ được chứa chữ cái, chữ số và dấu gạch dưới.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                thongBao = "Vui lòng nhập email.";
                return false;
            }

            if (email.Length > 100)
            {
                thongBao = "Email không được vượt quá 100 ký tự.";
                return false;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                thongBao = "Email không đúng định dạng.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                thongBao = "Vui lòng nhập mật khẩu.";
                return false;
            }

            if (matKhau.Length < 6)
            {
                thongBao = "Mật khẩu phải có tối thiểu 6 ký tự.";
                return false;
            }

            bool coChuHoa = matKhau.Any(char.IsUpper);
            bool coChuSo = matKhau.Any(char.IsDigit);

            if (!coChuHoa && !coChuSo)
            {
                thongBao = "Mật khẩu phải chứa ít nhất 1 ký tự viết hoa hoặc ít nhất 1 ký tự số.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                thongBao = "Vui lòng nhập xác nhận mật khẩu.";
                return false;
            }

            if (matKhau != xacNhanMatKhau)
            {
                thongBao = "Xác nhận mật khẩu không khớp.";
                return false;
            }

            if (taiKhoanDAL.KiemTraTenDangNhapTonTai(tenDangNhap))
            {
                thongBao = "Tên đăng nhập đã tồn tại.";
                return false;
            }

            if (taiKhoanDAL.KiemTraEmailTonTai(email))
            {
                thongBao = "Email đã được sử dụng.";
                return false;
            }

            TaiKhoanDTO taiKhoan = new TaiKhoanDTO
            {
                TenDangNhap = tenDangNhap,
                Email = email,
                MatKhau = matKhau,
                VaiTro = "Người dùng",
                TrangThai = true
            };

            bool ketQua = taiKhoanDAL.DangKy(taiKhoan);

            thongBao = ketQua
                ? "Đăng ký tài khoản thành công."
                : "Đăng ký thất bại. Vui lòng kiểm tra lại cơ sở dữ liệu.";

            return ketQua;
        }

        public bool DangNhap(
            string tenDangNhap,
            string matKhau,
            out TaiKhoanDTO? taiKhoan,
            out string thongBao)
        {
            taiKhoan = null;

            tenDangNhap = tenDangNhap.Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                thongBao = "Vui lòng nhập tên đăng nhập.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                thongBao = "Vui lòng nhập mật khẩu.";
                return false;
            }

            try
            {
                taiKhoan = taiKhoanDAL.DangNhap(tenDangNhap, matKhau);

                if (taiKhoan == null)
                {
                    thongBao = "Tên đăng nhập hoặc mật khẩu không đúng.";
                    return false;
                }

                if (taiKhoan.TrangThai == false)
                {
                    thongBao = "Tài khoản này đã bị khóa.";
                    return false;
                }

                thongBao = "Đăng nhập thành công.";
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi hệ thống khi đăng nhập: " + ex.Message;
                return false;
            }
        }
        public TaiKhoanDTO? LayTaiKhoanTheoMa(int maTaiKhoan, out string thongBao)
        {
            thongBao = "";

            if (maTaiKhoan <= 0)
            {
                thongBao = "Mã tài khoản không hợp lệ.";
                return null;
            }

            try
            {
                TaiKhoanDTO? taiKhoan = taiKhoanDAL.LayTaiKhoanTheoMa(maTaiKhoan);

                if (taiKhoan == null)
                {
                    thongBao = "Không tìm thấy tài khoản.";
                    return null;
                }

                if (taiKhoan.TrangThai == false)
                {
                    thongBao = "Tài khoản đã bị khóa.";
                    return null;
                }

                return taiKhoan;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi khi lấy thông tin tài khoản: " + ex.Message;
                return null;
            }
        }
    }


}

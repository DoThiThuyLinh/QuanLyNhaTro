#pragma warning disable
using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace QuanLyNhaTro.BUS
{
    public class HoaDonBUS
    {
        private HoaDonDAL hoaDonDAL = new HoaDonDAL();

        public DataTable LayDanhSachHoaDon()
        {
            return hoaDonDAL.LayDanhSachHoaDon();
        }

        public DataTable TimKiemHoaDon(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return hoaDonDAL.LayDanhSachHoaDon();

            return hoaDonDAL.TimKiemHoaDon(tuKhoa);
        }

        public string TaoMaHoaDonMoi()
        {
            int soLonNhat = hoaDonDAL.LaySoThuTuMaHoaDonLonNhat();
            int soMoi = soLonNhat + 1;

            return "HDO" + soMoi.ToString("000");
        }

        public List<string> LayDanhSachTrangThai()
        {
            return new List<string>()
            {
                "Chưa thanh toán",
                "Đã thanh toán",
                "Đã hủy"
            };
        }

        public DataTable LayThongTinPhongVaDienNuoc(string maPhongTro, DateTime thangNam)
        {
            maPhongTro = maPhongTro.Trim();

            if (string.IsNullOrWhiteSpace(maPhongTro))
                return new DataTable();

            return hoaDonDAL.LayThongTinPhongVaDienNuoc(maPhongTro, thangNam);
        }

        public DataTable LayTienKetThucHopDongTheoPhongThang(string maPhongTro, DateTime thangNam)
        {
            maPhongTro = maPhongTro.Trim();

            if (string.IsNullOrWhiteSpace(maPhongTro))
                return new DataTable();

            return hoaDonDAL.LayTienKetThucHopDongTheoPhongThang(maPhongTro, thangNam);
        }

        public bool ThemHoaDon(HoaDonDTO hoaDon, out string thongBao)
        {
            ChuanHoaDuLieu(hoaDon);

            string loi = KiemTraDuLieuHoaDon(hoaDon);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (hoaDon.TrangThai != "Chưa thanh toán")
            {
                thongBao = "Hóa đơn mới phải có trạng thái Chưa thanh toán.";
                return false;
            }

            if (hoaDonDAL.KiemTraMaHoaDonTonTai(hoaDon.MaHoaDon))
            {
                thongBao = "Mã hóa đơn đã tồn tại. Vui lòng nhấn Hiển thị để tạo mã mới.";
                return false;
            }

            if (!hoaDonDAL.KiemTraMaPhongTroTonTai(hoaDon.MaPhongTro))
            {
                thongBao = "Mã phòng trọ không tồn tại.";
                return false;
            }

            if (hoaDonDAL.KiemTraHoaDonTheoPhongThangTonTai(
                hoaDon.MaPhongTro,
                hoaDon.ThangNam,
                hoaDon.MaHoaDon))
            {
                thongBao = "Phòng này đã có hóa đơn trong tháng được chọn.";
                return false;
            }

            hoaDon.TongTien = TinhTongTien(hoaDon);

            bool ketQua = hoaDonDAL.ThemHoaDon(hoaDon);

            thongBao = ketQua
                ? "Thêm hóa đơn thành công."
                : "Thêm hóa đơn thất bại.";

            return ketQua;
        }

        public bool CapNhatHoaDon(HoaDonDTO hoaDon, out string thongBao)
        {
            ChuanHoaDuLieu(hoaDon);

            if (string.IsNullOrWhiteSpace(hoaDon.MaHoaDon))
            {
                thongBao = "Vui lòng chọn hóa đơn cần cập nhật.";
                return false;
            }

            if (!hoaDonDAL.KiemTraMaHoaDonTonTai(hoaDon.MaHoaDon))
            {
                thongBao = "Không tìm thấy hóa đơn cần cập nhật.";
                return false;
            }

            string trangThaiHienTai = hoaDonDAL.LayTrangThaiHoaDon(hoaDon.MaHoaDon).Trim();

            if (trangThaiHienTai == "Đã thanh toán")
            {
                thongBao = "Hóa đơn đã thanh toán, không thể cập nhật hoặc chỉnh sửa.";
                return false;
            }

            if (trangThaiHienTai == "Đã hủy")
            {
                thongBao = "Hóa đơn đã hủy, không thể cập nhật hoặc chỉnh sửa.";
                return false;
            }

            if (hoaDon.TrangThai == "Đã thanh toán")
            {
                thongBao = "Muốn thanh toán hóa đơn, vui lòng dùng nút Thanh toán.";
                return false;
            }

            string loi = KiemTraDuLieuHoaDon(hoaDon);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (!hoaDonDAL.KiemTraMaPhongTroTonTai(hoaDon.MaPhongTro))
            {
                thongBao = "Mã phòng trọ không tồn tại.";
                return false;
            }

            if (hoaDonDAL.KiemTraHoaDonTheoPhongThangTonTai(
                hoaDon.MaPhongTro,
                hoaDon.ThangNam,
                hoaDon.MaHoaDon))
            {
                thongBao = "Phòng này đã có hóa đơn khác trong tháng được chọn.";
                return false;
            }

            hoaDon.TongTien = TinhTongTien(hoaDon);

            bool ketQua = hoaDonDAL.CapNhatHoaDon(hoaDon);

            thongBao = ketQua
                ? "Cập nhật hóa đơn thành công."
                : "Cập nhật hóa đơn thất bại. Hóa đơn có thể đã được thanh toán hoặc đã hủy.";

            return ketQua;
        }

        public bool ThanhToanHoaDon(string maHoaDon, out string thongBao)
        {
            maHoaDon = maHoaDon.Trim();

            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                thongBao = "Vui lòng chọn hóa đơn cần thanh toán.";
                return false;
            }

            if (!hoaDonDAL.KiemTraMaHoaDonTonTai(maHoaDon))
            {
                thongBao = "Không tìm thấy hóa đơn cần thanh toán.";
                return false;
            }

            string trangThaiHienTai = hoaDonDAL.LayTrangThaiHoaDon(maHoaDon).Trim();

            if (trangThaiHienTai == "Đã thanh toán")
            {
                thongBao = "Hóa đơn này đã được thanh toán trước đó.";
                return false;
            }

            if (trangThaiHienTai == "Đã hủy")
            {
                thongBao = "Hóa đơn đã hủy, không thể thanh toán.";
                return false;
            }

            bool ketQua = hoaDonDAL.ThanhToanHoaDon(maHoaDon);

            thongBao = ketQua
                ? "Thanh toán hóa đơn thành công."
                : "Thanh toán hóa đơn thất bại.";

            return ketQua;
        }

        public decimal TinhTongTien(HoaDonDTO hoaDon)
        {
            decimal tongTien =
                hoaDon.TienPhong +
                hoaDon.TienDien +
                hoaDon.TienNuoc +
                hoaDon.TienVeSinh +
                hoaDon.TienInternet +
                hoaDon.TienDichVuKhac +
                hoaDon.TienBoiThuongThem -
                hoaDon.TienHoanCoc;

            if (tongTien < 0)
                tongTien = 0;

            return tongTien;
        }

        private string KiemTraDuLieuHoaDon(HoaDonDTO hoaDon)
        {
            if (string.IsNullOrWhiteSpace(hoaDon.MaHoaDon))
                return "Mã hóa đơn không được rỗng.";

            if (hoaDon.MaHoaDon.Length > 20)
                return "Mã hóa đơn không được vượt quá 20 ký tự.";

            if (string.IsNullOrWhiteSpace(hoaDon.MaPhongTro))
                return "Vui lòng nhập mã phòng trọ.";

            if (hoaDon.NgayLap.Date > DateTime.Now.Date)
                return "Ngày lập không được lớn hơn ngày hiện tại.";

            if (hoaDon.TienPhong < 0)
                return "Tiền phòng không hợp lệ.";

            if (hoaDon.TienDien < 0)
                return "Tiền điện không hợp lệ.";

            if (hoaDon.TienNuoc < 0)
                return "Tiền nước không hợp lệ.";

            if (hoaDon.TienVeSinh < 0)
                return "Tiền vệ sinh không hợp lệ.";

            if (hoaDon.TienInternet < 0)
                return "Tiền Internet không hợp lệ.";

            if (hoaDon.TienDichVuKhac < 0)
                return "Tiền dịch vụ khác không hợp lệ.";

            if (hoaDon.TienHoanCoc < 0)
                return "Tiền hoàn cọc không hợp lệ.";

            if (hoaDon.TienBoiThuongThem < 0)
                return "Tiền bồi thường thêm không hợp lệ.";

            if (!string.IsNullOrWhiteSpace(hoaDon.GhiChu) && hoaDon.GhiChu.Length > 500)
                return "Ghi chú không được vượt quá 500 ký tự.";

            string[] trangThaiHopLe =
            {
                "Chưa thanh toán",
                "Đã thanh toán",
                "Đã hủy"
            };

            if (!trangThaiHopLe.Contains(hoaDon.TrangThai))
                return "Trạng thái hóa đơn không hợp lệ.";

            return "";
        }

        private void ChuanHoaDuLieu(HoaDonDTO hoaDon)
        {
            hoaDon.MaHoaDon = hoaDon.MaHoaDon?.Trim() ?? "";
            hoaDon.MaPhongTro = hoaDon.MaPhongTro?.Trim() ?? "";
            hoaDon.TrangThai = hoaDon.TrangThai?.Trim() ?? "";
            hoaDon.GhiChu = hoaDon.GhiChu?.Trim() ?? "";
        }
    }
}
using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace QuanLyNhaTro.BUS
{
    public class HopDongBUS
    {
        private HopDongDAL hopDongDAL = new HopDongDAL();

        public DataTable LayDanhSachHopDong()
        {
            hopDongDAL.CapNhatHopDongHetHanTuDong();
            return hopDongDAL.LayDanhSachHopDong();
        }

        public DataTable TimKiemHopDong(string tuKhoa)
        {
            hopDongDAL.CapNhatHopDongHetHanTuDong();

            tuKhoa = tuKhoa.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return hopDongDAL.LayDanhSachHopDong();

            return hopDongDAL.TimKiemHopDong(tuKhoa);
        }

        public DataTable LayDanhSachKhachThue()
        {
            return hopDongDAL.LayDanhSachKhachThue();
        }

        public DataTable LayDanhSachPhongTro()
        {
            return hopDongDAL.LayDanhSachPhongTro();
        }

        public string TaoMaHopDongMoi()
        {
            int soLonNhat = hopDongDAL.LaySoThuTuMaHopDongLonNhat();
            int soMoi = soLonNhat + 1;

            return "HD" + soMoi.ToString("000");
        }

        public List<string> LayDanhSachTrangThaiHopDong()
        {
            return new List<string>()
            {
                "Còn hiệu lực",
                "Hết hạn",
                "Đã kết thúc",
                "Đã hủy"
            };
        }

        public bool ThemHopDong(HopDongDTO hopDong, out string thongBao)
        {
            hopDongDAL.CapNhatHopDongHetHanTuDong();

            ChuanHoaDuLieu(hopDong);

            string loi = KiemTraDuLieuHopDong(hopDong, true);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (hopDongDAL.KiemTraMaHopDongTonTai(hopDong.MaHopDong))
            {
                thongBao = "Mã hợp đồng đã tồn tại. Vui lòng nhấn Hiển Thị để tạo mã mới.";
                return false;
            }

            if (!hopDongDAL.KiemTraMaPhongTroTonTai(hopDong.MaPhongTro))
            {
                thongBao = "Mã phòng trọ không tồn tại.";
                return false;
            }

            if (!hopDongDAL.KiemTraMaKhachThueTonTai(hopDong.MaKhachThue))
            {
                thongBao = "Khách thuê đại diện không tồn tại.";
                return false;
            }

            string maPhongCuaKhach = hopDongDAL
                .LayMaPhongTroTheoKhachThue(hopDong.MaKhachThue)
                .Trim();

            if (maPhongCuaKhach != hopDong.MaPhongTro)
            {
                thongBao = "Khách thuê đại diện không thuộc phòng trọ được chọn.";
                return false;
            }

            string trangThaiPhong = hopDongDAL
                .LayTrangThaiPhong(hopDong.MaPhongTro)
                .Trim();

            if (trangThaiPhong == "Đang sửa chữa" || trangThaiPhong == "Ngừng sử dụng")
            {
                thongBao = "Phòng này đang sửa chữa hoặc ngừng sử dụng, không thể lập hợp đồng.";
                return false;
            }

            if (hopDongDAL.KiemTraPhongCoHopDongHieuLuc(hopDong.MaPhongTro, hopDong.MaHopDong))
            {
                thongBao = "Phòng này đang có hợp đồng còn hiệu lực. Không thể lập hợp đồng mới.";
                return false;
            }

            if (hopDongDAL.KiemTraKhachCoHopDongHieuLuc(hopDong.MaKhachThue, hopDong.MaHopDong))
            {
                thongBao = "Khách thuê đại diện này đang có hợp đồng còn hiệu lực. Không thể lập hợp đồng mới.";
                return false;
            }

            if (!KiemTraSucChuaPhong(hopDong.MaPhongTro, out thongBao))
            {
                return false;
            }

            bool ketQua = hopDongDAL.ThemHopDong(hopDong);

            if (ketQua)
            {
                hopDongDAL.CapNhatTrangThaiPhong(hopDong.MaPhongTro, "Đang cho thuê");

                thongBao = "Thêm hợp đồng mới thành công.";
                return true;
            }

            thongBao = "Thêm hợp đồng mới thất bại.";
            return false;
        }

        public bool CapNhatHopDong(HopDongDTO hopDong, out string thongBao)
        {
            hopDongDAL.CapNhatHopDongHetHanTuDong();

            ChuanHoaDuLieu(hopDong);

            string loi = KiemTraDuLieuHopDong(hopDong, false);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (!hopDongDAL.KiemTraMaHopDongTonTai(hopDong.MaHopDong))
            {
                thongBao = "Không tìm thấy hợp đồng cần cập nhật.";
                return false;
            }

            string trangThaiHienTai = hopDongDAL
                .LayTrangThaiHopDong(hopDong.MaHopDong)
                .Trim();

            if (trangThaiHienTai != "Còn hiệu lực")
            {
                if (trangThaiHienTai == "Hết hạn")
                    thongBao = "Hợp đồng đã hết hạn, không thể cập nhật. Nếu khách muốn thuê tiếp, vui lòng lập hợp đồng mới.";
                else if (trangThaiHienTai == "Đã kết thúc")
                    thongBao = "Hợp đồng đã kết thúc, không thể cập nhật.";
                else if (trangThaiHienTai == "Đã hủy")
                    thongBao = "Hợp đồng đã hủy, không thể cập nhật.";
                else
                    thongBao = "Chỉ hợp đồng còn hiệu lực mới được cập nhật.";

                return false;
            }

            if (hopDong.TrangThai == "Hết hạn")
            {
                thongBao = "Trạng thái Hết hạn được hệ thống tự động cập nhật theo ngày hết hạn, không được chọn thủ công.";
                return false;
            }

            if (hopDong.TrangThai == "Đã kết thúc")
            {
                thongBao = "Muốn kết thúc hợp đồng, vui lòng dùng nút Kết Thúc.";
                return false;
            }

            string maPhongCu = hopDongDAL
                .LayMaPhongTroTheoHopDong(hopDong.MaHopDong)
                .Trim();

            if (maPhongCu != hopDong.MaPhongTro)
            {
                thongBao = "Không được chuyển phòng trực tiếp trên hợp đồng. " +
                           "Nếu khách đại diện muốn chuyển phòng, vui lòng kết thúc hợp đồng hiện tại, " +
                           "xử lý tiền cọc, sau đó lập hợp đồng mới cho phòng mới.";
                return false;
            }

            if (!hopDongDAL.KiemTraMaPhongTroTonTai(hopDong.MaPhongTro))
            {
                thongBao = "Mã phòng trọ không tồn tại.";
                return false;
            }

            if (!hopDongDAL.KiemTraMaKhachThueTonTai(hopDong.MaKhachThue))
            {
                thongBao = "Khách thuê đại diện không tồn tại.";
                return false;
            }

            string maPhongCuaKhach = hopDongDAL
                .LayMaPhongTroTheoKhachThue(hopDong.MaKhachThue)
                .Trim();

            if (maPhongCuaKhach != hopDong.MaPhongTro)
            {
                thongBao = "Khách thuê đại diện không thuộc phòng trọ của hợp đồng.";
                return false;
            }

            if (hopDongDAL.KiemTraPhongCoHopDongHieuLuc(hopDong.MaPhongTro, hopDong.MaHopDong))
            {
                thongBao = "Phòng này đang có hợp đồng còn hiệu lực khác.";
                return false;
            }

            if (hopDongDAL.KiemTraKhachCoHopDongHieuLuc(hopDong.MaKhachThue, hopDong.MaHopDong))
            {
                thongBao = "Khách thuê đại diện này đang có hợp đồng còn hiệu lực khác.";
                return false;
            }

            if (!KiemTraSucChuaPhong(hopDong.MaPhongTro, out thongBao))
            {
                return false;
            }

            bool ketQua = hopDongDAL.CapNhatHopDong(hopDong);

            if (ketQua)
            {
                if (hopDong.TrangThai == "Đã hủy")
                {
                    hopDongDAL.ChoKhachRoiPhongTheoPhong(
                        hopDong.MaPhongTro,
                        hopDong.MaHopDong
                    );

                    hopDongDAL.CapNhatTrangThaiPhong(
                        hopDong.MaPhongTro,
                        "Trống"
                    );
                }

                thongBao = "Cập nhật hợp đồng thành công.";
                return true;
            }

            thongBao = "Cập nhật hợp đồng thất bại.";
            return false;
        }

        public DataTable LayThongTinKetThucHopDong(string maHopDong)
        {
            hopDongDAL.CapNhatHopDongHetHanTuDong();

            maHopDong = maHopDong.Trim();

            if (string.IsNullOrWhiteSpace(maHopDong))
                return new DataTable();

            return hopDongDAL.LayThongTinKetThucHopDong(maHopDong);
        }

        public bool KetThucHopDong(HopDongDTO hopDong, out string thongBao)
        {
            hopDongDAL.CapNhatHopDongHetHanTuDong();

            ChuanHoaDuLieu(hopDong);

            if (string.IsNullOrWhiteSpace(hopDong.MaHopDong))
            {
                thongBao = "Mã hợp đồng không được rỗng.";
                return false;
            }

            if (!hopDongDAL.KiemTraMaHopDongTonTai(hopDong.MaHopDong))
            {
                thongBao = "Không tìm thấy hợp đồng cần kết thúc.";
                return false;
            }

            string trangThaiHienTai = hopDongDAL
                .LayTrangThaiHopDong(hopDong.MaHopDong)
                .Trim();

            if (trangThaiHienTai != "Còn hiệu lực")
            {
                if (trangThaiHienTai == "Hết hạn")
                    thongBao = "Hợp đồng đã hết hạn, không thể kết thúc. Nếu khách muốn thuê tiếp, vui lòng lập hợp đồng mới.";
                else if (trangThaiHienTai == "Đã kết thúc")
                    thongBao = "Hợp đồng này đã kết thúc trước đó.";
                else if (trangThaiHienTai == "Đã hủy")
                    thongBao = "Hợp đồng đã hủy, không thể kết thúc.";
                else
                    thongBao = "Chỉ hợp đồng còn hiệu lực mới được kết thúc.";

                return false;
            }

            if (!hopDong.NgayKetThucThucTe.HasValue)
            {
                thongBao = "Vui lòng chọn ngày kết thúc thực tế.";
                return false;
            }

            if (hopDong.NgayKetThucThucTe.Value.Date < hopDong.NgayKy.Date)
            {
                thongBao = "Ngày kết thúc thực tế không được nhỏ hơn ngày ký.";
                return false;
            }

            if (hopDong.TienKhauTruCoc < 0)
            {
                thongBao = "Tiền cấn trừ cọc phải lớn hơn hoặc bằng 0.";
                return false;
            }

            if (hopDong.TienBoiThuongThem < 0)
            {
                thongBao = "Tiền bồi thường thêm phải lớn hơn hoặc bằng 0.";
                return false;
            }

            decimal tongTienCanTru = hopDong.TienKhauTruCoc;
            decimal tienVuotCoc = 0;

            if (tongTienCanTru > hopDong.TienCoc)
            {
                tienVuotCoc = tongTienCanTru - hopDong.TienCoc;
                hopDong.TienKhauTruCoc = hopDong.TienCoc;

                if (hopDong.TienBoiThuongThem < tienVuotCoc)
                    hopDong.TienBoiThuongThem = tienVuotCoc;
            }

            hopDong.TienCocCanTru = hopDong.TienCoc - hopDong.TienKhauTruCoc;

            if (hopDong.TienCocCanTru < 0)
                hopDong.TienCocCanTru = 0;

            if (
                (hopDong.TienKhauTruCoc > 0 || hopDong.TienBoiThuongThem > 0)
                && string.IsNullOrWhiteSpace(hopDong.LyDoKhauTruCoc)
            )
            {
                thongBao = "Vui lòng nhập lý do khấu trừ hoặc bồi thường.";
                return false;
            }

            hopDong.TrangThaiCoc = hopDong.TienCocCanTru > 0
                ? "Đã cấn trừ"
                : "Không hoàn cọc";

            bool ketQua = hopDongDAL.CapNhatKetThucHopDong(hopDong);

            if (ketQua)
            {
                hopDongDAL.ChoKhachRoiPhongTheoPhong(
                    hopDong.MaPhongTro,
                    hopDong.MaHopDong
                );

                hopDongDAL.CapNhatTrangThaiPhong(
                    hopDong.MaPhongTro,
                    "Trống"
                );

                thongBao = "Kết thúc hợp đồng thành công. Phòng đã chuyển về Trống và khách thuê đã rời phòng.";
                return true;
            }

            thongBao = "Kết thúc hợp đồng thất bại.";
            return false;
        }

        public DataTable LayDanhSachKhachThueTheoPhong(string maPhongTro)
        {
            maPhongTro = maPhongTro.Trim();

            if (string.IsNullOrWhiteSpace(maPhongTro))
                return new DataTable();

            return hopDongDAL.LayDanhSachKhachThueTheoPhong(maPhongTro);
        }

        public DataTable LayThongTinInHopDong(string maHopDong)
        {
            maHopDong = maHopDong?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(maHopDong))
                return new DataTable();

            return hopDongDAL.LayThongTinInHopDong(maHopDong);
        }

        private bool KiemTraSucChuaPhong(string maPhongTro, out string thongBao)
        {
            int soNguoiToiDa = hopDongDAL.LaySoNguoiToiDaCuaPhong(maPhongTro);
            int soNguoiHienTai = hopDongDAL.DemSoKhachTrongPhong(maPhongTro);

            if (soNguoiToiDa <= 0)
            {
                thongBao = "Không lấy được số người tối đa của phòng.";
                return false;
            }

            if (soNguoiHienTai > soNguoiToiDa)
            {
                thongBao = "Số người hiện tại trong phòng đang vượt quá số người tối đa.";
                return false;
            }

            thongBao = "";
            return true;
        }

        private string KiemTraDuLieuHopDong(HopDongDTO hopDong, bool laThemMoi)
        {
            if (string.IsNullOrWhiteSpace(hopDong.MaHopDong))
                return "Mã hợp đồng không được rỗng.";

            if (hopDong.MaHopDong.Length > 20)
                return "Mã hợp đồng không được vượt quá 20 ký tự.";

            if (string.IsNullOrWhiteSpace(hopDong.MaPhongTro))
                return "Vui lòng chọn mã phòng trọ.";

            if (string.IsNullOrWhiteSpace(hopDong.MaKhachThue))
                return "Vui lòng chọn khách thuê đại diện.";

            if (hopDong.TienCoc < 0)
                return "Tiền cọc phải lớn hơn hoặc bằng 0.";

            if (hopDong.TienCoc > 1000000000)
                return "Tiền cọc không hợp lệ.";

            if (hopDong.NgayKy.Date > DateTime.Now.Date)
                return "Ngày ký không được lớn hơn ngày hiện tại.";

            if (hopDong.NgayHetHan.Date <= hopDong.NgayKy.Date)
                return "Ngày hết hạn phải lớn hơn ngày ký.";

            if (string.IsNullOrWhiteSpace(hopDong.TrangThai))
                return "Vui lòng chọn trạng thái hợp đồng.";

            string[] trangThaiHopLe =
            {
                "Còn hiệu lực",
                "Hết hạn",
                "Đã kết thúc",
                "Đã hủy"
            };

            if (!trangThaiHopLe.Contains(hopDong.TrangThai))
                return "Trạng thái hợp đồng không hợp lệ.";

            if (laThemMoi && hopDong.TrangThai != "Còn hiệu lực")
                return "Hợp đồng mới phải có trạng thái Còn hiệu lực.";

            if (hopDong.TrangThai == "Hết hạn")
                return "Trạng thái Hết hạn được hệ thống tự động cập nhật theo ngày hết hạn, không được chọn thủ công.";

            if (hopDong.TrangThai == "Đã kết thúc")
                return "Muốn kết thúc hợp đồng, vui lòng dùng nút Kết Thúc.";

            if (!string.IsNullOrWhiteSpace(hopDong.GhiChu) && hopDong.GhiChu.Length > 500)
                return "Ghi chú không được vượt quá 500 ký tự.";

            return "";
        }

        private void ChuanHoaDuLieu(HopDongDTO hopDong)
        {
            hopDong.MaHopDong = hopDong.MaHopDong?.Trim() ?? "";
            hopDong.MaPhongTro = hopDong.MaPhongTro?.Trim() ?? "";
            hopDong.MaKhachThue = hopDong.MaKhachThue?.Trim() ?? "";
            hopDong.TenKhachThue = hopDong.TenKhachThue?.Trim() ?? "";
            hopDong.TrangThai = hopDong.TrangThai?.Trim() ?? "";
            hopDong.GhiChu = hopDong.GhiChu?.Trim() ?? "";
            hopDong.TrangThaiCoc = hopDong.TrangThaiCoc?.Trim() ?? "";
            hopDong.LyDoKhauTruCoc = hopDong.LyDoKhauTruCoc?.Trim() ?? "";
        }
    }
}
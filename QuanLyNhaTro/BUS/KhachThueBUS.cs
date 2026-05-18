using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;
using System;
using System.Data;
using System.Text.RegularExpressions;

namespace QuanLyNhaTro.BUS
{
    public class KhachThueBUS
    {
        private KhachThueDAL khachThueDAL = new KhachThueDAL();

        public DataTable LayDanhSachKhachThue()
        {
            return khachThueDAL.LayDanhSachKhachThue();
        }

        public DataTable TimKiemKhachThue(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return khachThueDAL.LayDanhSachKhachThue();

            return khachThueDAL.TimKiemKhachThue(tuKhoa);
        }

        public DataTable LayDanhSachMaPhongTro()
        {
            return khachThueDAL.LayDanhSachMaPhongTro();
        }

        public string TaoMaKhachThueMoi()
        {
            int soLonNhat = khachThueDAL.LaySoThuTuMaKhachThueLonNhat();
            int soMoi = soLonNhat + 1;

            return "KT" + soMoi.ToString("000");
        }

        public bool ThemKhachThue(KhachThueDTO khachThue, out string thongBao)
        {
            ChuanHoaDuLieu(khachThue);

            string loi = KiemTraDuLieuKhachThue(khachThue);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (khachThueDAL.KiemTraMaKhachThueTonTai(khachThue.MaKhachThue))
            {
                thongBao = "Mã khách thuê đã tồn tại. Vui lòng nhấn Hiển Thị để tạo mã mới.";
                return false;
            }

            if (khachThueDAL.KiemTraSoDienThoaiTonTai(khachThue.SoDienThoai, khachThue.MaKhachThue))
            {
                thongBao = "Số điện thoại đã tồn tại.";
                return false;
            }

            if (khachThueDAL.KiemTraCMNDCCCDTonTai(khachThue.CMNDCCCD, khachThue.MaKhachThue))
            {
                thongBao = "CMND/CCCD đã tồn tại.";
                return false;
            }

            if (!KiemTraPhongCoTheNhanKhach(khachThue.MaPhongTro, khachThue.MaKhachThue, out thongBao))
            {
                return false;
            }

            bool ketQua = khachThueDAL.ThemKhachThue(khachThue);

            if (ketQua)
            {
                khachThueDAL.CapNhatTrangThaiPhong(khachThue.MaPhongTro, "Đang cho thuê");

                thongBao = "Thêm khách thuê thành công.";
                return true;
            }

            thongBao = "Thêm khách thuê thất bại.";
            return false;
        }

        public bool CapNhatKhachThue(KhachThueDTO khachThue, out string thongBao)
        {
            ChuanHoaDuLieu(khachThue);

            string loi = KiemTraDuLieuKhachThue(khachThue);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (!khachThueDAL.KiemTraMaKhachThueTonTai(khachThue.MaKhachThue))
            {
                thongBao = "Không tìm thấy khách thuê cần cập nhật.";
                return false;
            }

            if (khachThueDAL.KiemTraSoDienThoaiTonTai(khachThue.SoDienThoai, khachThue.MaKhachThue))
            {
                thongBao = "Số điện thoại đã tồn tại.";
                return false;
            }

            if (khachThueDAL.KiemTraCMNDCCCDTonTai(khachThue.CMNDCCCD, khachThue.MaKhachThue))
            {
                thongBao = "CMND/CCCD đã tồn tại.";
                return false;
            }

            string maPhongCu = khachThueDAL.LayMaPhongTroTheoKhachThue(khachThue.MaKhachThue);

            if (string.IsNullOrWhiteSpace(maPhongCu))
            {
                thongBao = "Không lấy được phòng hiện tại của khách thuê.";
                return false;
            }

            string maPhongMoi = khachThue.MaPhongTro;

            if (maPhongCu != maPhongMoi)
            {
                return ChuyenPhongKhachThue(khachThue, maPhongCu, maPhongMoi, out thongBao);
            }

            bool ketQua = khachThueDAL.CapNhatKhachThue(khachThue);

            if (ketQua)
            {
                thongBao = "Cập nhật khách thuê thành công.";
                return true;
            }

            thongBao = "Cập nhật khách thuê thất bại.";
            return false;
        }

        public bool XoaKhachThue(string maKhachThue, out string thongBao)
        {
            maKhachThue = maKhachThue.Trim();

            if (string.IsNullOrWhiteSpace(maKhachThue))
            {
                thongBao = "Vui lòng chọn khách thuê cần xóa.";
                return false;
            }

            if (!khachThueDAL.KiemTraMaKhachThueTonTai(maKhachThue))
            {
                thongBao = "Không tìm thấy khách thuê cần xóa.";
                return false;
            }

            if (khachThueDAL.KiemTraKhachCoHopDongLienQuan(maKhachThue))
            {
                thongBao = "Khách thuê đã phát sinh hợp đồng hoặc dữ liệu liên quan, không thể xóa. Vui lòng cập nhật ghi chú nếu khách không còn thuê.";
                return false;
            }

            string maPhongTro = khachThueDAL.LayMaPhongTroTheoKhachThue(maKhachThue);

            bool ketQua = khachThueDAL.XoaKhachThue(maKhachThue);

            if (ketQua)
            {
                CapNhatTrangThaiPhongSauKhiThayDoi(maPhongTro);

                thongBao = "Xóa khách thuê thành công.";
                return true;
            }

            thongBao = "Xóa khách thuê thất bại.";
            return false;
        }

        private bool ChuyenPhongKhachThue(
            KhachThueDTO khachThue,
            string maPhongCu,
            string maPhongMoi,
            out string thongBao
        )
        {
            if (khachThueDAL.KiemTraKhachLaDaiDienHopDongHieuLuc(khachThue.MaKhachThue))
            {
                thongBao = "Khách thuê đang là đại diện hợp đồng còn hiệu lực, không thể chuyển phòng trực tiếp. " +
                           "Vui lòng kết thúc hợp đồng hiện tại, xử lý tiền cọc, sau đó lập hợp đồng mới nếu khách tiếp tục thuê.";
                return false;
            }

            if (!KiemTraPhongCoTheNhanKhach(maPhongMoi, khachThue.MaKhachThue, out thongBao))
            {
                return false;
            }

            string ghiChuSauChuyenPhong = TaoGhiChuChuyenPhong(
                khachThue.GhiChu,
                maPhongCu,
                maPhongMoi
            );

            if (ghiChuSauChuyenPhong.Length > 500)
            {
                thongBao = "Ghi chú sau khi thêm lịch sử chuyển phòng vượt quá 500 ký tự. Vui lòng rút gọn ghi chú.";
                return false;
            }

            khachThue.GhiChu = ghiChuSauChuyenPhong;

            bool ketQua = khachThueDAL.CapNhatKhachThue(khachThue);

            if (!ketQua)
            {
                thongBao = "Chuyển phòng khách thuê thất bại.";
                return false;
            }

            CapNhatTrangThaiPhongSauKhiThayDoi(maPhongCu);
            CapNhatTrangThaiPhongSauKhiThayDoi(maPhongMoi);

            thongBao = $"Chuyển phòng khách thuê thành công. Khách thuê {khachThue.HoTen} đã được chuyển từ phòng {maPhongCu} sang phòng {maPhongMoi}.";
            return true;
        }

        private bool KiemTraPhongCoTheNhanKhach(
            string maPhongTro,
            string maKhachThueLoaiTru,
            out string thongBao
        )
        {
            if (string.IsNullOrWhiteSpace(maPhongTro))
            {
                thongBao = "Vui lòng chọn mã phòng trọ.";
                return false;
            }

            if (!khachThueDAL.KiemTraMaPhongTroTonTai(maPhongTro))
            {
                thongBao = "Mã phòng trọ không tồn tại.";
                return false;
            }

            string trangThaiPhong = khachThueDAL.LayTrangThaiPhong(maPhongTro);

            if (trangThaiPhong == "Đang sửa chữa" || trangThaiPhong == "Ngừng sử dụng")
            {
                thongBao = "Không thể thêm hoặc chuyển khách thuê vào phòng đang sửa chữa hoặc ngừng sử dụng.";
                return false;
            }

            if (!KiemTraSucChuaPhong(maPhongTro, maKhachThueLoaiTru, out thongBao))
            {
                return false;
            }

            thongBao = "";
            return true;
        }

        private bool KiemTraSucChuaPhong(string maPhongTro, string maKhachThueLoaiTru, out string thongBao)
        {
            int soNguoiHienTai = khachThueDAL.LaySoNguoiHienTaiTrongPhong(
                maPhongTro,
                maKhachThueLoaiTru
            );

            int soNguoiToiDa = khachThueDAL.LaySoNguoiToiDaCuaPhong(maPhongTro);

            if (soNguoiToiDa <= 0)
            {
                thongBao = "Không lấy được số người tối đa của phòng.";
                return false;
            }

            if (soNguoiHienTai + 1 > soNguoiToiDa)
            {
                thongBao = "Phòng này đã đủ số người tối đa. Không thể thêm hoặc chuyển khách vào phòng này.";
                return false;
            }

            thongBao = "";
            return true;
        }

        private void CapNhatTrangThaiPhongSauKhiThayDoi(string maPhongTro)
        {
            if (string.IsNullOrWhiteSpace(maPhongTro))
                return;

            int soNguoiConLai = khachThueDAL.LaySoNguoiHienTaiTrongPhong(maPhongTro, "");

            if (soNguoiConLai == 0)
            {
                khachThueDAL.CapNhatTrangThaiPhong(maPhongTro, "Trống");
            }
            else
            {
                khachThueDAL.CapNhatTrangThaiPhong(maPhongTro, "Đang cho thuê");
            }
        }

        private string TaoGhiChuChuyenPhong(string ghiChuCu, string maPhongCu, string maPhongMoi)
        {
            string ghiChuChuyenPhong =
                $"Đã chuyển từ phòng {maPhongCu} sang phòng {maPhongMoi} ngày {DateTime.Now:dd/MM/yyyy}.";

            if (string.IsNullOrWhiteSpace(ghiChuCu))
                return ghiChuChuyenPhong;

            return ghiChuCu.Trim() + Environment.NewLine + ghiChuChuyenPhong;
        }

        private string KiemTraDuLieuKhachThue(KhachThueDTO khachThue)
        {
            if (string.IsNullOrWhiteSpace(khachThue.MaKhachThue))
                return "Mã khách thuê không được rỗng.";

            if (khachThue.MaKhachThue.Length > 20)
                return "Mã khách thuê không được vượt quá 20 ký tự.";

            if (string.IsNullOrWhiteSpace(khachThue.MaPhongTro))
                return "Vui lòng chọn mã phòng trọ.";

            if (string.IsNullOrWhiteSpace(khachThue.HoTen))
                return "Vui lòng nhập họ tên khách thuê.";

            if (khachThue.HoTen.Length > 100)
                return "Họ tên không được vượt quá 100 ký tự.";

            if (!Regex.IsMatch(khachThue.HoTen, @"^[\p{L}\s]+$"))
                return "Họ tên chỉ được chứa chữ cái và khoảng trắng.";

            if (string.IsNullOrWhiteSpace(khachThue.SoDienThoai))
                return "Vui lòng nhập số điện thoại.";

            if (!Regex.IsMatch(khachThue.SoDienThoai, @"^[0-9]{10,11}$"))
                return "Số điện thoại phải gồm 10 đến 11 chữ số.";

            if (string.IsNullOrWhiteSpace(khachThue.CMNDCCCD))
                return "Vui lòng nhập CMND/CCCD.";

            if (!Regex.IsMatch(khachThue.CMNDCCCD, @"^([0-9]{9}|[0-9]{12})$"))
                return "CMND/CCCD phải gồm 9 hoặc 12 chữ số.";

            if (khachThue.NgaySinh.Date >= DateTime.Now.Date)
                return "Ngày sinh không được lớn hơn hoặc bằng ngày hiện tại.";

            int tuoi = TinhTuoi(khachThue.NgaySinh);

            if (tuoi < 16)
                return "Khách thuê phải từ 16 tuổi trở lên.";

            if (tuoi > 100)
                return "Tuổi khách thuê không hợp lệ.";

            if (string.IsNullOrWhiteSpace(khachThue.GioiTinh))
                return "Vui lòng chọn giới tính.";

            if (
                khachThue.GioiTinh != "Nam" &&
                khachThue.GioiTinh != "Nữ" &&
                khachThue.GioiTinh != "Khác"
            )
            {
                return "Giới tính không hợp lệ.";
            }

            if (khachThue.QueQuan.Length > 255)
                return "Quê quán không được vượt quá 255 ký tự.";

            if (khachThue.GhiChu.Length > 500)
                return "Ghi chú không được vượt quá 500 ký tự.";

            return "";
        }

        private void ChuanHoaDuLieu(KhachThueDTO khachThue)
        {
            khachThue.MaKhachThue = khachThue.MaKhachThue.Trim();
            khachThue.MaPhongTro = khachThue.MaPhongTro.Trim();
            khachThue.HoTen = khachThue.HoTen.Trim();
            khachThue.SoDienThoai = khachThue.SoDienThoai.Trim();
            khachThue.CMNDCCCD = khachThue.CMNDCCCD.Trim();
            khachThue.GioiTinh = khachThue.GioiTinh.Trim();
            khachThue.QueQuan = khachThue.QueQuan.Trim();
            khachThue.GhiChu = khachThue.GhiChu.Trim();
        }

        private int TinhTuoi(DateTime ngaySinh)
        {
            int tuoi = DateTime.Now.Year - ngaySinh.Year;

            if (ngaySinh.Date > DateTime.Now.AddYears(-tuoi))
                tuoi--;

            return tuoi;
        }
    }
}
#pragma warning disable
using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace QuanLyNhaTro.BUS
{
    public class PhongTroBUS
    {
        private PhongTroDAL phongTroDAL = new PhongTroDAL();

        public DataTable LayDanhSachPhongTro()
        {
            return phongTroDAL.LayDanhSachPhongTro();
        }

        public DataTable TimKiemPhongTro(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return phongTroDAL.LayDanhSachPhongTro();

            return phongTroDAL.TimKiemPhongTro(tuKhoa);
        }

        public string TaoMaPhongTroMoi()
        {
            int soLonNhat = phongTroDAL.LaySoThuTuMaPhongLonNhat();
            int soMoi = soLonNhat + 1;

            return "PT" + soMoi.ToString("000");
        }

        public List<string> LayDanhSachTrangThaiPhong()
        {
            List<string> danhSach = new List<string>()
            {
                "Trống",
                "Đang cho thuê",
                "Đang sửa chữa",
                "Ngừng sử dụng"
            };

            DataTable dt = phongTroDAL.LayDanhSachTrangThaiPhong();

            foreach (DataRow row in dt.Rows)
            {
                string trangThai = row["TrangThaiPhong"].ToString() ?? "";
                trangThai = trangThai.Trim();

                if (!string.IsNullOrWhiteSpace(trangThai) && !danhSach.Contains(trangThai))
                {
                    danhSach.Add(trangThai);
                }
            }

            return danhSach;
        }

        public bool ThemPhongTro(PhongTroDTO phong, out string thongBao)
        {
            ChuanHoaDuLieu(phong);

            string loi = KiemTraDuLieuPhongTro(phong);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (phongTroDAL.KiemTraMaPhongTonTai(phong.MaPhongTro))
            {
                thongBao = "Mã phòng trọ đã tồn tại. Vui lòng nhấn Hiển Thị để tạo mã mới.";
                return false;
            }

            if (phongTroDAL.KiemTraViTriPhongTonTai(phong.Tang, phong.SoPhong, phong.MaPhongTro))
            {
                thongBao = "Phòng này đã tồn tại trong cùng tầng và số phòng.";
                return false;
            }

            if (phong.TrangThaiPhong == "Đang cho thuê")
            {
                thongBao = "Phòng mới thêm chưa có khách thuê, không nên đặt trạng thái là Đang cho thuê.";
                return false;
            }

            bool ketQua = phongTroDAL.ThemPhongTro(phong);

            thongBao = ketQua
                ? "Thêm phòng trọ thành công."
                : "Thêm phòng trọ thất bại.";

            return ketQua;
        }

        public bool CapNhatPhongTro(PhongTroDTO phong, out string thongBao)
        {
            ChuanHoaDuLieu(phong);

            string loi = KiemTraDuLieuPhongTro(phong);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (!phongTroDAL.KiemTraMaPhongTonTai(phong.MaPhongTro))
            {
                thongBao = "Không tìm thấy mã phòng trọ cần cập nhật.";
                return false;
            }

            if (phongTroDAL.KiemTraViTriPhongTonTai(phong.Tang, phong.SoPhong, phong.MaPhongTro))
            {
                thongBao = "Phòng này đã tồn tại trong cùng tầng và số phòng.";
                return false;
            }

            int soKhachDangO = phongTroDAL.DemSoKhachDangOTrongPhong(phong.MaPhongTro);

            string trangThaiHienTai = phongTroDAL
                .LayTrangThaiPhong(phong.MaPhongTro)
                .Trim();

            if (phong.SoNguoiToiDa < soKhachDangO)
            {
                thongBao = "Số người tối đa không được nhỏ hơn số khách đang ở trong phòng. Hiện phòng có "
                           + soKhachDangO + " khách.";
                return false;
            }

            if (phong.TrangThaiPhong == "Trống" && soKhachDangO > 0)
            {
                thongBao = "Phòng đang có khách thuê nên không thể đặt trạng thái là Trống.";
                return false;
            }

            if (phong.TrangThaiPhong == "Đang cho thuê" && soKhachDangO == 0)
            {
                thongBao = "Phòng chưa có khách thuê nên không thể đặt trạng thái là Đang cho thuê.";
                return false;
            }

            if (
                phong.TrangThaiPhong == "Đang sửa chữa"
                || phong.TrangThaiPhong == "Ngừng sử dụng"
            )
            {
                if (trangThaiHienTai != "Trống")
                {
                    thongBao = "Chỉ phòng đang Trống mới được chuyển sang trạng thái Đang sửa chữa hoặc Ngừng sử dụng.";
                    return false;
                }

                if (soKhachDangO > 0)
                {
                    thongBao = "Phòng đang có khách thuê nên không thể chuyển sang trạng thái Đang sửa chữa hoặc Ngừng sử dụng.";
                    return false;
                }
            }

            bool ketQua = phongTroDAL.CapNhatPhongTro(phong);

            thongBao = ketQua
                ? "Cập nhật phòng trọ thành công."
                : "Cập nhật phòng trọ thất bại.";

            return ketQua;
        }

        public bool XoaPhongTro(string maPhongTro, out string thongBao)
        {
            maPhongTro = maPhongTro.Trim();

            if (string.IsNullOrWhiteSpace(maPhongTro))
            {
                thongBao = "Vui lòng chọn phòng trọ cần xóa.";
                return false;
            }

            if (!phongTroDAL.KiemTraMaPhongTonTai(maPhongTro))
            {
                thongBao = "Không tìm thấy mã phòng trọ cần xóa.";
                return false;
            }

            int soKhachDangO = phongTroDAL.DemSoKhachDangOTrongPhong(maPhongTro);

            if (soKhachDangO > 0)
            {
                thongBao = "Không thể xóa phòng trọ này vì đang có " + soKhachDangO + " khách thuê.";
                return false;
            }

            bool ketQua = phongTroDAL.XoaPhongTro(maPhongTro);

            thongBao = ketQua
                ? "Xóa phòng trọ thành công."
                : "Xóa phòng trọ thất bại.";

            return ketQua;
        }

        private string KiemTraDuLieuPhongTro(PhongTroDTO phong)
        {
            if (string.IsNullOrWhiteSpace(phong.MaPhongTro))
                return "Mã phòng trọ không được rỗng.";

            if (phong.MaPhongTro.Length > 20)
                return "Mã phòng trọ không được vượt quá 20 ký tự.";

            if (phong.Tang <= 0)
                return "Tầng phải là số nguyên lớn hơn 0.";

            if (phong.SoPhong <= 0)
                return "Số phòng phải là số nguyên lớn hơn 0.";

            if (phong.GiaThue <= 0)
                return "Giá thuê phải là số lớn hơn 0.";

            if (string.IsNullOrWhiteSpace(phong.TrangThaiPhong))
                return "Vui lòng chọn trạng thái phòng.";

            string[] trangThaiHopLe =
            {
                "Trống",
                "Đang cho thuê",
                "Đang sửa chữa",
                "Ngừng sử dụng"
            };

            if (!trangThaiHopLe.Contains(phong.TrangThaiPhong))
                return "Trạng thái phòng không hợp lệ.";

            if (phong.SoNguoiToiDa <= 0)
                return "Số người tối đa phải là số nguyên lớn hơn 0.";

            if (phong.SoNguoiToiDa > 20)
                return "Số người tối đa không nên vượt quá 20 người.";

            if (phong.MoTa != null && phong.MoTa.Length > 500)
                return "Mô tả không được vượt quá 500 ký tự.";

            return "";
        }

        private void ChuanHoaDuLieu(PhongTroDTO phong)
        {
            phong.MaPhongTro = phong.MaPhongTro?.Trim() ?? "";
            phong.TrangThaiPhong = phong.TrangThaiPhong?.Trim() ?? "";
            phong.TenThanhVienPhong = phong.TenThanhVienPhong?.Trim() ?? "";
            phong.MoTa = phong.MoTa?.Trim() ?? "";
        }
    }
}
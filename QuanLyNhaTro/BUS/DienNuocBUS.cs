using QuanLyNhaTro.DAL;
using QuanLyNhaTro.DTO;
using System;
using System.Data;

namespace QuanLyNhaTro.BUS
{
    public class DienNuocBUS
    {
        private DienNuocDAL dienNuocDAL = new DienNuocDAL();

        public DataTable LayBangDien()
        {
            return dienNuocDAL.LayBangDien();
        }

        public DataTable LayBangNuoc()
        {
            return dienNuocDAL.LayBangNuoc();
        }

        public DataTable TimKiemBangDien(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return dienNuocDAL.LayBangDien();

            return dienNuocDAL.TimKiemBangDien(tuKhoa);
        }

        public DataTable TimKiemBangNuoc(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return dienNuocDAL.LayBangNuoc();

            return dienNuocDAL.TimKiemBangNuoc(tuKhoa);
        }

        public DataTable LayDanhSachMaPhongTro()
        {
            return dienNuocDAL.LayDanhSachMaPhongTro();
        }

        public string TaoMaDienNuocMoi()
        {
            int soLonNhat = dienNuocDAL.LaySoThuTuMaDienNuocLonNhat();
            int soMoi = soLonNhat + 1;

            return "DN" + soMoi.ToString("000");
        }

        public bool LayChiSoCuTheoThangTruoc(
            string maPhongTro,
            DateTime thangNam,
            out int soDienCu,
            out int soNuocCu)
        {
            soDienCu = 0;
            soNuocCu = 0;

            maPhongTro = maPhongTro?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(maPhongTro))
                return false;

            thangNam = new DateTime(thangNam.Year, thangNam.Month, 1);

            DataTable dt = dienNuocDAL.LayChiSoThangTruoc(maPhongTro, thangNam);

            if (dt.Rows.Count == 0)
                return false;

            soDienCu = Convert.ToInt32(dt.Rows[0]["SoDienMoi"]) + 1;
            soNuocCu = Convert.ToInt32(dt.Rows[0]["SoNuocMoi"]) + 1;

            return true;
        }

        public bool ThemDienNuoc(DienNuocDTO dienNuoc, out string thongBao)
        {
            ChuanHoaVaTinhTien(dienNuoc);

            string loi = KiemTraDuLieuDienNuoc(dienNuoc);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (dienNuocDAL.KiemTraMaDienNuocTonTai(dienNuoc.MaDienNuoc))
            {
                thongBao = "Mã điện nước đã tồn tại. Vui lòng nhấn Hiển Thị để tạo mã mới.";
                return false;
            }

            if (!dienNuocDAL.KiemTraMaPhongTroTonTai(dienNuoc.MaPhongTro))
            {
                thongBao = "Mã phòng trọ không tồn tại.";
                return false;
            }

            if (dienNuocDAL.KiemTraHoaDonDaThanhToan(dienNuoc.MaPhongTro, dienNuoc.ThangNam))
            {
                thongBao = "Hóa đơn tháng " + dienNuoc.ThangNam.ToString("MM/yyyy") +
                           " của phòng " + dienNuoc.MaPhongTro +
                           " đã thanh toán, không thể thêm hoặc thay đổi chỉ số điện nước.";
                return false;
            }

            if (dienNuocDAL.KiemTraPhongThangTonTai(
                dienNuoc.MaPhongTro,
                dienNuoc.ThangNam,
                dienNuoc.MaDienNuoc))
            {
                thongBao = "Phòng này đã có bản ghi điện nước trong tháng "
                           + dienNuoc.ThangNam.ToString("MM/yyyy") + ".";
                return false;
            }

            string loiLienKetChiSo = KiemTraLienKetChiSoCongTo(dienNuoc);

            if (!string.IsNullOrEmpty(loiLienKetChiSo))
            {
                thongBao = loiLienKetChiSo;
                return false;
            }

            bool ketQua = dienNuocDAL.ThemDienNuoc(dienNuoc);

            thongBao = ketQua
                ? "Thêm chỉ số điện nước thành công."
                : "Thêm chỉ số điện nước thất bại.";

            return ketQua;
        }

        public bool CapNhatDienNuoc(DienNuocDTO dienNuoc, out string thongBao)
        {
            ChuanHoaVaTinhTien(dienNuoc);

            string loi = KiemTraDuLieuDienNuoc(dienNuoc);

            if (!string.IsNullOrEmpty(loi))
            {
                thongBao = loi;
                return false;
            }

            if (!dienNuocDAL.KiemTraMaDienNuocTonTai(dienNuoc.MaDienNuoc))
            {
                thongBao = "Không tìm thấy bản ghi điện nước cần cập nhật.";
                return false;
            }

            if (dienNuocDAL.KiemTraHoaDonDaThanhToanTheoMaDienNuoc(dienNuoc.MaDienNuoc))
            {
                thongBao = "Bản ghi điện nước này đã được dùng trong hóa đơn đã thanh toán, không thể cập nhật.";
                return false;
            }

            if (!dienNuocDAL.KiemTraMaPhongTroTonTai(dienNuoc.MaPhongTro))
            {
                thongBao = "Mã phòng trọ không tồn tại.";
                return false;
            }

            if (dienNuocDAL.KiemTraHoaDonDaThanhToan(dienNuoc.MaPhongTro, dienNuoc.ThangNam))
            {
                thongBao = "Hóa đơn tháng " + dienNuoc.ThangNam.ToString("MM/yyyy") +
                           " của phòng " + dienNuoc.MaPhongTro +
                           " đã thanh toán, không thể cập nhật chỉ số điện nước.";
                return false;
            }

            if (dienNuocDAL.KiemTraPhongThangTonTai(
                dienNuoc.MaPhongTro,
                dienNuoc.ThangNam,
                dienNuoc.MaDienNuoc))
            {
                thongBao = "Phòng này đã có bản ghi điện nước trong tháng "
                           + dienNuoc.ThangNam.ToString("MM/yyyy") + ".";
                return false;
            }

            string loiLienKetChiSo = KiemTraLienKetChiSoCongTo(dienNuoc);

            if (!string.IsNullOrEmpty(loiLienKetChiSo))
            {
                thongBao = loiLienKetChiSo;
                return false;
            }

            bool ketQua = dienNuocDAL.CapNhatDienNuoc(dienNuoc);

            thongBao = ketQua
                ? "Cập nhật chỉ số điện nước thành công."
                : "Cập nhật chỉ số điện nước thất bại.";

            return ketQua;
        }

        public bool XoaDienNuoc(string maDienNuoc, out string thongBao)
        {
            maDienNuoc = maDienNuoc.Trim();

            if (string.IsNullOrWhiteSpace(maDienNuoc))
            {
                thongBao = "Vui lòng chọn bản ghi điện nước cần xóa.";
                return false;
            }

            if (!dienNuocDAL.KiemTraMaDienNuocTonTai(maDienNuoc))
            {
                thongBao = "Không tìm thấy bản ghi điện nước cần xóa.";
                return false;
            }

            if (dienNuocDAL.KiemTraHoaDonDaThanhToanTheoMaDienNuoc(maDienNuoc))
            {
                thongBao = "Bản ghi điện nước này đã được dùng trong hóa đơn đã thanh toán, không thể xóa.";
                return false;
            }

            if (dienNuocDAL.KiemTraCoDuLieuThangSauTheoMaDienNuoc(maDienNuoc))
            {
                thongBao = "Không thể xóa bản ghi này vì tháng sau đang dùng chỉ số của tháng này. Vui lòng xóa hoặc xử lý tháng sau trước.";
                return false;
            }

            bool ketQua = dienNuocDAL.XoaDienNuoc(maDienNuoc);

            thongBao = ketQua
                ? "Xóa chỉ số điện nước thành công."
                : "Xóa chỉ số điện nước thất bại.";

            return ketQua;
        }

        private string KiemTraDuLieuDienNuoc(DienNuocDTO dienNuoc)
        {
            if (string.IsNullOrWhiteSpace(dienNuoc.MaDienNuoc))
                return "Mã điện nước không được rỗng.";

            if (dienNuoc.MaDienNuoc.Length > 20)
                return "Mã điện nước không được vượt quá 20 ký tự.";

            if (string.IsNullOrWhiteSpace(dienNuoc.MaPhongTro))
                return "Vui lòng chọn mã phòng trọ.";

            if (dienNuoc.ThangNam.Year < 2000)
                return "Tháng tiêu thụ không hợp lệ.";

            DateTime thangHienTai = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            if (dienNuoc.ThangNam > thangHienTai)
                return "Không được nhập chỉ số cho tháng lớn hơn tháng hiện tại.";

            if (dienNuoc.SoDienCu < 0)
                return "Chỉ số điện cũ phải là số nguyên không âm.";

            if (dienNuoc.SoDienMoi < 0)
                return "Chỉ số điện mới phải là số nguyên không âm.";

            if (dienNuoc.SoDienMoi < dienNuoc.SoDienCu)
                return "Chỉ số điện mới không được nhỏ hơn chỉ số điện cũ.";

            if (dienNuoc.SoNuocCu < 0)
                return "Chỉ số nước cũ phải là số nguyên không âm.";

            if (dienNuoc.SoNuocMoi < 0)
                return "Chỉ số nước mới phải là số nguyên không âm.";

            if (dienNuoc.SoNuocMoi < dienNuoc.SoNuocCu)
                return "Chỉ số nước mới không được nhỏ hơn chỉ số nước cũ.";

            if (dienNuoc.DonGiaDien <= 0)
                return "Đơn giá điện phải là số lớn hơn 0.";

            if (dienNuoc.DonGiaNuoc <= 0)
                return "Đơn giá nước phải là số lớn hơn 0.";

            if (dienNuoc.DonGiaDien > 1000000)
                return "Đơn giá điện không hợp lệ.";

            if (dienNuoc.DonGiaNuoc > 1000000)
                return "Đơn giá nước không hợp lệ.";

            return "";
        }

        private string KiemTraLienKetChiSoCongTo(DienNuocDTO dienNuoc)
        {
            DataTable dtThangTruoc = dienNuocDAL.LayChiSoThangTruoc(
                dienNuoc.MaPhongTro,
                dienNuoc.ThangNam
            );

            if (dtThangTruoc.Rows.Count > 0)
            {
                DataRow rowTruoc = dtThangTruoc.Rows[0];

                int soDienMoiThangTruoc = Convert.ToInt32(rowTruoc["SoDienMoi"]);
                int soNuocMoiThangTruoc = Convert.ToInt32(rowTruoc["SoNuocMoi"]);

                int soDienCuDung = soDienMoiThangTruoc + 1;
                int soNuocCuDung = soNuocMoiThangTruoc + 1;

                if (dienNuoc.SoDienCu != soDienCuDung)
                {
                    return "Chỉ số điện cũ tháng "
                           + dienNuoc.ThangNam.ToString("MM/yyyy")
                           + " phải bằng chỉ số điện mới tháng trước + 1. "
                           + "Giá trị đúng là " + soDienCuDung + ".";
                }

                if (dienNuoc.SoNuocCu != soNuocCuDung)
                {
                    return "Chỉ số nước cũ tháng "
                           + dienNuoc.ThangNam.ToString("MM/yyyy")
                           + " phải bằng chỉ số nước mới tháng trước + 1. "
                           + "Giá trị đúng là " + soNuocCuDung + ".";
                }
            }

            DataTable dtThangSau = dienNuocDAL.LayChiSoThangSau(
                dienNuoc.MaPhongTro,
                dienNuoc.ThangNam
            );

            if (dtThangSau.Rows.Count > 0)
            {
                DataRow rowSau = dtThangSau.Rows[0];

                int soDienCuThangSau = Convert.ToInt32(rowSau["SoDienCu"]);
                int soNuocCuThangSau = Convert.ToInt32(rowSau["SoNuocCu"]);

                int soDienCuThangSauDung = dienNuoc.SoDienMoi + 1;
                int soNuocCuThangSauDung = dienNuoc.SoNuocMoi + 1;

                if (soDienCuThangSau != soDienCuThangSauDung)
                {
                    return "Không thể lưu vì dữ liệu điện tháng sau đang có chỉ số cũ là "
                           + soDienCuThangSau
                           + ". Nếu sửa chỉ số điện mới tháng này, chỉ số điện cũ tháng sau phải là "
                           + soDienCuThangSauDung + ".";
                }

                if (soNuocCuThangSau != soNuocCuThangSauDung)
                {
                    return "Không thể lưu vì dữ liệu nước tháng sau đang có chỉ số cũ là "
                           + soNuocCuThangSau
                           + ". Nếu sửa chỉ số nước mới tháng này, chỉ số nước cũ tháng sau phải là "
                           + soNuocCuThangSauDung + ".";
                }
            }

            return "";
        }

        private void ChuanHoaVaTinhTien(DienNuocDTO dienNuoc)
        {
            dienNuoc.MaDienNuoc = dienNuoc.MaDienNuoc?.Trim() ?? "";
            dienNuoc.MaPhongTro = dienNuoc.MaPhongTro?.Trim() ?? "";

            dienNuoc.ThangNam = new DateTime(
                dienNuoc.ThangNam.Year,
                dienNuoc.ThangNam.Month,
                1
            );

            dienNuoc.TieuThuDien = dienNuoc.SoDienMoi - dienNuoc.SoDienCu;
            dienNuoc.TienDien = dienNuoc.TieuThuDien * dienNuoc.DonGiaDien;

            dienNuoc.TieuThuNuoc = dienNuoc.SoNuocMoi - dienNuoc.SoNuocCu;
            dienNuoc.TienNuoc = dienNuoc.TieuThuNuoc * dienNuoc.DonGiaNuoc;
        }
    }
}
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using PdfFont = iTextSharp.text.Font;
using PdfRectangle = iTextSharp.text.Rectangle;

namespace QuanLyNhaTro.BUS
{
    public static class HopDongPdfService
    {
        // ================== THÔNG TIN BÊN CHO THUÊ ==================
        // Bạn sửa thông tin thật của chủ trọ tại đây.
        private static readonly string TenBenChoThue = "Chu Thị Hương";
        private static readonly string NgaySinhBenChoThue = "01/01/1979";
        private static readonly string DiaChiBenChoThue = "Mỹ Hào - Hưng Yên";
        private static readonly string CCCDBenChoThue = "033306000957";
        private static readonly string SDTBenChoThue = "0344729795";

        // ================== QUY ĐỊNH THANH TOÁN ==================
        private static readonly string HinhThucThanhToan =
            "Thanh toán tiền mặt hoặc chuyển khoản vào cuối tháng.";

        private static readonly string QuyDinhTienDien =
            "Theo chỉ số công tơ, thanh toán vào cuối các tháng.";

        private static readonly string QuyDinhTienNuoc =
            "Theo quy định của nhà trọ, thanh toán vào cuối các tháng.";

        public static void TaoFileHopDongPdf(DataRow row, string filePath)
        {
            string fontThuongPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                "arial.ttf"
            );

            string fontDamPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                "arialbd.ttf"
            );

            string fontNghiengPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                "ariali.ttf"
            );

            BaseFont bfThuong = BaseFont.CreateFont(
                fontThuongPath,
                BaseFont.IDENTITY_H,
                BaseFont.EMBEDDED
            );

            BaseFont bfDam = BaseFont.CreateFont(
                fontDamPath,
                BaseFont.IDENTITY_H,
                BaseFont.EMBEDDED
            );

            BaseFont bfNghieng = BaseFont.CreateFont(
                fontNghiengPath,
                BaseFont.IDENTITY_H,
                BaseFont.EMBEDDED
            );

            PdfFont fThuong = new PdfFont(bfThuong, 12, PdfFont.NORMAL);
            PdfFont fDam = new PdfFont(bfDam, 12, PdfFont.NORMAL);
            PdfFont fDamLon = new PdfFont(bfDam, 16, PdfFont.NORMAL);
            PdfFont fNghieng = new PdfFont(bfNghieng, 12, PdfFont.NORMAL);

            Document document = new Document(PageSize.A4, 45, 45, 35, 35);

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                PdfWriter.GetInstance(document, fs);
                document.Open();

                // ================== QUỐC HIỆU ==================
                ThemDongGiua(document, "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", fDam);
                ThemDongGiua(document, "Độc lập - Tự do - Hạnh phúc", fNghieng);
                ThemDongGiua(document, "-------------------------", fThuong);

                document.Add(new Paragraph(" ", fThuong));

                ThemDongGiua(document, "HỢP ĐỒNG THUÊ PHÒNG TRỌ", fDamLon);
                ThemDongGiua(document, "(Số: " + S(row, "MaHopDong") + "/HĐTN)", fDam);

                document.Add(new Paragraph(" ", fThuong));

                DateTime ngayKy = LayNgay(row, "NgayKy");
                DateTime ngayHetHan = LayNgay(row, "NgayHetHan");

                ThemDoan(
                    document,
                    "Hôm nay, ngày " + ngayKy.Day +
                    " tháng " + ngayKy.Month +
                    " năm " + ngayKy.Year + ";",
                    fThuong
                );

                ThemDoan(document, "Chúng tôi gồm:", fThuong);

                document.Add(new Paragraph(" ", fThuong));

                // ================== 1. BÊN A ==================
                ThemTieuMuc(document, "1. Đại diện bên cho thuê phòng trọ (Bên A):", fDam);

                ThemDoan(
                    document,
                    "Ông/bà: " + TenBenChoThue +
                    "     Sinh ngày: " + NgaySinhBenChoThue,
                    fThuong
                );

                ThemDoan(
                    document,
                    "Nơi đăng ký hộ khẩu thường trú: " + DiaChiBenChoThue,
                    fThuong
                );

                ThemDoan(
                    document,
                    "CMND (CCCD) số: " + CCCDBenChoThue,
                   
                    fThuong
                );

                ThemDoan(
                    document,
                    "Số điện thoại liên hệ: " + SDTBenChoThue,
                    fThuong
                );

                document.Add(new Paragraph(" ", fThuong));

                // ================== 2. BÊN B ==================
                ThemTieuMuc(document, "2. Bên thuê phòng trọ (Bên B):", fDam);

                ThemDoan(
                    document,
                    "Ông/bà: " + S(row, "TenKhachThue") +
                    "     Sinh ngày: " + NgayVn(row, "NgaySinh"),
                    fThuong
                );

                ThemDoan(
                    document,
                    "Nơi đăng ký hộ khẩu thường trú: " + S(row, "QueQuan"),
                    fThuong
                );

                ThemDoan(
                    document,
                    "Số CMND (CCCD): " + S(row, "CMNDCCCD"),
                    fThuong
                );

                ThemDoan(
                    document,
                    "Số điện thoại liên hệ: " + S(row, "SoDienThoai"),
                    fThuong
                );

                document.Add(new Paragraph(" ", fThuong));

                // ================== THỎA THUẬN THUÊ PHÒNG ==================
                ThemDoan(
                    document,
                    "Sau khi bàn bạc kỹ lưỡng, hai bên cùng thống nhất như sau:",
                    fThuong
                );

                ThemDoan(
                    document,
                    "Bên A đồng ý cho bên B thuê 01 phòng trọ mã phòng " +
                    S(row, "MaPhongTro") +
                    ", tầng " + S(row, "Tang") +
                    ", số phòng " + S(row, "SoPhong") + ".",
                    fThuong
                );

                ThemDoan(
                    document,
                    "Giá thuê: " + Tien(row, "GiaThue") + " đ/tháng",
                    fThuong
                );

                ThemDoan(
                    document,
                    "Hình thức thanh toán: " + HinhThucThanhToan,
                    fThuong
                );

                ThemDoan(
                    document,
                    "Tiền điện: " + QuyDinhTienDien,
                    fThuong
                );

                ThemDoan(
                    document,
                    "Tiền nước: " + QuyDinhTienNuoc,
                    fThuong
                );

                ThemDoan(
                    document,
                    "Tiền đặt cọc: " + Tien(row, "TienCoc") + " đồng.",
                    fThuong
                );

                ThemDoan(
                    document,
                    "Hợp đồng có giá trị kể từ ngày " +
                    ngayKy.Day + " tháng " + ngayKy.Month + " năm " + ngayKy.Year +
                    " đến ngày " +
                    ngayHetHan.Day + " tháng " + ngayHetHan.Month + " năm " + ngayHetHan.Year + ".",
                    fThuong
                );

                document.Add(new Paragraph(" ", fThuong));

                // ================== 3. TRÁCH NHIỆM CỦA CÁC BÊN ==================
                ThemTieuMuc(document, "3. TRÁCH NHIỆM CỦA CÁC BÊN", fDam);

                ThemTieuMucThutVao(document, "* Trách nhiệm của bên A:", fDam);

                ThemGachDauDong(
                    document,
                    "Tạo mọi điều kiện thuận lợi để bên B thực hiện theo hợp đồng.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Cung cấp nguồn điện, nước đầy đủ cho bên B sử dụng.",
                    fThuong
                );

                document.Add(new Paragraph(" ", fThuong));

                ThemTieuMucThutVao(document, "* Trách nhiệm của bên B:", fDam);

                ThemGachDauDong(
                    document,
                    "Thanh toán đầy đủ tiền theo đúng thỏa thuận.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Bảo quản các trang thiết bị và cơ sở vật chất của bên A trang bị cho ban đầu, làm hỏng phải sửa, mất phải đền.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Không được tự ý sửa chữa, cải tạo cơ sở vật chất khi chưa được sự đồng ý của bên A.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Luôn có ý thức giữ gìn vệ sinh trong và ngoài khu vực phòng trọ.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Bên B phải chấp hành mọi quy định của pháp luật Nhà nước và quy định của địa phương.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Nếu bên B cho khách ở qua đêm thì phải báo trước và được sự đồng ý của bên A, đồng thời phải chịu trách nhiệm về các hành vi vi phạm pháp luật của khách trong thời gian ở lại nếu có.",
                    fThuong
                );

                document.Add(new Paragraph(" ", fThuong));

                // ================== 4. TRÁCH NHIỆM CHUNG ==================
                ThemTieuMuc(document, "4. TRÁCH NHIỆM CHUNG", fDam);

                ThemGachDauDong(
                    document,
                    "Hai bên phải tạo điều kiện thuận lợi cho nhau để thực hiện hợp đồng.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Nếu một trong hai bên vi phạm hợp đồng trong thời gian hợp đồng vẫn còn hiệu lực thì bên còn lại có quyền đơn phương chấm dứt hợp đồng thuê nhà trọ. Nếu hành vi vi phạm gây tổn thất cho bên bị vi phạm thì bên vi phạm phải bồi thường mọi thiệt hại đã gây ra.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Trong trường hợp muốn chấm dứt hợp đồng trước thời hạn, cần phải báo trước cho bên kia ít nhất 30 ngày và hai bên phải có sự thống nhất với nhau.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Kết thúc hợp đồng, Bên A phải trả lại đầy đủ tiền đặt cọc cho Bên B sau khi đã trừ các khoản còn nợ, tiền khấu trừ hoặc bồi thường nếu có.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Bên nào vi phạm các điều khoản chung thì phải chịu trách nhiệm trước pháp luật.",
                    fThuong
                );

                ThemGachDauDong(
                    document,
                    "Hợp đồng này được lập thành 02 bản và có giá trị pháp lý như nhau, mỗi bên giữ một bản.",
                    fThuong
                );

                document.Add(new Paragraph(" ", fThuong));
                document.Add(new Paragraph(" ", fThuong));

                // ================== CHỮ KÝ ==================
                PdfPTable tableKyTen = new PdfPTable(2);
                tableKyTen.WidthPercentage = 100;
                tableKyTen.SetWidths(new float[] { 1, 1 });

                PdfPCell cellA = new PdfPCell();
                cellA.Border = PdfRectangle.NO_BORDER;
                cellA.HorizontalAlignment = Element.ALIGN_CENTER;
                cellA.AddElement(CanGiua("ĐẠI DIỆN BÊN A", fDam));
                cellA.AddElement(CanGiua("(Ký và ghi họ tên)", fNghieng));
                cellA.AddElement(new Paragraph(" ", fThuong));
                cellA.AddElement(new Paragraph(" ", fThuong));
                cellA.AddElement(new Paragraph(" ", fThuong));
                cellA.AddElement(CanGiua(TenBenChoThue, fThuong));

                PdfPCell cellB = new PdfPCell();
                cellB.Border = PdfRectangle.NO_BORDER;
                cellB.HorizontalAlignment = Element.ALIGN_CENTER;
                cellB.AddElement(CanGiua("ĐẠI DIỆN BÊN B", fDam));
                cellB.AddElement(CanGiua("(Ký và ghi họ tên)", fNghieng));
                cellB.AddElement(new Paragraph(" ", fThuong));
                cellB.AddElement(new Paragraph(" ", fThuong));
                cellB.AddElement(new Paragraph(" ", fThuong));
                cellB.AddElement(CanGiua("Đại diện: " + S(row, "TenKhachThue"), fThuong));

                tableKyTen.AddCell(cellA);
                tableKyTen.AddCell(cellB);

                document.Add(tableKyTen);

                document.Close();
            }
        }

        private static void ThemDongGiua(Document document, string noiDung, PdfFont font)
        {
            Paragraph p = new Paragraph(noiDung, font);
            p.Alignment = Element.ALIGN_CENTER;
            p.SpacingAfter = 4;
            document.Add(p);
        }

        private static Paragraph CanGiua(string noiDung, PdfFont font)
        {
            Paragraph p = new Paragraph(noiDung, font);
            p.Alignment = Element.ALIGN_CENTER;
            return p;
        }

        private static void ThemDoan(Document document, string noiDung, PdfFont font)
        {
            Paragraph p = new Paragraph(noiDung, font);
            p.Alignment = Element.ALIGN_JUSTIFIED;
            p.FirstLineIndent = 25;
            p.SpacingAfter = 6;
            document.Add(p);
        }

        private static void ThemTieuMuc(Document document, string noiDung, PdfFont font)
        {
            Paragraph p = new Paragraph(noiDung, font);
            p.SpacingBefore = 4;
            p.SpacingAfter = 6;
            document.Add(p);
        }

        private static void ThemTieuMucThutVao(Document document, string noiDung, PdfFont font)
        {
            Paragraph p = new Paragraph(noiDung, font);
            p.IndentationLeft = 25;
            p.SpacingBefore = 4;
            p.SpacingAfter = 6;
            document.Add(p);
        }

        private static void ThemGachDauDong(Document document, string noiDung, PdfFont font)
        {
            Paragraph p = new Paragraph("- " + noiDung, font);
            p.Alignment = Element.ALIGN_JUSTIFIED;
            p.IndentationLeft = 25;
            p.SpacingAfter = 5;
            document.Add(p);
        }

        private static string S(DataRow row, string tenCot)
        {
            if (!row.Table.Columns.Contains(tenCot))
                return "";

            if (row[tenCot] == DBNull.Value)
                return "";

            return row[tenCot]?.ToString() ?? "";
        }

        private static string NgayVn(DataRow row, string tenCot)
        {
            string value = S(row, tenCot);

            if (DateTime.TryParse(value, out DateTime date))
                return date.ToString("dd/MM/yyyy");

            return "...../...../.........";
        }

        private static DateTime LayNgay(DataRow row, string tenCot)
        {
            string value = S(row, tenCot);

            if (DateTime.TryParse(value, out DateTime date))
                return date;

            return DateTime.Now;
        }

        private static string Tien(DataRow row, string tenCot)
        {
            string value = S(row, tenCot);

            if (decimal.TryParse(value, out decimal money))
                return money.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));

            return "0";
        }
    }
}
#pragma warning disable
using QuanLyNhaTro.DTO;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

using PdfDocument = iTextSharp.text.Document;
using PdfPageSize = iTextSharp.text.PageSize;
using PdfParagraph = iTextSharp.text.Paragraph;
using PdfPhrase = iTextSharp.text.Phrase;
using PdfFont = iTextSharp.text.Font;
using PdfElement = iTextSharp.text.Element;
using PdfRectangle = iTextSharp.text.Rectangle;
using PdfBaseColor = iTextSharp.text.BaseColor;
using PdfWriter = iTextSharp.text.pdf.PdfWriter;
using PdfBaseFont = iTextSharp.text.pdf.BaseFont;
using PdfPTable = iTextSharp.text.pdf.PdfPTable;
using PdfPCell = iTextSharp.text.pdf.PdfPCell;

namespace QuanLyNhaTro.GUI
{
    public partial class ucChiTiet : UserControl
    {
        private HoaDonDTO hoaDon = new HoaDonDTO();

        public event Action QuayLaiHoaDon;

        public ucChiTiet()
        {
            InitializeComponent();

            btnInHoaDon.Click -= btnInHoaDon_Click;
            btnInHoaDon.Click += btnInHoaDon_Click;

            btnHuyBo.Click -= btnHuyBo_Click;
            btnHuyBo.Click += btnHuyBo_Click;

            CauHinhDataGridView();
        }

        private void CauHinhDataGridView()
        {
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.ScrollBars = ScrollBars.None;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvChiTiet.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvChiTiet.ColumnHeadersHeight = 38;
            dgvChiTiet.RowTemplate.Height = 33;
            dgvChiTiet.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            if (dgvChiTiet.Columns.Count == 0)
            {
                DataGridViewTextBoxColumn colSTT = new DataGridViewTextBoxColumn();
                colSTT.Name = "colSTT";
                colSTT.DataPropertyName = "STT";
                colSTT.HeaderText = "STT";
                colSTT.FillWeight = 15;
                colSTT.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                DataGridViewTextBoxColumn colTenKhoanThu = new DataGridViewTextBoxColumn();
                colTenKhoanThu.Name = "colTenKhoanThu";
                colTenKhoanThu.DataPropertyName = "TenKhoanThu";
                colTenKhoanThu.HeaderText = "Khoản thu";
                colTenKhoanThu.FillWeight = 55;

                DataGridViewTextBoxColumn colSoTien = new DataGridViewTextBoxColumn();
                colSoTien.Name = "colSoTien";
                colSoTien.DataPropertyName = "SoTien";
                colSoTien.HeaderText = "Số tiền";
                colSoTien.FillWeight = 30;
                colSoTien.DefaultCellStyle.Format = "N0";
                colSoTien.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvChiTiet.Columns.Add(colSTT);
                dgvChiTiet.Columns.Add(colTenKhoanThu);
                dgvChiTiet.Columns.Add(colSoTien);
            }
            else
            {
                foreach (DataGridViewColumn col in dgvChiTiet.Columns)
                {
                    if (col.Name == "colSTT" || col.DataPropertyName == "STT")
                    {
                        col.DataPropertyName = "STT";
                        col.HeaderText = "STT";
                        col.FillWeight = 15;
                        col.DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleCenter;
                    }

                    if (col.Name == "colTenKhoanThu" || col.DataPropertyName == "TenKhoanThu")
                    {
                        col.DataPropertyName = "TenKhoanThu";
                        col.HeaderText = "Khoản thu";
                        col.FillWeight = 55;
                    }

                    if (col.Name == "colSoTien" || col.DataPropertyName == "SoTien")
                    {
                        col.DataPropertyName = "SoTien";
                        col.HeaderText = "Số tiền";
                        col.FillWeight = 30;
                        col.DefaultCellStyle.Format = "N0";
                        col.DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
        }

        public void HienThiHoaDon(HoaDonDTO hoaDonCanXem)
        {
            if (hoaDonCanXem == null)
                return;

            hoaDon = hoaDonCanXem;

            lblTieuDe.Text =
                "HÓA ĐƠN THU TIỀN PHÒNG " +
                hoaDon.ThangNam.ToString("MM/yyyy");

            lblMaHoaDon.Text = "Mã hóa đơn: " + hoaDon.MaHoaDon;
            lblMaPhong.Text = "Mã phòng: " + hoaDon.MaPhongTro;
            lblHoaDonThang.Text = "Hóa đơn tháng: " + hoaDon.ThangNam.ToString("MM/yyyy");
            lblNgayLap.Text = "Ngày lập: " + hoaDon.NgayLap.ToString("dd/MM/yyyy");
            lblTrangThai.Text = "Trạng thái: " + hoaDon.TrangThai;

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = TaoBangChiTiet();

            lblTongTien.Text = "Tổng tiền: " + DinhDangTien(LayTongTien());
        }

        private DataTable TaoBangChiTiet()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("STT", typeof(int));
            dt.Columns.Add("TenKhoanThu", typeof(string));
            dt.Columns.Add("SoTien", typeof(decimal));

            int stt = 1;

            dt.Rows.Add(stt++, "Tiền phòng", hoaDon.TienPhong);
            dt.Rows.Add(stt++, "Tiền điện", hoaDon.TienDien);
            dt.Rows.Add(stt++, "Tiền nước", hoaDon.TienNuoc);
            dt.Rows.Add(stt++, "Tiền vệ sinh", hoaDon.TienVeSinh);
            dt.Rows.Add(stt++, "Tiền Internet", hoaDon.TienInternet);
            dt.Rows.Add(stt++, "Tiền dịch vụ khác", hoaDon.TienDichVuKhac);
            dt.Rows.Add(stt++, "Tiền bồi thường thêm", hoaDon.TienBoiThuongThem);

            // Dòng tiền hoàn cọc sẽ hiện nếu hóa đơn có tiền hoàn cọc.
            if (hoaDon.TienHoanCoc > 0)
            {
                dt.Rows.Add(stt++, "Tiền hoàn cọc", -hoaDon.TienHoanCoc);
            }

            return dt;
        }

        private decimal LayTongTien()
        {
            if (hoaDon.TongTien > 0)
                return hoaDon.TongTien;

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

        private string DinhDangTien(decimal soTien)
        {
            return soTien.ToString("N0") + " VNĐ";
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            XuatHoaDonPdf();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            if (QuayLaiHoaDon != null)
                QuayLaiHoaDon.Invoke();
        }

        private void XuatHoaDonPdf()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Title = "Lưu hóa đơn PDF";
            saveFileDialog.Filter = "PDF file (*.pdf)|*.pdf";
            saveFileDialog.FileName =
                "HoaDon_" +
                hoaDon.MaHoaDon + "_" +
                hoaDon.MaPhongTro + "_" +
                hoaDon.ThangNam.ToString("MM-yyyy") +
                ".pdf";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                TaoFilePdf(saveFileDialog.FileName);

                MessageBox.Show(
                    "Xuất hóa đơn PDF thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi xuất hóa đơn PDF: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void TaoFilePdf(string duongDanFile)
        {
            PdfDocument document = new PdfDocument(PdfPageSize.A4, 40, 40, 40, 40);

            using (FileStream stream = new FileStream(duongDanFile, FileMode.Create))
            {
                PdfWriter.GetInstance(document, stream);
                document.Open();

                PdfBaseFont baseFont = TaoFontTiengViet();

                PdfFont fontTieuDe = new PdfFont(baseFont, 18, PdfFont.BOLD);
                PdfFont fontDam = new PdfFont(baseFont, 12, PdfFont.BOLD);
                PdfFont fontThuong = new PdfFont(baseFont, 12, PdfFont.NORMAL);
                PdfFont fontTongTien = new PdfFont(baseFont, 14, PdfFont.BOLD);

                PdfParagraph tieuDe = new PdfParagraph(
                    "HÓA ĐƠN THU TIỀN PHÒNG " +
                    hoaDon.ThangNam.ToString("MM/yyyy"),
                    fontTieuDe
                );

                tieuDe.Alignment = PdfElement.ALIGN_CENTER;
                tieuDe.SpacingAfter = 25;
                document.Add(tieuDe);

                PdfPTable bangThongTin = new PdfPTable(2);
                bangThongTin.WidthPercentage = 100;
                bangThongTin.SetWidths(new float[] { 50, 50 });
                bangThongTin.SpacingAfter = 20;

                ThemOThongTin(bangThongTin, "Mã hóa đơn: " + hoaDon.MaHoaDon, fontThuong);
                ThemOThongTin(bangThongTin, "Mã phòng: " + hoaDon.MaPhongTro, fontThuong);
                ThemOThongTin(bangThongTin, "Hóa đơn tháng: " + hoaDon.ThangNam.ToString("MM/yyyy"), fontThuong);
                ThemOThongTin(bangThongTin, "Ngày lập: " + hoaDon.NgayLap.ToString("dd/MM/yyyy"), fontThuong);
                ThemOThongTin(bangThongTin, "Trạng thái: " + hoaDon.TrangThai, fontThuong);
                ThemOThongTin(bangThongTin, "", fontThuong);

                document.Add(bangThongTin);

                PdfPTable bangChiTiet = new PdfPTable(3);
                bangChiTiet.WidthPercentage = 100;
                bangChiTiet.SetWidths(new float[] { 12, 58, 30 });
                bangChiTiet.SpacingAfter = 20;

                ThemOHeader(bangChiTiet, "STT", fontDam);
                ThemOHeader(bangChiTiet, "Khoản thu", fontDam);
                ThemOHeader(bangChiTiet, "Số tiền", fontDam);

                DataTable dt = TaoBangChiTiet();

                foreach (DataRow row in dt.Rows)
                {
                    ThemODuLieu(
                        bangChiTiet,
                        row["STT"].ToString(),
                        fontThuong,
                        PdfElement.ALIGN_CENTER
                    );

                    ThemODuLieu(
                        bangChiTiet,
                        row["TenKhoanThu"].ToString(),
                        fontThuong,
                        PdfElement.ALIGN_LEFT
                    );

                    decimal soTien = Convert.ToDecimal(row["SoTien"]);

                    ThemODuLieu(
                        bangChiTiet,
                        DinhDangTien(soTien),
                        fontThuong,
                        PdfElement.ALIGN_RIGHT
                    );
                }

                document.Add(bangChiTiet);

                PdfParagraph tongTien = new PdfParagraph(
                    "Tổng tiền: " + DinhDangTien(LayTongTien()),
                    fontTongTien
                );

                tongTien.Alignment = PdfElement.ALIGN_RIGHT;
                tongTien.SpacingBefore = 15;
                document.Add(tongTien);

                document.Close();
            }
        }

        private PdfBaseFont TaoFontTiengViet()
        {
            string fontArial = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                "arial.ttf"
            );

            string fontTimes = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                "times.ttf"
            );

            string fontPath = File.Exists(fontArial) ? fontArial : fontTimes;

            return PdfBaseFont.CreateFont(
                fontPath,
                PdfBaseFont.IDENTITY_H,
                PdfBaseFont.EMBEDDED
            );
        }

        private void ThemOThongTin(PdfPTable table, string noiDung, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new PdfPhrase(noiDung, font));
            cell.Border = PdfRectangle.NO_BORDER;
            cell.PaddingBottom = 8;
            table.AddCell(cell);
        }

        private void ThemOHeader(PdfPTable table, string noiDung, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new PdfPhrase(noiDung, font));
            cell.HorizontalAlignment = PdfElement.ALIGN_CENTER;
            cell.VerticalAlignment = PdfElement.ALIGN_MIDDLE;
            cell.BackgroundColor = new PdfBaseColor(211, 211, 211);
            cell.Padding = 7;
            table.AddCell(cell);
        }

        private void ThemODuLieu(PdfPTable table, string noiDung, PdfFont font, int canLe)
        {
            PdfPCell cell = new PdfPCell(new PdfPhrase(noiDung, font));
            cell.HorizontalAlignment = canLe;
            cell.VerticalAlignment = PdfElement.ALIGN_MIDDLE;
            cell.Padding = 7;
            table.AddCell(cell);
        }
    }
}
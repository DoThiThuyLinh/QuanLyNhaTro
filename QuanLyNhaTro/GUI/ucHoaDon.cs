#pragma warning disable
using ClosedXML.Excel;
using QuanLyNhaTro.BUS;
using QuanLyNhaTro.DTO;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhaTro.GUI
{
    public partial class ucHoaDon : UserControl
    {
        private HoaDonBUS hoaDonBUS = new HoaDonBUS();

        private bool daLoadForm = false;
        private bool dangNhanTienKetThucHopDong = false;

        public ucHoaDon()
        {
            InitializeComponent();

            this.Load -= ucHoaDon_Load;
            this.Load += ucHoaDon_Load;

            btnThem.Click -= btnThem_Click;
            btnThem.Click += btnThem_Click;

            btnCapNhat.Click -= btnCapNhat_Click;
            btnCapNhat.Click += btnCapNhat_Click;

            btnThanhToan.Click -= btnThanhToan_Click;
            btnThanhToan.Click += btnThanhToan_Click;

            btnXemChiTiet.Click -= btnXemChiTiet_Click;
            btnXemChiTiet.Click += btnXemChiTiet_Click;

            btnHienThi.Click -= btnHienThi_Click;
            btnHienThi.Click += btnHienThi_Click;

            btnXuatExcel.Click -= btnXuatExcel_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;

            txtTimKiem.TextChanged -= txtTimKiem_TextChanged;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            dgvHoaDonThanhToan.CellClick -= dgvHoaDonThanhToan_CellClick;
            dgvHoaDonThanhToan.CellClick += dgvHoaDonThanhToan_CellClick;

            txtMaPhong.Leave -= txtMaPhong_Leave;
            txtMaPhong.Leave += txtMaPhong_Leave;

            dtpHoaDon.ValueChanged -= dtpHoaDon_ValueChanged;
            dtpHoaDon.ValueChanged += dtpHoaDon_ValueChanged;

            txtTienVeSinh.TextChanged -= txtTien_TextChanged;
            txtTienVeSinh.TextChanged += txtTien_TextChanged;

            txtTienInternet.TextChanged -= txtTien_TextChanged;
            txtTienInternet.TextChanged += txtTien_TextChanged;

            txtTienDVKhac.TextChanged -= txtTien_TextChanged;
            txtTienDVKhac.TextChanged += txtTien_TextChanged;

            txtTienHoanCoc.TextChanged -= txtTien_TextChanged;
            txtTienHoanCoc.TextChanged += txtTien_TextChanged;

            txtTienBoiThuong.TextChanged -= txtTien_TextChanged;
            txtTienBoiThuong.TextChanged += txtTien_TextChanged;

            txtTienVeSinh.KeyPress -= ChiChoNhapTien_KeyPress;
            txtTienVeSinh.KeyPress += ChiChoNhapTien_KeyPress;

            txtTienInternet.KeyPress -= ChiChoNhapTien_KeyPress;
            txtTienInternet.KeyPress += ChiChoNhapTien_KeyPress;

            txtTienDVKhac.KeyPress -= ChiChoNhapTien_KeyPress;
            txtTienDVKhac.KeyPress += ChiChoNhapTien_KeyPress;
        }

        private void ucHoaDon_Load(object sender, EventArgs e)
        {
            if (daLoadForm)
                return;

            KhoiTaoBanDau();
            TaiDanhSachHoaDon();

            if (!dangNhanTienKetThucHopDong)
            {
                LamMoiForm();
            }

            daLoadForm = true;
        }

        private void KhoiTaoBanDau()
        {
            KhoiTaoComboBoxTrangThai();
            DinhDangDateTimePicker();
            DinhDangDataGridView();

            txtMaHoaDon.ReadOnly = true;
            txtMaPhong.ReadOnly = false;

            txtTienPhong.ReadOnly = true;
            txtTienDien.ReadOnly = true;
            txtTienNuoc.ReadOnly = true;
            txtTienHoanCoc.ReadOnly = true;
            txtTienBoiThuong.ReadOnly = true;
            txtTongTien.ReadOnly = true;

            DieuKhienNutTheoTrangThai("");
        }

        private void KhoiTaoComboBoxTrangThai()
        {
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            NapComboTrangThaiTheoNghiepVu("");
        }

        private void NapComboTrangThaiTheoNghiepVu(string trangThaiHienTai)
        {
            cboTrangThai.Items.Clear();

            trangThaiHienTai = trangThaiHienTai?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(trangThaiHienTai))
            {
                cboTrangThai.Items.Add("Chưa thanh toán");
                cboTrangThai.SelectedItem = "Chưa thanh toán";
                cboTrangThai.Enabled = false;
                return;
            }

            if (trangThaiHienTai == "Chưa thanh toán")
            {
                cboTrangThai.Items.Add("Chưa thanh toán");
                cboTrangThai.Items.Add("Đã hủy");
                cboTrangThai.SelectedItem = "Chưa thanh toán";
                cboTrangThai.Enabled = true;
                return;
            }

            cboTrangThai.Items.Add(trangThaiHienTai);
            cboTrangThai.SelectedItem = trangThaiHienTai;
            cboTrangThai.Enabled = false;
        }

        private void DieuKhienNutTheoTrangThai(string trangThai)
        {
            trangThai = trangThai?.Trim() ?? "";

            bool daChonHoaDon = !string.IsNullOrWhiteSpace(txtMaHoaDon.Text);
            bool chuaThanhToan = trangThai == "Chưa thanh toán";

            btnCapNhat.Enabled = daChonHoaDon && chuaThanhToan;
            btnThanhToan.Enabled = daChonHoaDon && chuaThanhToan;
            btnXemChiTiet.Enabled = daChonHoaDon;
        }

        private void DinhDangDateTimePicker()
        {
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.CustomFormat = "dd/MM/yyyy";

            dtpHoaDon.Format = DateTimePickerFormat.Custom;
            dtpHoaDon.CustomFormat = "MM/yyyy";
        }

        private void DinhDangDataGridView()
        {
            dgvHoaDonThanhToan.AutoGenerateColumns = true;
            dgvHoaDonThanhToan.AllowUserToAddRows = false;
            dgvHoaDonThanhToan.AllowUserToDeleteRows = false;
            dgvHoaDonThanhToan.ReadOnly = true;
            dgvHoaDonThanhToan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonThanhToan.MultiSelect = false;
            dgvHoaDonThanhToan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void TaiDanhSachHoaDon()
        {
            dgvHoaDonThanhToan.DataSource = hoaDonBUS.LayDanhSachHoaDon();
            DoiTenCotDataGridView();
            dgvHoaDonThanhToan.ClearSelection();
        }

        private void DoiTenCotDataGridView()
        {
            if (dgvHoaDonThanhToan.Columns.Count == 0)
                return;

            if (dgvHoaDonThanhToan.Columns.Contains("MaHoaDon"))
                dgvHoaDonThanhToan.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";

            if (dgvHoaDonThanhToan.Columns.Contains("MaPhongTro"))
                dgvHoaDonThanhToan.Columns["MaPhongTro"].HeaderText = "Mã phòng";

            if (dgvHoaDonThanhToan.Columns.Contains("ThangNam"))
            {
                dgvHoaDonThanhToan.Columns["ThangNam"].HeaderText = "Hóa đơn tháng";
                dgvHoaDonThanhToan.Columns["ThangNam"].DefaultCellStyle.Format = "MM/yyyy";
            }

            if (dgvHoaDonThanhToan.Columns.Contains("NgayLap"))
            {
                dgvHoaDonThanhToan.Columns["NgayLap"].HeaderText = "Ngày lập";
                dgvHoaDonThanhToan.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            DinhDangCotTien("TienPhong", "Tiền phòng");
            DinhDangCotTien("TienDien", "Tiền điện");
            DinhDangCotTien("TienNuoc", "Tiền nước");
            DinhDangCotTien("TienVeSinh", "Tiền vệ sinh");
            DinhDangCotTien("TienInternet", "Tiền Internet");
            DinhDangCotTien("TienDichVuKhac", "Tiền DV khác");
            DinhDangCotTien("TienHoanCoc", "Tiền hoàn cọc");
            DinhDangCotTien("TienBoiThuongThem", "Tiền bồi thường");
            DinhDangCotTien("TongTien", "Tổng tiền");

            if (dgvHoaDonThanhToan.Columns.Contains("TrangThai"))
                dgvHoaDonThanhToan.Columns["TrangThai"].HeaderText = "Trạng thái";

            if (dgvHoaDonThanhToan.Columns.Contains("GhiChu"))
                dgvHoaDonThanhToan.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void DinhDangCotTien(string tenCot, string tieuDe)
        {
            if (!dgvHoaDonThanhToan.Columns.Contains(tenCot))
                return;

            dgvHoaDonThanhToan.Columns[tenCot].HeaderText = tieuDe;
            dgvHoaDonThanhToan.Columns[tenCot].DefaultCellStyle.Format = "N0";
        }

        private void TaoMaHoaDonMoiLenForm()
        {
            txtMaHoaDon.Text = hoaDonBUS.TaoMaHoaDonMoi();
        }

        private HoaDonDTO LayDuLieuTuForm()
        {
            HoaDonDTO hoaDon = new HoaDonDTO();

            hoaDon.MaHoaDon = txtMaHoaDon.Text.Trim();
            hoaDon.MaPhongTro = txtMaPhong.Text.Trim();

            hoaDon.NgayLap = dtpNgayLap.Value.Date;
            hoaDon.ThangNam = new DateTime(dtpHoaDon.Value.Year, dtpHoaDon.Value.Month, 1);

            hoaDon.TienPhong = ChuyenSangDecimal(txtTienPhong.Text);
            hoaDon.TienDien = ChuyenSangDecimal(txtTienDien.Text);
            hoaDon.TienNuoc = ChuyenSangDecimal(txtTienNuoc.Text);
            hoaDon.TienVeSinh = ChuyenSangDecimal(txtTienVeSinh.Text);
            hoaDon.TienInternet = ChuyenSangDecimal(txtTienInternet.Text);
            hoaDon.TienDichVuKhac = ChuyenSangDecimal(txtTienDVKhac.Text);

            hoaDon.TienHoanCoc = ChuyenSangDecimal(txtTienHoanCoc.Text);
            hoaDon.TienBoiThuongThem = ChuyenSangDecimal(txtTienBoiThuong.Text);

            hoaDon.TongTien = ChuyenSangDecimal(txtTongTien.Text);
            hoaDon.TrangThai = cboTrangThai.Text.Trim();
            hoaDon.GhiChu = txtGhiChu.Text.Trim();

            return hoaDon;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            LoadThongTinPhongVaDienNuoc();
            TinhTongTienHoaDon();

            HoaDonDTO hoaDon = LayDuLieuTuForm();
            hoaDon.TrangThai = "Chưa thanh toán";

            bool ketQua = hoaDonBUS.ThemHoaDon(
                hoaDon,
                out string thongBao
            );

            MessageBox.Show(
                thongBao,
                "Thông báo",
                MessageBoxButtons.OK,
                ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );

            if (ketQua)
            {
                TaiDanhSachHoaDon();
                LamMoiForm();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHoaDon.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn hóa đơn cần cập nhật.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            LoadThongTinPhongVaDienNuoc();
            TinhTongTienHoaDon();

            HoaDonDTO hoaDon = LayDuLieuTuForm();

            bool ketQua = hoaDonBUS.CapNhatHoaDon(
                hoaDon,
                out string thongBao
            );

            MessageBox.Show(
                thongBao,
                "Thông báo",
                MessageBoxButtons.OK,
                ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );

            if (ketQua)
            {
                TaiDanhSachHoaDon();
                LamMoiForm();
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            string maHoaDon = txtMaHoaDon.Text.Trim();

            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                MessageBox.Show(
                    "Vui lòng chọn hóa đơn cần thanh toán.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thanh toán hóa đơn này không?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            bool ketQua = hoaDonBUS.ThanhToanHoaDon(
                maHoaDon,
                out string thongBao
            );

            MessageBox.Show(
                thongBao,
                "Thông báo",
                MessageBoxButtons.OK,
                ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );

            if (ketQua)
            {
                TaiDanhSachHoaDon();
                LamMoiForm();
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonThanhToan.CurrentRow == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn hóa đơn cần xem chi tiết.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            HoaDonDTO hoaDon = LayHoaDonTuDongDangChon(dgvHoaDonThanhToan.CurrentRow);

            Form frm = new Form();
            frm.Text = "Chi tiết hóa đơn";
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.Size = new System.Drawing.Size(1300, 850);
            frm.MinimumSize = new System.Drawing.Size(1250, 800);
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox = false;
            frm.MinimizeBox = false;
            frm.BackColor = System.Drawing.Color.White;

            ucChiTiet uc = new ucChiTiet();
            uc.Dock = DockStyle.Fill;
            uc.HienThiHoaDon(hoaDon);

            uc.QuayLaiHoaDon += () =>
            {
                frm.Close();
            };

            frm.Controls.Add(uc);
            frm.ShowDialog();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            TaiDanhSachHoaDon();
            LamMoiForm();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonThanhToan.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu hóa đơn để xuất Excel.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Lưu danh sách hóa đơn";
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "DanhSachHoaDon_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    XuatDanhSachHoaDonRaExcel(saveFileDialog.FileName);

                    MessageBox.Show(
                        "Xuất danh sách hóa đơn ra Excel thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    if (File.Exists(saveFileDialog.FileName))
                    {
                        Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
                        {
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi khi xuất Excel: " + ex.Message,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void XuatDanhSachHoaDonRaExcel(string filePath)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet worksheet = workbook.Worksheets.Add("Danh sách hóa đơn");

                var cotHienThi = dgvHoaDonThanhToan.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .OrderBy(c => c.DisplayIndex)
                    .ToList();

                int tongCot = cotHienThi.Count;

                if (tongCot == 0)
                    return;

                worksheet.Cell(1, 1).Value = "DANH SÁCH HÓA ĐƠN THANH TOÁN";
                worksheet.Range(1, 1, 1, tongCot).Merge();

                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                worksheet.Cell(2, 1).Value = "Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                worksheet.Range(2, 1, 2, tongCot).Merge();
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                int dongHeader = 4;

                for (int i = 0; i < cotHienThi.Count; i++)
                {
                    worksheet.Cell(dongHeader, i + 1).Value = cotHienThi[i].HeaderText;
                    worksheet.Cell(dongHeader, i + 1).Style.Font.Bold = true;
                    worksheet.Cell(dongHeader, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(dongHeader, i + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Cell(dongHeader, i + 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
                    worksheet.Cell(dongHeader, i + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                int dongExcel = dongHeader + 1;

                foreach (DataGridViewRow row in dgvHoaDonThanhToan.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    for (int i = 0; i < cotHienThi.Count; i++)
                    {
                        DataGridViewColumn col = cotHienThi[i];
                        object value = row.Cells[col.Name].Value;

                        IXLCell cell = worksheet.Cell(dongExcel, i + 1);

                        if (value == null || value == DBNull.Value)
                        {
                            cell.Value = "";
                        }
                        else if (LaCotTien(col.Name))
                        {
                            if (decimal.TryParse(value.ToString(), out decimal tien))
                            {
                                cell.Value = Convert.ToDouble(tien);
                                cell.Style.NumberFormat.Format = "#,##0";
                            }
                            else
                            {
                                cell.Value = value.ToString();
                            }
                        }
                        else if (LaCotNgay(col.Name))
                        {
                            if (DateTime.TryParse(value.ToString(), out DateTime ngay))
                            {
                                cell.Value = ngay;
                                cell.Style.DateFormat.Format = col.Name == "ThangNam"
                                    ? "MM/yyyy"
                                    : "dd/MM/yyyy";
                            }
                            else
                            {
                                cell.Value = value.ToString();
                            }
                        }
                        else
                        {
                            cell.Value = value.ToString();
                        }

                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                        if (col.Name == "GhiChu")
                            cell.Style.Alignment.WrapText = true;
                    }

                    dongExcel++;
                }

                int dongCuoi = dongExcel - 1;

                if (dongCuoi >= dongHeader)
                {
                    worksheet.Range(dongHeader, 1, dongCuoi, tongCot).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Range(dongHeader, 1, dongCuoi, tongCot).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                worksheet.Columns().AdjustToContents();
                worksheet.SheetView.FreezeRows(dongHeader);

                workbook.SaveAs(filePath);
            }
        }

        private bool LaCotTien(string tenCot)
        {
            return tenCot == "TienPhong"
                || tenCot == "TienDien"
                || tenCot == "TienNuoc"
                || tenCot == "TienVeSinh"
                || tenCot == "TienInternet"
                || tenCot == "TienDichVuKhac"
                || tenCot == "TienHoanCoc"
                || tenCot == "TienBoiThuongThem"
                || tenCot == "TongTien";
        }

        private bool LaCotNgay(string tenCot)
        {
            return tenCot == "NgayLap"
                || tenCot == "ThangNam";
        }

        private HoaDonDTO LayHoaDonTuDongDangChon(DataGridViewRow row)
        {
            HoaDonDTO hoaDon = new HoaDonDTO();

            hoaDon.MaHoaDon = LayGiaTriO(row, "MaHoaDon");
            hoaDon.MaPhongTro = LayGiaTriO(row, "MaPhongTro");

            hoaDon.ThangNam = LayNgayTuGrid(row, "ThangNam");
            hoaDon.NgayLap = LayNgayTuGrid(row, "NgayLap");

            hoaDon.TienPhong = LayDecimalTuGrid(row, "TienPhong");
            hoaDon.TienDien = LayDecimalTuGrid(row, "TienDien");
            hoaDon.TienNuoc = LayDecimalTuGrid(row, "TienNuoc");
            hoaDon.TienVeSinh = LayDecimalTuGrid(row, "TienVeSinh");
            hoaDon.TienInternet = LayDecimalTuGrid(row, "TienInternet");
            hoaDon.TienDichVuKhac = LayDecimalTuGrid(row, "TienDichVuKhac");
            hoaDon.TienHoanCoc = LayDecimalTuGrid(row, "TienHoanCoc");
            hoaDon.TienBoiThuongThem = LayDecimalTuGrid(row, "TienBoiThuongThem");
            hoaDon.TongTien = LayDecimalTuGrid(row, "TongTien");

            hoaDon.TrangThai = LayGiaTriO(row, "TrangThai");
            hoaDon.GhiChu = LayGiaTriO(row, "GhiChu");

            return hoaDon;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            dgvHoaDonThanhToan.DataSource = hoaDonBUS.TimKiemHoaDon(txtTimKiem.Text);
            DoiTenCotDataGridView();
        }

        private void dgvHoaDonThanhToan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvHoaDonThanhToan.Rows[e.RowIndex];

            txtMaHoaDon.Text = LayGiaTriO(row, "MaHoaDon");
            txtMaPhong.Text = LayGiaTriO(row, "MaPhongTro");

            if (DateTime.TryParse(LayGiaTriO(row, "NgayLap"), out DateTime ngayLap))
                dtpNgayLap.Value = ngayLap;

            if (DateTime.TryParse(LayGiaTriO(row, "ThangNam"), out DateTime thangNam))
                dtpHoaDon.Value = thangNam;

            txtTienPhong.Text = DinhDangTien(LayGiaTriO(row, "TienPhong"));
            txtTienDien.Text = DinhDangTien(LayGiaTriO(row, "TienDien"));
            txtTienNuoc.Text = DinhDangTien(LayGiaTriO(row, "TienNuoc"));
            txtTienVeSinh.Text = DinhDangTien(LayGiaTriO(row, "TienVeSinh"));
            txtTienInternet.Text = DinhDangTien(LayGiaTriO(row, "TienInternet"));
            txtTienDVKhac.Text = DinhDangTien(LayGiaTriO(row, "TienDichVuKhac"));
            txtTienHoanCoc.Text = DinhDangTien(LayGiaTriO(row, "TienHoanCoc"));
            txtTienBoiThuong.Text = DinhDangTien(LayGiaTriO(row, "TienBoiThuongThem"));
            txtTongTien.Text = DinhDangTien(LayGiaTriO(row, "TongTien"));

            string trangThai = LayGiaTriO(row, "TrangThai");
            NapComboTrangThaiTheoNghiepVu(trangThai);
            DieuKhienNutTheoTrangThai(trangThai);

            cboTrangThai.Text = trangThai;
            txtGhiChu.Text = LayGiaTriO(row, "GhiChu");
        }

        private string LayGiaTriO(DataGridViewRow row, string tenCot)
        {
            if (row == null)
                return "";

            if (row.DataGridView == null)
                return "";

            if (!row.DataGridView.Columns.Contains(tenCot))
                return "";

            object value = row.Cells[tenCot].Value;

            if (value == null || value == DBNull.Value)
                return "";

            return value.ToString();
        }

        private decimal LayDecimalTuGrid(DataGridViewRow row, string tenCot)
        {
            if (row == null)
                return 0;

            if (row.DataGridView == null)
                return 0;

            if (!row.DataGridView.Columns.Contains(tenCot))
                return 0;

            object value = row.Cells[tenCot].Value;

            if (value == null || value == DBNull.Value)
                return 0;

            if (value is decimal)
                return (decimal)value;

            if (value is int)
                return Convert.ToDecimal(value);

            if (value is long)
                return Convert.ToDecimal(value);

            if (value is double)
                return Convert.ToDecimal(value);

            if (value is float)
                return Convert.ToDecimal(value);

            string text = value.ToString().Trim();

            if (string.IsNullOrWhiteSpace(text))
                return 0;

            text = text.Replace("VNĐ", "");
            text = text.Replace("VND", "");
            text = text.Replace("₫", "");
            text = text.Replace(" ", "");
            text = text.Replace(".", "");
            text = text.Replace(",", "");

            if (decimal.TryParse(text, out decimal ketQua))
                return ketQua;

            return 0;
        }

        private DateTime LayNgayTuGrid(DataGridViewRow row, string tenCot)
        {
            if (row == null)
                return DateTime.Now;

            if (row.DataGridView == null)
                return DateTime.Now;

            if (!row.DataGridView.Columns.Contains(tenCot))
                return DateTime.Now;

            object value = row.Cells[tenCot].Value;

            if (value == null || value == DBNull.Value)
                return DateTime.Now;

            if (value is DateTime)
                return ((DateTime)value).Date;

            string text = value.ToString().Trim();

            if (string.IsNullOrWhiteSpace(text))
                return DateTime.Now;

            if (DateTime.TryParseExact(
                text,
                "MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime thangNam))
            {
                return thangNam.Date;
            }

            if (DateTime.TryParseExact(
                text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime ngay))
            {
                return ngay.Date;
            }

            if (DateTime.TryParse(text, out DateTime ketQua))
                return ketQua.Date;

            return DateTime.Now;
        }

        private void txtMaPhong_Leave(object sender, EventArgs e)
        {
            LoadThongTinPhongVaDienNuoc();
            TinhTongTienHoaDon();
        }

        private void dtpHoaDon_ValueChanged(object sender, EventArgs e)
        {
            LoadThongTinPhongVaDienNuoc();
            TinhTongTienHoaDon();
        }

        private void LoadThongTinPhongVaDienNuoc()
        {
            string maPhongTro = txtMaPhong.Text.Trim();

            if (string.IsNullOrWhiteSpace(maPhongTro))
                return;

            DateTime thangNam = new DateTime(dtpHoaDon.Value.Year, dtpHoaDon.Value.Month, 1);

            DataTable dt = hoaDonBUS.LayThongTinPhongVaDienNuoc(maPhongTro, thangNam);

            if (dt.Rows.Count == 0)
            {
                txtTienPhong.Text = "0";
                txtTienDien.Text = "0";
                txtTienNuoc.Text = "0";
            }
            else
            {
                DataRow row = dt.Rows[0];

                txtTienPhong.Text = DinhDangTienTuObject(row["GiaThue"]);
                txtTienDien.Text = DinhDangTienTuObject(row["TienDien"]);
                txtTienNuoc.Text = DinhDangTienTuObject(row["TienNuoc"]);
            }

            LoadTienKetThucHopDong(maPhongTro, thangNam);
        }

        private void LoadTienKetThucHopDong(string maPhongTro, DateTime thangNam)
        {
            DataTable dt = hoaDonBUS.LayTienKetThucHopDongTheoPhongThang(maPhongTro, thangNam);

            if (dt.Rows.Count == 0)
            {
                txtTienHoanCoc.Text = "0";
                txtTienBoiThuong.Text = "0";

                if (txtGhiChu.Text.Contains("Kết thúc hợp đồng"))
                    txtGhiChu.Clear();

                return;
            }

            DataRow row = dt.Rows[0];

            decimal tienHoanCoc = 0;
            decimal tienBoiThuongThem = 0;

            if (row["TienHoanCoc"] != DBNull.Value)
                tienHoanCoc = Convert.ToDecimal(row["TienHoanCoc"]);

            if (row["TienBoiThuongThem"] != DBNull.Value)
                tienBoiThuongThem = Convert.ToDecimal(row["TienBoiThuongThem"]);

            string maHopDong = row["MaHopDong"].ToString() ?? "";
            string lyDo = row["LyDoKhauTruCoc"].ToString() ?? "";

            txtTienHoanCoc.Text = tienHoanCoc.ToString("N0");
            txtTienBoiThuong.Text = tienBoiThuongThem.ToString("N0");

            string ghiChuKetThuc =
                "Kết thúc hợp đồng " + maHopDong +
                ". Tiền hoàn cọc: " + tienHoanCoc.ToString("N0") +
                ". Tiền bồi thường thêm: " + tienBoiThuongThem.ToString("N0") + ".";

            if (!string.IsNullOrWhiteSpace(lyDo))
            {
                ghiChuKetThuc += Environment.NewLine +
                                 "Lý do khấu trừ/bồi thường: " + lyDo;
            }

            if (string.IsNullOrWhiteSpace(txtGhiChu.Text))
            {
                txtGhiChu.Text = ghiChuKetThuc;
            }
            else if (!txtGhiChu.Text.Contains("Kết thúc hợp đồng " + maHopDong))
            {
                txtGhiChu.Text += Environment.NewLine + ghiChuKetThuc;
            }
        }

        private void txtTien_TextChanged(object sender, EventArgs e)
        {
            TinhTongTienHoaDon();
        }

        private void TinhTongTienHoaDon()
        {
            decimal tienPhong = ChuyenSangDecimal(txtTienPhong.Text);
            decimal tienDien = ChuyenSangDecimal(txtTienDien.Text);
            decimal tienNuoc = ChuyenSangDecimal(txtTienNuoc.Text);
            decimal tienVeSinh = ChuyenSangDecimal(txtTienVeSinh.Text);
            decimal tienInternet = ChuyenSangDecimal(txtTienInternet.Text);
            decimal tienDVKhac = ChuyenSangDecimal(txtTienDVKhac.Text);
            decimal tienHoanCoc = ChuyenSangDecimal(txtTienHoanCoc.Text);
            decimal tienBoiThuong = ChuyenSangDecimal(txtTienBoiThuong.Text);

            decimal tongTien =
                tienPhong +
                tienDien +
                tienNuoc +
                tienVeSinh +
                tienInternet +
                tienDVKhac +
                tienBoiThuong -
                tienHoanCoc;

            if (tongTien < 0)
                tongTien = 0;

            txtTongTien.Text = tongTien.ToString("N0");
        }

        public void NhanTienKetThucHopDong(
            string maPhongTro,
            decimal tienHoanCoc,
            decimal tienBoiThuongThem,
            string ghiChuKetThucHopDong)
        {
            dangNhanTienKetThucHopDong = true;

            if (!daLoadForm)
            {
                KhoiTaoBanDau();
                TaiDanhSachHoaDon();
                daLoadForm = true;
            }

            txtMaPhong.Text = maPhongTro;
            txtTienHoanCoc.Text = tienHoanCoc.ToString("N0");
            txtTienBoiThuong.Text = tienBoiThuongThem.ToString("N0");

            dtpNgayLap.Value = DateTime.Now;
            dtpHoaDon.Value = DateTime.Now;

            NapComboTrangThaiTheoNghiepVu("");

            if (string.IsNullOrWhiteSpace(txtMaHoaDon.Text))
                TaoMaHoaDonMoiLenForm();

            if (string.IsNullOrWhiteSpace(txtGhiChu.Text))
            {
                txtGhiChu.Text = ghiChuKetThucHopDong;
            }
            else if (!txtGhiChu.Text.Contains(ghiChuKetThucHopDong))
            {
                txtGhiChu.Text += Environment.NewLine + ghiChuKetThucHopDong;
            }

            LoadThongTinPhongVaDienNuoc();
            TinhTongTienHoaDon();

            dangNhanTienKetThucHopDong = false;
        }

        private void LamMoiForm()
        {
            txtMaPhong.Clear();
            txtTienPhong.Clear();
            txtTienDien.Clear();
            txtTienNuoc.Clear();

            txtTienVeSinh.Text = "0";
            txtTienInternet.Text = "0";
            txtTienDVKhac.Text = "0";
            txtTienHoanCoc.Text = "0";
            txtTienBoiThuong.Text = "0";
            txtTongTien.Text = "0";

            txtGhiChu.Clear();
            txtTimKiem.Clear();

            dtpNgayLap.Value = DateTime.Now;
            dtpHoaDon.Value = DateTime.Now;

            NapComboTrangThaiTheoNghiepVu("");

            TaoMaHoaDonMoiLenForm();

            btnCapNhat.Enabled = false;
            btnThanhToan.Enabled = false;
            btnXemChiTiet.Enabled = false;

            txtMaPhong.Focus();
        }

        private decimal ChuyenSangDecimal(string giaTri)
        {
            giaTri = giaTri.Trim();

            if (string.IsNullOrWhiteSpace(giaTri))
                return 0;

            giaTri = giaTri.Replace(" ", "");
            giaTri = giaTri.Replace("VNĐ", "");
            giaTri = giaTri.Replace("VND", "");
            giaTri = giaTri.Replace("₫", "");

            int viTriChamCuoi = giaTri.LastIndexOf('.');
            int viTriPhayCuoi = giaTri.LastIndexOf(',');
            int viTriDauCuoi = Math.Max(viTriChamCuoi, viTriPhayCuoi);

            if (viTriDauCuoi >= 0)
            {
                int soKyTuSauDau = giaTri.Length - viTriDauCuoi - 1;

                if (soKyTuSauDau == 1 || soKyTuSauDau == 2)
                {
                    string phanSauDau = giaTri.Substring(viTriDauCuoi + 1);

                    bool laPhanThapPhan = true;

                    foreach (char c in phanSauDau)
                    {
                        if (!char.IsDigit(c))
                        {
                            laPhanThapPhan = false;
                            break;
                        }
                    }

                    if (laPhanThapPhan)
                    {
                        giaTri = giaTri.Substring(0, viTriDauCuoi);
                    }
                }
            }

            giaTri = giaTri.Replace(".", "");
            giaTri = giaTri.Replace(",", "");

            if (decimal.TryParse(giaTri, out decimal ketQua))
                return ketQua;

            return 0;
        }

        private string DinhDangTien(string giaTri)
        {
            decimal tien = ChuyenSangDecimal(giaTri);
            return tien.ToString("N0");
        }

        private string DinhDangTienTuObject(object giaTri)
        {
            if (giaTri == null || giaTri == DBNull.Value)
                return "0";

            if (giaTri is decimal tienDecimal)
                return tienDecimal.ToString("N0");

            if (giaTri is int tienInt)
                return tienInt.ToString("N0");

            if (giaTri is long tienLong)
                return tienLong.ToString("N0");

            if (giaTri is double tienDouble)
                return Convert.ToDecimal(tienDouble).ToString("N0");

            if (giaTri is float tienFloat)
                return Convert.ToDecimal(tienFloat).ToString("N0");

            decimal tien = ChuyenSangDecimal(giaTri.ToString() ?? "0");
            return tien.ToString("N0");
        }

        private void ChiChoNhapTien_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (
                !char.IsControl(e.KeyChar)
                && !char.IsDigit(e.KeyChar)
                && e.KeyChar != '.'
                && e.KeyChar != ','
            )
            {
                e.Handled = true;
            }
        }
    }
}
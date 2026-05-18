#pragma warning disable
using ClosedXML.Excel;
using QuanLyNhaTro.BUS;
using QuanLyNhaTro.DTO;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhaTro.GUI
{
    public partial class ucHopDong : UserControl
    {
        private HopDongBUS hopDongBUS = new HopDongBUS();

        private string trangThaiHopDongDangChon = "";

        public event Action<string> YeuCauKetThucHopDong;

        public ucHopDong()
        {
            InitializeComponent();

            txtMaHopDong.ReadOnly = true;
            txtMaHopDong.Enabled = false;

            this.Load -= ucHopDong_Load;
            this.Load += ucHopDong_Load;

            btnThem.Click -= btnThem_Click;
            btnThem.Click += btnThem_Click;

            btnCapNhat.Click -= btnCapNhat_Click;
            btnCapNhat.Click += btnCapNhat_Click;

            btnKetThuc.Click -= btnKetThuc_Click;
            btnKetThuc.Click += btnKetThuc_Click;

            btnHienThi.Click -= btnHienThi_Click;
            btnHienThi.Click += btnHienThi_Click;

            btnInHopDong.Click -= btnInHopDong_Click;
            btnInHopDong.Click += btnInHopDong_Click;

            btnXuatExcel.Click -= btnXuatExcel_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;

            txtTimKiem.TextChanged -= txtTimKiem_TextChanged;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            dgvHopDong.CellClick -= dgvHopDong_CellClick;
            dgvHopDong.CellClick += dgvHopDong_CellClick;

            cboHoTen.SelectedIndexChanged -= cboHoTen_SelectedIndexChanged;
            cboHoTen.SelectedIndexChanged += cboHoTen_SelectedIndexChanged;

            txtTienCoc.KeyPress -= txtTienCoc_KeyPress;
            txtTienCoc.KeyPress += txtTienCoc_KeyPress;

            cboMaPhongTro.SelectedIndexChanged -= cboMaPhongTro_SelectedIndexChanged;
            cboMaPhongTro.SelectedIndexChanged += cboMaPhongTro_SelectedIndexChanged;
        }

        private void ucHopDong_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBoxTrangThai();
            LoadComboBoxPhongTro();
            LoadComboBoxKhachThue();
            DinhDangDateTimePicker();
            DinhDangDataGridView();
            TaiDanhSachHopDong();
            LamMoiForm();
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
                cboTrangThai.Items.Add("Còn hiệu lực");
                cboTrangThai.SelectedItem = "Còn hiệu lực";
                cboTrangThai.Enabled = false;
                return;
            }

            if (trangThaiHienTai == "Còn hiệu lực")
            {
                cboTrangThai.Items.Add("Còn hiệu lực");
                cboTrangThai.Items.Add("Đã hủy");

                cboTrangThai.SelectedItem = "Còn hiệu lực";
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

            bool laHopDongConHieuLuc = trangThai == "Còn hiệu lực";

            btnCapNhat.Enabled = laHopDongConHieuLuc;
            btnKetThuc.Enabled = laHopDongConHieuLuc;
        }

        private void LoadComboBoxPhongTro()
        {
            DataTable dt = hopDongBUS.LayDanhSachPhongTro();

            cboMaPhongTro.DataSource = null;
            cboMaPhongTro.Items.Clear();

            if (dt.Rows.Count > 0)
            {
                cboMaPhongTro.DataSource = dt;
                cboMaPhongTro.DisplayMember = "MaPhongTro";
                cboMaPhongTro.ValueMember = "MaPhongTro";
                cboMaPhongTro.SelectedIndex = 0;

                LoadComboBoxKhachThueTheoPhong();
            }

            cboMaPhongTro.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadComboBoxKhachThue()
        {
            DataTable dt = hopDongBUS.LayDanhSachKhachThue();

            cboHoTen.DataSource = null;
            cboHoTen.Items.Clear();

            if (dt.Rows.Count > 0)
            {
                cboHoTen.DataSource = dt;
                cboHoTen.DisplayMember = "HoTen";
                cboHoTen.ValueMember = "MaKhachThue";
                cboHoTen.SelectedIndex = 0;
            }

            cboHoTen.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void DinhDangDateTimePicker()
        {
            dtpNgayKy.Format = DateTimePickerFormat.Custom;
            dtpNgayKy.CustomFormat = "dd/MM/yyyy";

            dtpNgayHetHan.Format = DateTimePickerFormat.Custom;
            dtpNgayHetHan.CustomFormat = "dd/MM/yyyy";
        }

        private void DinhDangDataGridView()
        {
            dgvHopDong.AutoGenerateColumns = true;
            dgvHopDong.AllowUserToAddRows = false;
            dgvHopDong.AllowUserToDeleteRows = false;
            dgvHopDong.ReadOnly = true;
            dgvHopDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHopDong.MultiSelect = false;
            dgvHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHopDong.BackgroundColor = Color.White;
        }

        private void TaiDanhSachHopDong()
        {
            dgvHopDong.DataSource = hopDongBUS.LayDanhSachHopDong();
            DoiTenCotDataGridView();
            dgvHopDong.ClearSelection();
        }

        private void DoiTenCotDataGridView()
        {
            if (dgvHopDong.Columns.Count == 0)
                return;

            if (dgvHopDong.Columns.Contains("MaKhachThue"))
                dgvHopDong.Columns["MaKhachThue"].Visible = false;

            if (dgvHopDong.Columns.Contains("NgayKetThucThucTe"))
                dgvHopDong.Columns["NgayKetThucThucTe"].Visible = false;

            if (dgvHopDong.Columns.Contains("TienKhauTruCoc"))
                dgvHopDong.Columns["TienKhauTruCoc"].Visible = false;

            if (dgvHopDong.Columns.Contains("TienCocCanTru"))
                dgvHopDong.Columns["TienCocCanTru"].Visible = false;

            if (dgvHopDong.Columns.Contains("TrangThaiCoc"))
                dgvHopDong.Columns["TrangThaiCoc"].Visible = false;

            if (dgvHopDong.Columns.Contains("LyDoKhauTruCoc"))
                dgvHopDong.Columns["LyDoKhauTruCoc"].Visible = false;

            if (dgvHopDong.Columns.Contains("MaHopDong"))
                dgvHopDong.Columns["MaHopDong"].HeaderText = "Mã Hợp Đồng";

            if (dgvHopDong.Columns.Contains("MaPhongTro"))
                dgvHopDong.Columns["MaPhongTro"].HeaderText = "Mã Phòng";

            if (dgvHopDong.Columns.Contains("TenKhachThue"))
                dgvHopDong.Columns["TenKhachThue"].HeaderText = "Tên Khách";

            if (dgvHopDong.Columns.Contains("TienCoc"))
            {
                dgvHopDong.Columns["TienCoc"].HeaderText = "Tiền Cọc";
                dgvHopDong.Columns["TienCoc"].DefaultCellStyle.Format = "N0";
            }

            if (dgvHopDong.Columns.Contains("NgayKy"))
            {
                dgvHopDong.Columns["NgayKy"].HeaderText = "Ngày Ký";
                dgvHopDong.Columns["NgayKy"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvHopDong.Columns.Contains("NgayHetHan"))
            {
                dgvHopDong.Columns["NgayHetHan"].HeaderText = "Ngày Hết Hạn";
                dgvHopDong.Columns["NgayHetHan"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvHopDong.Columns.Contains("TrangThai"))
                dgvHopDong.Columns["TrangThai"].HeaderText = "Trạng Thái";

            if (dgvHopDong.Columns.Contains("GhiChu"))
                dgvHopDong.Columns["GhiChu"].HeaderText = "Ghi Chú";

            if (dgvHopDong.Columns.Contains("TienBoiThuongThem"))
            {
                dgvHopDong.Columns["TienBoiThuongThem"].HeaderText = "Tiền Bồi Thường";
                dgvHopDong.Columns["TienBoiThuongThem"].DefaultCellStyle.Format = "N0";
            }
        }

        private void TaoMaHopDongMoiLenForm()
        {
            txtMaHopDong.Text = hopDongBUS.TaoMaHopDongMoi();
        }

        private HopDongDTO LayDuLieuTuForm()
        {
            HopDongDTO hopDong = new HopDongDTO();

            hopDong.MaHopDong = txtMaHopDong.Text.Trim();

            hopDong.MaPhongTro = cboMaPhongTro.SelectedValue == null
                ? cboMaPhongTro.Text.Trim()
                : cboMaPhongTro.SelectedValue.ToString() ?? "";

            hopDong.MaKhachThue = cboHoTen.SelectedValue == null
                ? ""
                : cboHoTen.SelectedValue.ToString() ?? "";

            hopDong.TenKhachThue = cboHoTen.Text.Trim();

            hopDong.TienCoc = ChuyenSangDecimal(txtTienCoc.Text);
            hopDong.NgayKy = dtpNgayKy.Value.Date;
            hopDong.NgayHetHan = dtpNgayHetHan.Value.Date;
            hopDong.TrangThai = cboTrangThai.Text.Trim();
            hopDong.GhiChu = txtGhiChu.Text.Trim();

            return hopDong;
        }

        private decimal ChuyenSangDecimal(string giaTri)
        {
            giaTri = giaTri.Trim();

            if (string.IsNullOrWhiteSpace(giaTri))
                return -1;

            giaTri = giaTri.Replace(".", "");
            giaTri = giaTri.Replace(",", "");

            if (decimal.TryParse(giaTri, out decimal ketQua))
                return ketQua;

            return -1;
        }

        private string DinhDangTien(string giaTri)
        {
            giaTri = giaTri.Replace(".", "");
            giaTri = giaTri.Replace(",", "");

            if (decimal.TryParse(giaTri, out decimal ketQua))
                return ketQua.ToString("N0");

            return giaTri;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            HopDongDTO hopDong = LayDuLieuTuForm();

            bool ketQua = hopDongBUS.ThemHopDong(
                hopDong,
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
                TaiDanhSachHopDong();
                LamMoiForm();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(trangThaiHopDongDangChon))
            {
                MessageBox.Show(
                    "Vui lòng chọn hợp đồng cần cập nhật.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (trangThaiHopDongDangChon != "Còn hiệu lực")
            {
                MessageBox.Show(
                    "Chỉ hợp đồng còn hiệu lực mới được cập nhật.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            HopDongDTO hopDong = LayDuLieuTuForm();

            bool ketQua = hopDongBUS.CapNhatHopDong(
                hopDong,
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
                TaiDanhSachHopDong();
                LamMoiForm();
            }
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            string maHopDong = txtMaHopDong.Text.Trim();

            if (string.IsNullOrWhiteSpace(maHopDong))
            {
                MessageBox.Show(
                    "Vui lòng chọn hợp đồng cần kết thúc.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (trangThaiHopDongDangChon != "Còn hiệu lực")
            {
                MessageBox.Show(
                    "Chỉ hợp đồng còn hiệu lực mới được kết thúc.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            YeuCauKetThucHopDong?.Invoke(maHopDong);
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            LoadComboBoxPhongTro();
            LoadComboBoxKhachThue();
            TaiDanhSachHopDong();
            LamMoiForm();
        }

        private void btnInHopDong_Click(object sender, EventArgs e)
        {
            string maHopDong = txtMaHopDong.Text.Trim();

            if (string.IsNullOrWhiteSpace(maHopDong))
            {
                MessageBox.Show(
                    "Vui lòng chọn hợp đồng cần in.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DataTable dt = hopDongBUS.LayThongTinInHopDong(maHopDong);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không tìm thấy thông tin hợp đồng để in.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Lưu hợp đồng thuê phòng trọ";
                saveFileDialog.Filter = "PDF file (*.pdf)|*.pdf";
                saveFileDialog.FileName = "HopDong_" + maHopDong + ".pdf";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    HopDongPdfService.TaoFileHopDongPdf(
                        dt.Rows[0],
                        saveFileDialog.FileName
                    );

                    MessageBox.Show(
                        "Xuất hợp đồng PDF thành công.",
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
                        "Lỗi khi xuất hợp đồng PDF: " + ex.Message,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu hợp đồng để xuất Excel.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Lưu danh sách hợp đồng";
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "DanhSachHopDong_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    XuatDanhSachHopDongRaExcel(saveFileDialog.FileName);

                    MessageBox.Show(
                        "Xuất danh sách hợp đồng ra Excel thành công.",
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

        private void XuatDanhSachHopDongRaExcel(string filePath)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet worksheet = workbook.Worksheets.Add("Danh sách hợp đồng");

                var cotHienThi = dgvHopDong.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .OrderBy(c => c.DisplayIndex)
                    .ToList();

                int tongCot = cotHienThi.Count;

                if (tongCot == 0)
                    return;

                worksheet.Cell(1, 1).Value = "DANH SÁCH HỢP ĐỒNG CHO THUÊ";
                worksheet.Range(1, 1, 1, tongCot).Merge();

                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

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

                foreach (DataGridViewRow row in dgvHopDong.Rows)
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
                        else if (col.Name == "TienCoc" || col.Name == "TienBoiThuongThem")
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
                        else if (col.Name == "NgayKy" || col.Name == "NgayHetHan")
                        {
                            if (DateTime.TryParse(value.ToString(), out DateTime ngay))
                            {
                                cell.Value = ngay;
                                cell.Style.DateFormat.Format = "dd/MM/yyyy";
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

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            dgvHopDong.DataSource = hopDongBUS.TimKiemHopDong(txtTimKiem.Text);
            DoiTenCotDataGridView();
        }

        private void dgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvHopDong.Rows[e.RowIndex];

            txtMaHopDong.Text = LayGiaTriO(row, "MaHopDong");

            string maPhongTro = LayGiaTriO(row, "MaPhongTro");
            if (!string.IsNullOrWhiteSpace(maPhongTro))
                cboMaPhongTro.SelectedValue = maPhongTro;

            string maKhachThue = LayGiaTriO(row, "MaKhachThue");
            if (!string.IsNullOrWhiteSpace(maKhachThue))
                cboHoTen.SelectedValue = maKhachThue;

            txtTienCoc.Text = DinhDangTien(LayGiaTriO(row, "TienCoc"));

            if (DateTime.TryParse(LayGiaTriO(row, "NgayKy"), out DateTime ngayKy))
                dtpNgayKy.Value = ngayKy;

            if (DateTime.TryParse(LayGiaTriO(row, "NgayHetHan"), out DateTime ngayHetHan))
                dtpNgayHetHan.Value = ngayHetHan;

            trangThaiHopDongDangChon = LayGiaTriO(row, "TrangThai");

            NapComboTrangThaiTheoNghiepVu(trangThaiHopDongDangChon);
            DieuKhienNutTheoTrangThai(trangThaiHopDongDangChon);

            cboTrangThai.Text = trangThaiHopDongDangChon;
            txtGhiChu.Text = LayGiaTriO(row, "GhiChu");
        }

        private string LayGiaTriO(DataGridViewRow row, string tenCot)
        {
            if (row.DataGridView == null)
                return "";

            if (!row.DataGridView.Columns.Contains(tenCot))
                return "";

            return row.Cells[tenCot].Value?.ToString() ?? "";
        }

        private void LamMoiForm()
        {
            txtTienCoc.Clear();
            txtGhiChu.Clear();
            txtTimKiem.Clear();

            dtpNgayKy.Value = DateTime.Now;
            dtpNgayHetHan.Value = DateTime.Now.AddMonths(12);

            if (cboMaPhongTro.Items.Count > 0 || cboMaPhongTro.DataSource != null)
                cboMaPhongTro.SelectedIndex = 0;

            if (cboHoTen.Items.Count > 0 || cboHoTen.DataSource != null)
                cboHoTen.SelectedIndex = 0;

            trangThaiHopDongDangChon = "";

            NapComboTrangThaiTheoNghiepVu("");

            btnCapNhat.Enabled = false;
            btnKetThuc.Enabled = false;

            TaoMaHopDongMoiLenForm();
            TaoGhiChuDaiDienMacDinh();

            txtTienCoc.Focus();
            txtTimKiem.Clear();
        }

        private void cboHoTen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(txtGhiChu.Text)
                || txtGhiChu.Text.StartsWith("Đại diện ký hợp đồng:")
            )
            {
                TaoGhiChuDaiDienMacDinh();
            }
        }

        private void TaoGhiChuDaiDienMacDinh()
        {
            string tenKhach = cboHoTen.Text.Trim();

            if (!string.IsNullOrWhiteSpace(tenKhach))
            {
                txtGhiChu.Text = "Đại diện ký hợp đồng: " + tenKhach;
            }
        }

        private void txtTienCoc_KeyPress(object sender, KeyPressEventArgs e)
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

        private void cboMaPhongTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadComboBoxKhachThueTheoPhong();
        }

        private void LoadComboBoxKhachThueTheoPhong()
        {
            string maPhongTro = cboMaPhongTro.SelectedValue == null
                ? cboMaPhongTro.Text.Trim()
                : cboMaPhongTro.SelectedValue.ToString() ?? "";

            DataTable dt = hopDongBUS.LayDanhSachKhachThueTheoPhong(maPhongTro);

            cboHoTen.DataSource = null;
            cboHoTen.Items.Clear();

            if (dt.Rows.Count > 0)
            {
                cboHoTen.DataSource = dt;
                cboHoTen.DisplayMember = "HoTen";
                cboHoTen.ValueMember = "MaKhachThue";
                cboHoTen.SelectedIndex = 0;
            }

            cboHoTen.DropDownStyle = ComboBoxStyle.DropDownList;

            TaoGhiChuDaiDienMacDinh();
        }
    }
}
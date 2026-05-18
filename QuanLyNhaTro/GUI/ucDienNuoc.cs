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
    public partial class ucDienNuoc : UserControl
    {
        private DienNuocBUS dienNuocBUS = new DienNuocBUS();
        private string maDienNuocDangChon = "";
        private bool dangDoDuLieuTuBang = false;

        public ucDienNuoc()
        {
            InitializeComponent();

            this.Load -= ucDienNuoc_Load;
            this.Load += ucDienNuoc_Load;

            btnThem.Click -= btnThem_Click;
            btnThem.Click += btnThem_Click;

            btnCapNhat.Click -= btnCapNhat_Click;
            btnCapNhat.Click += btnCapNhat_Click;

            btnXoa.Click -= btnXoa_Click;
            btnXoa.Click += btnXoa_Click;

            btnHienThi.Click -= btnHienThi_Click;
            btnHienThi.Click += btnHienThi_Click;

            btnXuatExcel.Click -= btnXuatExcel_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;

            txtTimKiem.TextChanged -= txtTimKiemDienNuoc_TextChanged;
            txtTimKiem.TextChanged += txtTimKiemDienNuoc_TextChanged;

            dgvDien.CellClick -= dgvDien_CellClick;
            dgvDien.CellClick += dgvDien_CellClick;

            dgvNuoc.CellClick -= dgvNuoc_CellClick;
            dgvNuoc.CellClick += dgvNuoc_CellClick;

            cboMaPhongTro.SelectedIndexChanged -= cboMaPhongTro_SelectedIndexChanged;
            cboMaPhongTro.SelectedIndexChanged += cboMaPhongTro_SelectedIndexChanged;

            dtpThangTieuThu.ValueChanged -= dtpThangTieuThu_ValueChanged;
            dtpThangTieuThu.ValueChanged += dtpThangTieuThu_ValueChanged;

            GanSuKienTinhTien();
            GanSuKienNhapSo();
        }

        private void ucDienNuoc_Load(object sender, EventArgs e)
        {
            KhoiTaoDateTimePicker();
            LoadComboBoxMaPhongTro();
            DinhDangDataGridView();
            ThietLapTextBoxTuTinh();
            TaiDanhSachDienNuoc();
            LamMoiForm();
        }

        private void KhoiTaoDateTimePicker()
        {
            dtpThangTieuThu.Format = DateTimePickerFormat.Custom;
            dtpThangTieuThu.CustomFormat = "MM/yyyy";
            dtpThangTieuThu.ShowUpDown = true;
            dtpThangTieuThu.Value = DateTime.Now;
        }

        private void LoadComboBoxMaPhongTro()
        {
            DataTable dt = dienNuocBUS.LayDanhSachMaPhongTro();

            cboMaPhongTro.DataSource = null;
            cboMaPhongTro.Items.Clear();

            if (dt.Rows.Count > 0)
            {
                cboMaPhongTro.DataSource = dt;
                cboMaPhongTro.DisplayMember = "MaPhongTro";
                cboMaPhongTro.ValueMember = "MaPhongTro";
                cboMaPhongTro.SelectedIndex = 0;
            }

            cboMaPhongTro.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void ThietLapTextBoxTuTinh()
        {
            txtTieuThuDien.ReadOnly = true;
            txtThanhTienDien.ReadOnly = true;
            txtTieuThuNuoc.ReadOnly = true;
            txtThanhTienNuoc.ReadOnly = true;

            txtTieuThuDien.BackColor = Color.WhiteSmoke;
            txtThanhTienDien.BackColor = Color.WhiteSmoke;
            txtTieuThuNuoc.BackColor = Color.WhiteSmoke;
            txtThanhTienNuoc.BackColor = Color.WhiteSmoke;
        }

        private void DinhDangDataGridView()
        {
            DinhDangMotDataGridView(dgvDien);
            DinhDangMotDataGridView(dgvNuoc);
        }

        private void DinhDangMotDataGridView(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowHeadersVisible = true;
        }

        private void TaiDanhSachDienNuoc()
        {
            dgvDien.DataSource = dienNuocBUS.LayBangDien();
            dgvNuoc.DataSource = dienNuocBUS.LayBangNuoc();

            DoiTenCotDataGridViewDien();
            DoiTenCotDataGridViewNuoc();

            dgvDien.ClearSelection();
            dgvNuoc.ClearSelection();

            maDienNuocDangChon = "";
        }

        private void DoiTenCotDataGridViewDien()
        {
            if (dgvDien.Columns.Count == 0)
                return;

            AnCot(dgvDien, "MaDienNuoc");
            AnCot(dgvDien, "ThangNam");

            HienCot(dgvDien, "MaPhongTro", "Mã phòng", 14);
            HienCot(dgvDien, "ThangNamText", "Tháng", 12);
            HienCot(dgvDien, "SoDienCu", "Chỉ số cũ", 14);
            HienCot(dgvDien, "SoDienMoi", "Chỉ số mới", 14);
            HienCot(dgvDien, "DonGiaDien", "Đơn giá", 14);
            HienCot(dgvDien, "TieuThuDien", "Sử dụng", 14);
            HienCot(dgvDien, "TienDien", "Tiền điện", 18);

            AnCot(dgvDien, "SoNuocCu");
            AnCot(dgvDien, "SoNuocMoi");
            AnCot(dgvDien, "DonGiaNuoc");
            AnCot(dgvDien, "TieuThuNuoc");
            AnCot(dgvDien, "TienNuoc");

            DinhDangCotTien(dgvDien, "DonGiaDien");
            DinhDangCotTien(dgvDien, "TienDien");
        }

        private void DoiTenCotDataGridViewNuoc()
        {
            if (dgvNuoc.Columns.Count == 0)
                return;

            AnCot(dgvNuoc, "MaDienNuoc");
            AnCot(dgvNuoc, "ThangNam");

            HienCot(dgvNuoc, "MaPhongTro", "Mã phòng", 14);
            HienCot(dgvNuoc, "ThangNamText", "Tháng", 12);
            HienCot(dgvNuoc, "SoNuocCu", "Chỉ số cũ", 14);
            HienCot(dgvNuoc, "SoNuocMoi", "Chỉ số mới", 14);
            HienCot(dgvNuoc, "DonGiaNuoc", "Đơn giá", 14);
            HienCot(dgvNuoc, "TieuThuNuoc", "Sử dụng", 14);
            HienCot(dgvNuoc, "TienNuoc", "Tiền nước", 18);

            AnCot(dgvNuoc, "SoDienCu");
            AnCot(dgvNuoc, "SoDienMoi");
            AnCot(dgvNuoc, "DonGiaDien");
            AnCot(dgvNuoc, "TieuThuDien");
            AnCot(dgvNuoc, "TienDien");

            DinhDangCotTien(dgvNuoc, "DonGiaNuoc");
            DinhDangCotTien(dgvNuoc, "TienNuoc");
        }

        private void AnCot(DataGridView dgv, string tenCot)
        {
            if (dgv.Columns.Contains(tenCot))
                dgv.Columns[tenCot].Visible = false;
        }

        private void HienCot(DataGridView dgv, string tenCot, string tieuDe, float fillWeight)
        {
            if (!dgv.Columns.Contains(tenCot))
                return;

            dgv.Columns[tenCot].Visible = true;
            dgv.Columns[tenCot].HeaderText = tieuDe;
            dgv.Columns[tenCot].FillWeight = fillWeight;
        }

        private void DinhDangCotTien(DataGridView dgv, string tenCot)
        {
            if (dgv.Columns.Contains(tenCot))
                dgv.Columns[tenCot].DefaultCellStyle.Format = "N0";
        }

        private DienNuocDTO LayDuLieuTuForm()
        {
            DienNuocDTO dienNuoc = new DienNuocDTO();

            dienNuoc.MaDienNuoc = string.IsNullOrWhiteSpace(maDienNuocDangChon)
                ? dienNuocBUS.TaoMaDienNuocMoi()
                : maDienNuocDangChon;

            dienNuoc.MaPhongTro = cboMaPhongTro.SelectedValue == null
                ? cboMaPhongTro.Text.Trim()
                : cboMaPhongTro.SelectedValue.ToString() ?? "";

            dienNuoc.ThangNam = new DateTime(
                dtpThangTieuThu.Value.Year,
                dtpThangTieuThu.Value.Month,
                1
            );

            dienNuoc.SoDienCu = ChuyenSangInt(txtChiSoCuDien.Text);
            dienNuoc.SoDienMoi = ChuyenSangInt(txtChiSoMoiDien.Text);
            dienNuoc.DonGiaDien = ChuyenSangDecimal(txtDonGiaDien.Text);

            dienNuoc.SoNuocCu = ChuyenSangInt(txtChiSoCuNuoc.Text);
            dienNuoc.SoNuocMoi = ChuyenSangInt(txtChiSoMoiNuoc.Text);
            dienNuoc.DonGiaNuoc = ChuyenSangDecimal(txtDonGiaNuoc.Text);

            return dienNuoc;
        }

        private int ChuyenSangInt(string giaTri)
        {
            giaTri = giaTri.Trim();

            if (string.IsNullOrWhiteSpace(giaTri))
                return -1;

            giaTri = giaTri.Replace(".", "");
            giaTri = giaTri.Replace(",", "");

            if (int.TryParse(giaTri, out int ketQua))
                return ketQua;

            return -1;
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

        private void btnThem_Click(object sender, EventArgs e)
        {
            maDienNuocDangChon = "";

            DienNuocDTO dienNuoc = LayDuLieuTuForm();

            bool ketQua = dienNuocBUS.ThemDienNuoc(
                dienNuoc,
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
                TaiDanhSachDienNuoc();
                LamMoiForm();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maDienNuocDangChon))
            {
                MessageBox.Show(
                    "Vui lòng chọn bản ghi điện nước cần cập nhật.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DienNuocDTO dienNuoc = LayDuLieuTuForm();

            bool ketQua = dienNuocBUS.CapNhatDienNuoc(
                dienNuoc,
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
                TaiDanhSachDienNuoc();
                LamMoiForm();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maDienNuocDangChon))
            {
                MessageBox.Show(
                    "Vui lòng chọn bản ghi điện nước cần xóa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa bản ghi điện nước này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            bool ketQua = dienNuocBUS.XoaDienNuoc(
                maDienNuocDangChon,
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
                TaiDanhSachDienNuoc();
                LamMoiForm();
            }
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            LoadComboBoxMaPhongTro();
            TaiDanhSachDienNuoc();
            LamMoiForm();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvDien.Rows.Count == 0 && dgvNuoc.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu điện nước để xuất Excel.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Lưu danh sách điện nước";
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "DanhSachDienNuoc_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    XuatDanhSachDienNuocRaExcel(saveFileDialog.FileName);

                    MessageBox.Show(
                        "Xuất danh sách điện nước ra Excel thành công.",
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

        private void XuatDanhSachDienNuocRaExcel(string filePath)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                XuatDataGridViewRaSheet(
                    workbook,
                    dgvDien,
                    "Bảng điện",
                    "BẢNG ĐIỆN TIÊU THỤ"
                );

                XuatDataGridViewRaSheet(
                    workbook,
                    dgvNuoc,
                    "Bảng nước",
                    "BẢNG NƯỚC TIÊU THỤ"
                );

                workbook.SaveAs(filePath);
            }
        }

        private void XuatDataGridViewRaSheet(
            XLWorkbook workbook,
            DataGridView dgv,
            string tenSheet,
            string tieuDe)
        {
            IXLWorksheet worksheet = workbook.Worksheets.Add(tenSheet);

            var cotHienThi = dgv.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            int tongCot = cotHienThi.Count;

            if (tongCot == 0)
                return;

            worksheet.Cell(1, 1).Value = tieuDe;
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

            foreach (DataGridViewRow row in dgv.Rows)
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
                    else if (
                        col.Name == "SoDienCu"
                        || col.Name == "SoDienMoi"
                        || col.Name == "TieuThuDien"
                        || col.Name == "SoNuocCu"
                        || col.Name == "SoNuocMoi"
                        || col.Name == "TieuThuNuoc"
                    )
                    {
                        if (int.TryParse(value.ToString(), out int so))
                        {
                            cell.Value = so;
                            cell.Style.NumberFormat.Format = "0";
                        }
                        else
                        {
                            cell.Value = value.ToString();
                        }
                    }
                    else if (
                        col.Name == "DonGiaDien"
                        || col.Name == "TienDien"
                        || col.Name == "DonGiaNuoc"
                        || col.Name == "TienNuoc"
                    )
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
                    else
                    {
                        cell.Value = value.ToString();
                    }

                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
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
        }

        private void txtTimKiemDienNuoc_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text;

            dgvDien.DataSource = dienNuocBUS.TimKiemBangDien(tuKhoa);
            dgvNuoc.DataSource = dienNuocBUS.TimKiemBangNuoc(tuKhoa);

            DoiTenCotDataGridViewDien();
            DoiTenCotDataGridViewNuoc();
        }

        private void dgvDien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDien.Rows[e.RowIndex];

            DoDuLieuLenForm(row);

            ChonDongTuongUng(
                dgvNuoc,
                maDienNuocDangChon
            );
        }

        private void dgvNuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvNuoc.Rows[e.RowIndex];

            DoDuLieuLenForm(row);

            ChonDongTuongUng(
                dgvDien,
                maDienNuocDangChon
            );
        }

        private void DoDuLieuLenForm(DataGridViewRow row)
        {
            dangDoDuLieuTuBang = true;

            try
            {
                maDienNuocDangChon = LayGiaTriO(row, "MaDienNuoc");

                cboMaPhongTro.Text = LayGiaTriO(row, "MaPhongTro");

                if (DateTime.TryParse(LayGiaTriO(row, "ThangNam"), out DateTime thangNam))
                {
                    dtpThangTieuThu.Value = thangNam;
                }

                txtChiSoCuDien.Text = DinhDangSo(LayGiaTriO(row, "SoDienCu"));
                txtChiSoMoiDien.Text = DinhDangSo(LayGiaTriO(row, "SoDienMoi"));
                txtDonGiaDien.Text = DinhDangSo(LayGiaTriO(row, "DonGiaDien"));
                txtTieuThuDien.Text = DinhDangSo(LayGiaTriO(row, "TieuThuDien"));
                txtThanhTienDien.Text = DinhDangSo(LayGiaTriO(row, "TienDien"));

                txtChiSoCuNuoc.Text = DinhDangSo(LayGiaTriO(row, "SoNuocCu"));
                txtChiSoMoiNuoc.Text = DinhDangSo(LayGiaTriO(row, "SoNuocMoi"));
                txtDonGiaNuoc.Text = DinhDangSo(LayGiaTriO(row, "DonGiaNuoc"));
                txtTieuThuNuoc.Text = DinhDangSo(LayGiaTriO(row, "TieuThuNuoc"));
                txtThanhTienNuoc.Text = DinhDangSo(LayGiaTriO(row, "TienNuoc"));
            }
            finally
            {
                dangDoDuLieuTuBang = false;
            }
        }

        private void ChonDongTuongUng(DataGridView dgv, string maDienNuoc)
        {
            if (string.IsNullOrWhiteSpace(maDienNuoc))
                return;

            if (dgv.Rows.Count == 0)
                return;

            if (!dgv.Columns.Contains("MaDienNuoc"))
                return;

            dgv.ClearSelection();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string maTrongBang = row.Cells["MaDienNuoc"].Value?.ToString() ?? "";

                if (maTrongBang == maDienNuoc)
                {
                    row.Selected = true;

                    int chiSoCotHienThi = LayChiSoCotHienThiDauTien(dgv);

                    if (chiSoCotHienThi >= 0)
                        dgv.CurrentCell = row.Cells[chiSoCotHienThi];

                    return;
                }
            }
        }

        private int LayChiSoCotHienThiDauTien(DataGridView dgv)
        {
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (column.Visible)
                    return column.Index;
            }

            return -1;
        }

        private string LayGiaTriO(DataGridViewRow row, string tenCot)
        {
            if (row.DataGridView == null)
                return "";

            if (!row.DataGridView.Columns.Contains(tenCot))
                return "";

            return row.Cells[tenCot].Value?.ToString() ?? "";
        }

        private string DinhDangSo(string giaTri)
        {
            giaTri = giaTri.Replace(".", "");
            giaTri = giaTri.Replace(",", "");

            if (decimal.TryParse(giaTri, out decimal ketQua))
                return ketQua.ToString("N0");

            return giaTri;
        }

        private void LamMoiForm()
        {
            maDienNuocDangChon = "";

            txtChiSoCuDien.Clear();
            txtChiSoMoiDien.Clear();
            txtDonGiaDien.Clear();
            txtTieuThuDien.Clear();
            txtThanhTienDien.Clear();

            txtChiSoCuNuoc.Clear();
            txtChiSoMoiNuoc.Clear();
            txtDonGiaNuoc.Clear();
            txtTieuThuNuoc.Clear();
            txtThanhTienNuoc.Clear();

            txtTimKiem.Clear();

            dtpThangTieuThu.Value = DateTime.Now;

            if (cboMaPhongTro.Items.Count > 0 || cboMaPhongTro.DataSource != null)
                cboMaPhongTro.SelectedIndex = 0;

            GoiYChiSoCuTuThangTruoc();

            txtChiSoCuDien.Focus();
        }

        private void cboMaPhongTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            GoiYChiSoCuTuThangTruoc();
        }

        private void dtpThangTieuThu_ValueChanged(object sender, EventArgs e)
        {
            GoiYChiSoCuTuThangTruoc();
        }

        private void GoiYChiSoCuTuThangTruoc()
        {
            if (dangDoDuLieuTuBang)
                return;

            if (!string.IsNullOrWhiteSpace(maDienNuocDangChon))
                return;

            string maPhongTro = cboMaPhongTro.SelectedValue == null
                ? cboMaPhongTro.Text.Trim()
                : cboMaPhongTro.SelectedValue.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(maPhongTro))
                return;

            DateTime thangNam = new DateTime(
                dtpThangTieuThu.Value.Year,
                dtpThangTieuThu.Value.Month,
                1
            );

            bool coDuLieuThangTruoc = dienNuocBUS.LayChiSoCuTheoThangTruoc(
                maPhongTro,
                thangNam,
                out int soDienCu,
                out int soNuocCu
            );

            if (coDuLieuThangTruoc)
            {
                txtChiSoCuDien.Text = soDienCu.ToString();
                txtChiSoCuNuoc.Text = soNuocCu.ToString();
            }
            else
            {
                txtChiSoCuDien.Clear();
                txtChiSoCuNuoc.Clear();
            }
        }

        private void GanSuKienTinhTien()
        {
            txtChiSoCuDien.TextChanged -= TextBoxChiSo_TextChanged;
            txtChiSoMoiDien.TextChanged -= TextBoxChiSo_TextChanged;
            txtDonGiaDien.TextChanged -= TextBoxChiSo_TextChanged;

            txtChiSoCuNuoc.TextChanged -= TextBoxChiSo_TextChanged;
            txtChiSoMoiNuoc.TextChanged -= TextBoxChiSo_TextChanged;
            txtDonGiaNuoc.TextChanged -= TextBoxChiSo_TextChanged;

            txtChiSoCuDien.TextChanged += TextBoxChiSo_TextChanged;
            txtChiSoMoiDien.TextChanged += TextBoxChiSo_TextChanged;
            txtDonGiaDien.TextChanged += TextBoxChiSo_TextChanged;

            txtChiSoCuNuoc.TextChanged += TextBoxChiSo_TextChanged;
            txtChiSoMoiNuoc.TextChanged += TextBoxChiSo_TextChanged;
            txtDonGiaNuoc.TextChanged += TextBoxChiSo_TextChanged;
        }

        private void TextBoxChiSo_TextChanged(object sender, EventArgs e)
        {
            TinhTienTuDong();
        }

        private void TinhTienTuDong()
        {
            int soDienCu = ChuyenSangInt(txtChiSoCuDien.Text);
            int soDienMoi = ChuyenSangInt(txtChiSoMoiDien.Text);
            decimal donGiaDien = ChuyenSangDecimal(txtDonGiaDien.Text);

            if (soDienCu >= 0 && soDienMoi >= soDienCu && donGiaDien > 0)
            {
                int tieuThuDien = soDienMoi - soDienCu;
                decimal tienDien = tieuThuDien * donGiaDien;

                txtTieuThuDien.Text = tieuThuDien.ToString();
                txtThanhTienDien.Text = tienDien.ToString("N0");
            }
            else
            {
                txtTieuThuDien.Clear();
                txtThanhTienDien.Clear();
            }

            int soNuocCu = ChuyenSangInt(txtChiSoCuNuoc.Text);
            int soNuocMoi = ChuyenSangInt(txtChiSoMoiNuoc.Text);
            decimal donGiaNuoc = ChuyenSangDecimal(txtDonGiaNuoc.Text);

            if (soNuocCu >= 0 && soNuocMoi >= soNuocCu && donGiaNuoc > 0)
            {
                int tieuThuNuoc = soNuocMoi - soNuocCu;
                decimal tienNuoc = tieuThuNuoc * donGiaNuoc;

                txtTieuThuNuoc.Text = tieuThuNuoc.ToString();
                txtThanhTienNuoc.Text = tienNuoc.ToString("N0");
            }
            else
            {
                txtTieuThuNuoc.Clear();
                txtThanhTienNuoc.Clear();
            }
        }

        private void GanSuKienNhapSo()
        {
            txtChiSoCuDien.KeyPress -= ChiNhapSoNguyen_KeyPress;
            txtChiSoMoiDien.KeyPress -= ChiNhapSoNguyen_KeyPress;
            txtChiSoCuNuoc.KeyPress -= ChiNhapSoNguyen_KeyPress;
            txtChiSoMoiNuoc.KeyPress -= ChiNhapSoNguyen_KeyPress;

            txtChiSoCuDien.KeyPress += ChiNhapSoNguyen_KeyPress;
            txtChiSoMoiDien.KeyPress += ChiNhapSoNguyen_KeyPress;
            txtChiSoCuNuoc.KeyPress += ChiNhapSoNguyen_KeyPress;
            txtChiSoMoiNuoc.KeyPress += ChiNhapSoNguyen_KeyPress;

            txtDonGiaDien.KeyPress -= ChiNhapTien_KeyPress;
            txtDonGiaNuoc.KeyPress -= ChiNhapTien_KeyPress;

            txtDonGiaDien.KeyPress += ChiNhapTien_KeyPress;
            txtDonGiaNuoc.KeyPress += ChiNhapTien_KeyPress;
        }

        private void ChiNhapSoNguyen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void ChiNhapTien_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (
                !char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' &&
                e.KeyChar != ','
            )
            {
                e.Handled = true;
            }
        }
    }
}
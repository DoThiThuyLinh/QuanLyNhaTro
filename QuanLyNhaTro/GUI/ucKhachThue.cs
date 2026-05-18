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
    public partial class ucKhachThue : UserControl
    {
        private KhachThueBUS khachThueBUS = new KhachThueBUS();

        public ucKhachThue()
        {
            InitializeComponent();

            txtMaKhachThue.ReadOnly = true;
            txtMaKhachThue.Enabled = false;

            this.Load -= ucKhachThue_Load;
            this.Load += ucKhachThue_Load;

            btnThem.Click -= btnThem_Click;
            btnThem.Click += btnThem_Click;

            btnCapNhat.Click -= btnCapNhat_Click;
            btnCapNhat.Click += btnCapNhat_Click;

            btnHienThi.Click -= btnHienThi_Click;
            btnHienThi.Click += btnHienThi_Click;

            btnXoa.Click -= btnXoa_Click;
            btnXoa.Click += btnXoa_Click;

            btnXuatExcel.Click -= btnXuatExcel_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;

            txtTimKiemKhachThue.TextChanged -= txtTimKiemKhachThue_TextChanged;
            txtTimKiemKhachThue.TextChanged += txtTimKiemKhachThue_TextChanged;

            dgvKhachThue.CellClick -= dgvKhachThue_CellClick;
            dgvKhachThue.CellClick += dgvKhachThue_CellClick;
        }

        private void ucKhachThue_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBoxGioiTinh();
            LoadComboBoxMaPhongTro();
            DinhDangDataGridView();
            TaiDanhSachKhachThue();
            TaoMaKhachThueMoiLenForm();
        }

        private void KhoiTaoComboBoxGioiTinh()
        {
            cboGioiTinh.Items.Clear();

            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.Items.Add("Khác");

            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;

            if (cboGioiTinh.Items.Count > 0)
                cboGioiTinh.SelectedIndex = 0;
        }

        private void LoadComboBoxMaPhongTro()
        {
            DataTable dt = khachThueBUS.LayDanhSachMaPhongTro();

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

        private void DinhDangDataGridView()
        {
            dgvKhachThue.AutoGenerateColumns = true;
            dgvKhachThue.AllowUserToAddRows = false;
            dgvKhachThue.AllowUserToDeleteRows = false;
            dgvKhachThue.ReadOnly = true;
            dgvKhachThue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachThue.MultiSelect = false;
            dgvKhachThue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void TaiDanhSachKhachThue()
        {
            dgvKhachThue.DataSource = khachThueBUS.LayDanhSachKhachThue();
            DoiTenCotDataGridView();
            dgvKhachThue.ClearSelection();
        }

        private void DoiTenCotDataGridView()
        {
            if (dgvKhachThue.Columns.Count == 0)
                return;

            if (dgvKhachThue.Columns.Contains("MaKhachThue"))
                dgvKhachThue.Columns["MaKhachThue"].HeaderText = "Mã khách thuê";

            if (dgvKhachThue.Columns.Contains("MaPhongTro"))
                dgvKhachThue.Columns["MaPhongTro"].HeaderText = "Mã phòng trọ";

            if (dgvKhachThue.Columns.Contains("HoTen"))
                dgvKhachThue.Columns["HoTen"].HeaderText = "Họ tên";

            if (dgvKhachThue.Columns.Contains("SoDienThoai"))
                dgvKhachThue.Columns["SoDienThoai"].HeaderText = "Số điện thoại";

            if (dgvKhachThue.Columns.Contains("CMNDCCCD"))
                dgvKhachThue.Columns["CMNDCCCD"].HeaderText = "CMND/CCCD";

            if (dgvKhachThue.Columns.Contains("NgaySinh"))
            {
                dgvKhachThue.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dgvKhachThue.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvKhachThue.Columns.Contains("GioiTinh"))
                dgvKhachThue.Columns["GioiTinh"].HeaderText = "Giới tính";

            if (dgvKhachThue.Columns.Contains("QueQuan"))
                dgvKhachThue.Columns["QueQuan"].HeaderText = "Quê quán";

            if (dgvKhachThue.Columns.Contains("GhiChu"))
                dgvKhachThue.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void TaoMaKhachThueMoiLenForm()
        {
            txtMaKhachThue.Text = khachThueBUS.TaoMaKhachThueMoi();
        }

        private KhachThueDTO LayDuLieuTuForm()
        {
            KhachThueDTO khachThue = new KhachThueDTO();

            khachThue.MaKhachThue = txtMaKhachThue.Text.Trim();

            khachThue.MaPhongTro = cboMaPhongTro.SelectedValue == null
                ? cboMaPhongTro.Text.Trim()
                : cboMaPhongTro.SelectedValue.ToString() ?? "";

            khachThue.HoTen = txtHoTen.Text.Trim();
            khachThue.SoDienThoai = txtSoDienThoai.Text.Trim();
            khachThue.CMNDCCCD = txtCMNDCCCD.Text.Trim();
            khachThue.NgaySinh = dtpNgaySinh.Value.Date;
            khachThue.GioiTinh = cboGioiTinh.Text.Trim();
            khachThue.QueQuan = txtQueQuan.Text.Trim();
            khachThue.GhiChu = txtGhiChu.Text.Trim();

            return khachThue;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            KhachThueDTO khachThue = LayDuLieuTuForm();

            bool ketQua = khachThueBUS.ThemKhachThue(
                khachThue,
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
                TaiDanhSachKhachThue();
                LamMoiForm();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            KhachThueDTO khachThue = LayDuLieuTuForm();

            bool ketQua = khachThueBUS.CapNhatKhachThue(
                khachThue,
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
                TaiDanhSachKhachThue();
                LamMoiForm();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maKhachThue = txtMaKhachThue.Text.Trim();

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách thuê này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            bool ketQua = khachThueBUS.XoaKhachThue(
                maKhachThue,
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
                TaiDanhSachKhachThue();
                LamMoiForm();
            }
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            LoadComboBoxMaPhongTro();
            TaiDanhSachKhachThue();
            LamMoiForm();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvKhachThue.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu khách thuê để xuất Excel.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Lưu danh sách khách thuê";
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "DanhSachKhachThue_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    XuatDanhSachKhachThueRaExcel(saveFileDialog.FileName);

                    MessageBox.Show(
                        "Xuất danh sách khách thuê ra Excel thành công.",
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

        private void XuatDanhSachKhachThueRaExcel(string filePath)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet worksheet = workbook.Worksheets.Add("Danh sách khách thuê");

                var cotHienThi = dgvKhachThue.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .OrderBy(c => c.DisplayIndex)
                    .ToList();

                int tongCot = cotHienThi.Count;

                if (tongCot == 0)
                    return;

                worksheet.Cell(1, 1).Value = "DANH SÁCH KHÁCH THUÊ";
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

                foreach (DataGridViewRow row in dgvKhachThue.Rows)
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
                        else if (col.Name == "NgaySinh")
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

                        if (
                            col.Name == "HoTen"
                            || col.Name == "QueQuan"
                            || col.Name == "GhiChu"
                        )
                        {
                            cell.Style.Alignment.WrapText = true;
                        }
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

        private void txtTimKiemKhachThue_TextChanged(object sender, EventArgs e)
        {
            dgvKhachThue.DataSource = khachThueBUS.TimKiemKhachThue(txtTimKiemKhachThue.Text);
            DoiTenCotDataGridView();
        }

        private void dgvKhachThue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvKhachThue.Rows[e.RowIndex];

            txtMaKhachThue.Text = LayGiaTriO(row, "MaKhachThue");
            cboMaPhongTro.Text = LayGiaTriO(row, "MaPhongTro");
            txtHoTen.Text = LayGiaTriO(row, "HoTen");
            txtSoDienThoai.Text = LayGiaTriO(row, "SoDienThoai");
            txtCMNDCCCD.Text = LayGiaTriO(row, "CMNDCCCD");

            if (DateTime.TryParse(LayGiaTriO(row, "NgaySinh"), out DateTime ngaySinh))
            {
                dtpNgaySinh.Value = ngaySinh;
            }

            cboGioiTinh.Text = LayGiaTriO(row, "GioiTinh");
            txtQueQuan.Text = LayGiaTriO(row, "QueQuan");

            if (dgvKhachThue.Columns.Contains("GhiChu"))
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
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtCMNDCCCD.Clear();
            txtQueQuan.Clear();
            txtGhiChu.Clear();
            txtTimKiemKhachThue.Clear();

            dtpNgaySinh.Value = DateTime.Now.AddYears(-18);

            if (cboGioiTinh.Items.Count > 0)
                cboGioiTinh.SelectedIndex = 0;

            if (cboMaPhongTro.Items.Count > 0 || cboMaPhongTro.DataSource != null)
                cboMaPhongTro.SelectedIndex = 0;

            TaoMaKhachThueMoiLenForm();

            txtHoTen.Focus();
        }
    }
}
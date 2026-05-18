#pragma warning disable
using ClosedXML.Excel;
using QuanLyNhaTro.BUS;
using QuanLyNhaTro.DTO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhaTro.GUI
{
    public partial class ucPhongTro : UserControl
    {
        private PhongTroBUS phongTroBUS = new PhongTroBUS();

        public ucPhongTro()
        {
            InitializeComponent();

            txtThanhVien.ReadOnly = true;
            txtThanhVien.Enabled = false;

            txtMaPhong.ReadOnly = true;
            txtMaPhong.Enabled = false;

            this.Load -= ucPhongTro_Load;
            this.Load += ucPhongTro_Load;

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

            txtTimKiem.TextChanged -= txtTimKiem_TextChanged;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            dgvPhongTro.CellClick -= dgvPhongTro_CellClick;
            dgvPhongTro.CellClick += dgvPhongTro_CellClick;
        }

        private void ucPhongTro_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBoxTrangThai();
            DinhDangDataGridView();
            TaiDanhSachPhongTro();
            TaoMaPhongTroMoiLenForm();
        }

        private void KhoiTaoComboBoxTrangThai()
        {
            cboTrangThai.Items.Clear();

            List<string> danhSachTrangThai = phongTroBUS.LayDanhSachTrangThaiPhong();

            foreach (string trangThai in danhSachTrangThai)
            {
                cboTrangThai.Items.Add(trangThai);
            }

            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;
        }

        private void DinhDangDataGridView()
        {
            dgvPhongTro.AutoGenerateColumns = true;
            dgvPhongTro.AllowUserToAddRows = false;
            dgvPhongTro.AllowUserToDeleteRows = false;
            dgvPhongTro.ReadOnly = true;
            dgvPhongTro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhongTro.MultiSelect = false;
            dgvPhongTro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void TaiDanhSachPhongTro()
        {
            dgvPhongTro.DataSource = phongTroBUS.LayDanhSachPhongTro();
            DoiTenCotDataGridView();
            dgvPhongTro.ClearSelection();
        }

        private void DoiTenCotDataGridView()
        {
            if (dgvPhongTro.Columns.Count == 0)
                return;

            if (dgvPhongTro.Columns.Contains("MaPhongTro"))
                dgvPhongTro.Columns["MaPhongTro"].HeaderText = "Mã phòng trọ";

            if (dgvPhongTro.Columns.Contains("Tang"))
                dgvPhongTro.Columns["Tang"].HeaderText = "Tầng";

            if (dgvPhongTro.Columns.Contains("SoPhong"))
                dgvPhongTro.Columns["SoPhong"].HeaderText = "Số phòng";

            if (dgvPhongTro.Columns.Contains("GiaThue"))
            {
                dgvPhongTro.Columns["GiaThue"].HeaderText = "Giá thuê";
                dgvPhongTro.Columns["GiaThue"].DefaultCellStyle.Format = "N0";
            }

            if (dgvPhongTro.Columns.Contains("TrangThaiPhong"))
                dgvPhongTro.Columns["TrangThaiPhong"].HeaderText = "Trạng thái phòng";

            if (dgvPhongTro.Columns.Contains("SoNguoiToiDa"))
                dgvPhongTro.Columns["SoNguoiToiDa"].HeaderText = "Số người tối đa";

            if (dgvPhongTro.Columns.Contains("TenThanhVienPhong"))
                dgvPhongTro.Columns["TenThanhVienPhong"].HeaderText = "Tên thành viên phòng";

            if (dgvPhongTro.Columns.Contains("MoTa"))
                dgvPhongTro.Columns["MoTa"].HeaderText = "Mô tả";

            if (dgvPhongTro.Columns.Contains("NgayTao"))
            {
                dgvPhongTro.Columns["NgayTao"].HeaderText = "Ngày tạo";
                dgvPhongTro.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        private void TaoMaPhongTroMoiLenForm()
        {
            txtMaPhong.Text = phongTroBUS.TaoMaPhongTroMoi();
        }

        private PhongTroDTO LayDuLieuTuForm()
        {
            PhongTroDTO phong = new PhongTroDTO();

            phong.MaPhongTro = txtMaPhong.Text.Trim();
            phong.Tang = ChuyenSangInt(txtTang.Text);
            phong.SoPhong = ChuyenSangInt(txtSoPhong.Text);
            phong.GiaThue = ChuyenSangDecimal(txtGiaThue.Text);
            phong.TrangThaiPhong = cboTrangThai.Text.Trim();
            phong.SoNguoiToiDa = ChuyenSangInt(txtSoNguoiToiDa.Text);
            phong.MoTa = txtMoTa.Text.Trim();

            return phong;
        }

        private int ChuyenSangInt(string giaTri)
        {
            giaTri = giaTri.Trim();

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

        private string DinhDangTien(string giaTri)
        {
            if (decimal.TryParse(giaTri, out decimal ketQua))
                return ketQua.ToString("N0");

            return giaTri;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            PhongTroDTO phong = LayDuLieuTuForm();

            bool ketQua = phongTroBUS.ThemPhongTro( phong,out string thongBao);

            MessageBox.Show(
                thongBao,
                "Thông báo",
                MessageBoxButtons.OK,
                ketQua ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );

            if (ketQua)
            {
                TaiDanhSachPhongTro();
                LamMoiForm();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            PhongTroDTO phong = LayDuLieuTuForm();

            bool ketQua = phongTroBUS.CapNhatPhongTro(
                phong,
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
                TaiDanhSachPhongTro();
                LamMoiForm();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maPhongTro = txtMaPhong.Text.Trim();

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phòng trọ này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            bool ketQua = phongTroBUS.XoaPhongTro(
                maPhongTro,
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
                TaiDanhSachPhongTro();
                LamMoiForm();
            }
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            TaiDanhSachPhongTro();
            LamMoiForm();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvPhongTro.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu phòng trọ để xuất Excel.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Lưu danh sách phòng trọ";
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "DanhSachPhongTro_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    XuatDanhSachPhongTroRaExcel(saveFileDialog.FileName);

                    MessageBox.Show(
                        "Xuất danh sách phòng trọ ra Excel thành công.",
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

        private void XuatDanhSachPhongTroRaExcel(string filePath)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet worksheet = workbook.Worksheets.Add("Danh sách phòng");

                var cotHienThi = dgvPhongTro.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .OrderBy(c => c.DisplayIndex)
                    .ToList();

                int tongCot = cotHienThi.Count;

                if (tongCot == 0)
                    return;

                worksheet.Cell(1, 1).Value = "DANH SÁCH PHÒNG TRỌ";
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

                foreach (DataGridViewRow row in dgvPhongTro.Rows)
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
                            col.Name == "Tang"
                            || col.Name == "SoPhong"
                            || col.Name == "SoNguoiToiDa"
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
                        else if (col.Name == "GiaThue")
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
                        else if (col.Name == "NgayTao")
                        {
                            if (DateTime.TryParse(value.ToString(), out DateTime ngay))
                            {
                                cell.Value = ngay;
                                cell.Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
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

                        if (col.Name == "MoTa" || col.Name == "TenThanhVienPhong")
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

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            dgvPhongTro.DataSource = phongTroBUS.TimKiemPhongTro(txtTimKiem.Text);
            DoiTenCotDataGridView();
        }

        private void dgvPhongTro_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPhongTro.Rows[e.RowIndex];

            txtMaPhong.Text = LayGiaTriO(row, "MaPhongTro");
            txtTang.Text = LayGiaTriO(row, "Tang");
            txtSoPhong.Text = LayGiaTriO(row, "SoPhong");
            txtGiaThue.Text = DinhDangTien(LayGiaTriO(row, "GiaThue"));
            cboTrangThai.Text = LayGiaTriO(row, "TrangThaiPhong");
            txtSoNguoiToiDa.Text = LayGiaTriO(row, "SoNguoiToiDa");

            if (dgvPhongTro.Columns.Contains("TenThanhVienPhong"))
                txtThanhVien.Text = LayGiaTriO(row, "TenThanhVienPhong");

            txtMoTa.Text = LayGiaTriO(row, "MoTa");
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
            txtTang.Clear();
            txtSoPhong.Clear();
            txtGiaThue.Clear();
            txtSoNguoiToiDa.Clear();
            txtThanhVien.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedItem = "Trống";

            TaoMaPhongTroMoiLenForm();

            txtTang.Focus();
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {

        }
    }
}
#pragma warning disable
using QuanLyNhaTro.BUS;
using QuanLyNhaTro.DTO;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyNhaTro.GUI
{
    public partial class ucKetThucHopDong : UserControl
    {
        private HopDongBUS hopDongBUS = new HopDongBUS();

        public event Action QuayLaiHopDong;

        // MaPhongTro, TienHoanCoc, TienBoiThuongThem, GhiChu
        public event Action<string, decimal, decimal, string> ChuyenTienSangHoaDon;

        private decimal tienCoc = 0;
        private bool dangTinhTienTuDong = false;

        public ucKetThucHopDong()
        {
            InitializeComponent();

            this.Load -= ucKetThucHopDong_Load;
            this.Load += ucKetThucHopDong_Load;

            btnXacNhanKetThuc.Click -= btnXacNhanKetThuc_Click;
            btnXacNhanKetThuc.Click += btnXacNhanKetThuc_Click;

            btnQuayLaiHopDong.Click -= btnQuayLaiHopDong_Click;
            btnQuayLaiHopDong.Click += btnQuayLaiHopDong_Click;

            txtTienKhauTru.TextChanged -= txtTien_TextChanged;
            txtTienKhauTru.TextChanged += txtTien_TextChanged;

            txtTienBoiThuongThem.TextChanged -= txtTien_TextChanged;
            txtTienBoiThuongThem.TextChanged += txtTien_TextChanged;

            txtTienKhauTru.KeyPress -= ChiChoNhapTien_KeyPress;
            txtTienKhauTru.KeyPress += ChiChoNhapTien_KeyPress;

            txtTienBoiThuongThem.KeyPress -= ChiChoNhapTien_KeyPress;
            txtTienBoiThuongThem.KeyPress += ChiChoNhapTien_KeyPress;
        }

        private void ucKetThucHopDong_Load(object sender, EventArgs e)
        {
            KhoiTaoTrangThaiCoc();

            dtpNgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";

            txtTienHoanLai.ReadOnly = true;
            txtTienBoiThuongThem.ReadOnly = true;
        }

        private void KhoiTaoTrangThaiCoc()
        {
            cboTrangThaiCoc.Items.Clear();
            cboTrangThaiCoc.Items.Add("Đã cấn trừ");
            cboTrangThaiCoc.Items.Add("Không hoàn cọc");
            cboTrangThaiCoc.DropDownStyle = ComboBoxStyle.DropDownList;

            if (cboTrangThaiCoc.Items.Count > 0)
                cboTrangThaiCoc.SelectedIndex = 0;
        }

        public void HienThiThongTinKetThuc(string maHopDong)
        {
            if (string.IsNullOrWhiteSpace(maHopDong))
                return;

            DataTable dt = hopDongBUS.LayThongTinKetThucHopDong(maHopDong);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không tìm thấy thông tin hợp đồng.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DataRow row = dt.Rows[0];

            txtMaHopDongKT.Text = row["MaHopDong"].ToString();
            txtMaPhongKT.Text = row["MaPhongTro"].ToString();
            txtTenKhachKT.Text = row["TenKhachThue"].ToString();

            tienCoc = Convert.ToDecimal(row["TienCoc"]);
            txtTienCocKT.Text = tienCoc.ToString("N0");

            if (DateTime.TryParse(row["NgayKy"].ToString(), out DateTime ngayKy))
                txtNgayKyKT.Text = ngayKy.ToString("dd/MM/yyyy");

            if (DateTime.TryParse(row["NgayHetHan"].ToString(), out DateTime ngayHetHan))
                txtNgayHetHanKT.Text = ngayHetHan.ToString("dd/MM/yyyy");

            dtpNgayKetThuc.Value = DateTime.Now;

            txtTienKhauTru.Text = "0";
            txtTienBoiThuongThem.Text = "0";
            txtLyDoKhauTru.Clear();

            TinhTienHoanLai();
        }

        private HopDongDTO LayDuLieuKetThucTuForm()
        {
            decimal tongTienCanTru = ChuyenSangDecimal(txtTienKhauTru.Text);

            decimal tienKhauTruTrongCoc = tongTienCanTru;
            decimal tienBoiThuongThem = 0;
            decimal tienHoanLai = tienCoc - tongTienCanTru;

            if (tongTienCanTru > tienCoc)
            {
                tienKhauTruTrongCoc = tienCoc;
                tienBoiThuongThem = tongTienCanTru - tienCoc;
                tienHoanLai = 0;
            }

            if (tienHoanLai < 0)
                tienHoanLai = 0;

            HopDongDTO hopDong = new HopDongDTO();

            hopDong.MaHopDong = txtMaHopDongKT.Text.Trim();
            hopDong.MaPhongTro = txtMaPhongKT.Text.Trim();
            hopDong.TenKhachThue = txtTenKhachKT.Text.Trim();

            hopDong.TienCoc = tienCoc;
            hopDong.TienKhauTruCoc = tienKhauTruTrongCoc;
            hopDong.TienCocCanTru = tienHoanLai;
            hopDong.TienBoiThuongThem = tienBoiThuongThem;

            hopDong.NgayKetThucThucTe = dtpNgayKetThuc.Value.Date;

            if (DateTime.TryParseExact(
                txtNgayKyKT.Text.Trim(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime ngayKy))
            {
                hopDong.NgayKy = ngayKy.Date;
            }

            if (DateTime.TryParseExact(
                txtNgayHetHanKT.Text.Trim(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime ngayHetHan))
            {
                hopDong.NgayHetHan = ngayHetHan.Date;
            }

            hopDong.TrangThaiCoc = cboTrangThaiCoc.Text.Trim();
            hopDong.LyDoKhauTruCoc = txtLyDoKhauTru.Text.Trim();

            return hopDong;
        }

        private void btnXacNhanKetThuc_Click(object sender, EventArgs e)
        {
            HopDongDTO hopDong = LayDuLieuKetThucTuForm();

            if (string.IsNullOrWhiteSpace(hopDong.MaHopDong))
            {
                MessageBox.Show(
                    "Vui lòng chọn hợp đồng cần kết thúc.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (hopDong.TienKhauTruCoc < 0)
            {
                MessageBox.Show(
                    "Tiền cấn trừ không hợp lệ.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (hopDong.TienBoiThuongThem < 0)
            {
                MessageBox.Show(
                    "Tiền bồi thường thêm không hợp lệ.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn kết thúc hợp đồng này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            bool ketQua = hopDongBUS.KetThucHopDong(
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
                string ghiChuHoaDon =
                    "Kết thúc hợp đồng " + hopDong.MaHopDong +
                    ". Tiền hoàn cọc: " + hopDong.TienCocCanTru.ToString("N0") +
                    ". Tiền bồi thường thêm: " + hopDong.TienBoiThuongThem.ToString("N0") + ".";

                if (!string.IsNullOrWhiteSpace(hopDong.LyDoKhauTruCoc))
                {
                    ghiChuHoaDon += Environment.NewLine +
                                    "Lý do khấu trừ/bồi thường: " +
                                    hopDong.LyDoKhauTruCoc;
                }

                ChuyenTienSangHoaDon?.Invoke(
                    hopDong.MaPhongTro,
                    hopDong.TienCocCanTru,
                    hopDong.TienBoiThuongThem,
                    ghiChuHoaDon
                );

                return;
            }
        }

        private void btnQuayLaiHopDong_Click(object sender, EventArgs e)
        {
            QuayLaiHopDong?.Invoke();
        }

        private void txtTien_TextChanged(object sender, EventArgs e)
        {
            if (dangTinhTienTuDong)
                return;

            TinhTienHoanLai();
        }

        private void TinhTienHoanLai()
        {
            decimal tongTienCanTru = ChuyenSangDecimal(txtTienKhauTru.Text);

            if (tongTienCanTru < 0)
            {
                txtTienHoanLai.Text = "";
                txtTienBoiThuongThem.Text = "";
                return;
            }

            decimal tienHoanLai = tienCoc - tongTienCanTru;
            decimal tienBoiThuongThem = 0;

            if (tienHoanLai < 0)
            {
                tienBoiThuongThem = Math.Abs(tienHoanLai);
                tienHoanLai = 0;
            }

            dangTinhTienTuDong = true;

            txtTienHoanLai.Text = tienHoanLai.ToString("N0");
            txtTienBoiThuongThem.Text = tienBoiThuongThem.ToString("N0");

            dangTinhTienTuDong = false;

            if (tienHoanLai > 0)
                cboTrangThaiCoc.SelectedItem = "Đã cấn trừ";
            else
                cboTrangThaiCoc.SelectedItem = "Không hoàn cọc";
        }

        private decimal ChuyenSangDecimal(string giaTri)
        {
            giaTri = giaTri.Trim();

            if (string.IsNullOrWhiteSpace(giaTri))
                return 0;

            giaTri = giaTri.Replace(".", "");
            giaTri = giaTri.Replace(",", "");

            if (decimal.TryParse(giaTri, out decimal ketQua))
                return ketQua;

            return -1;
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
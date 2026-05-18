#pragma warning disable
using QuanLyNhaTro.BUS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyNhaTro.GUI
{
    public partial class ucThongKeBaoCao : UserControl
    {
        private ThongKeBaoCaoBUS thongKeBUS = new ThongKeBaoCaoBUS();
        private bool daLoadForm = false;

        public ucThongKeBaoCao()
        {
            InitializeComponent();

            this.Load -= ucThongKeBaoCao_Load;
            this.Load += ucThongKeBaoCao_Load;

            cboNamDoanhThu.SelectedIndexChanged -= cboNamDoanhThu_SelectedIndexChanged;
            cboNamDoanhThu.SelectedIndexChanged += cboNamDoanhThu_SelectedIndexChanged;
        }

        private void ucThongKeBaoCao_Load(object sender, EventArgs e)
        {
            if (daLoadForm)
                return;

            KhoiTaoDataGridView();
            KhoiTaoBieuDo();
            LoadComboBoxNam();

            TaiThongKeTongQuan();
            TaiDoanhThuTheoNam();

            daLoadForm = true;
        }

        private void LoadComboBoxNam()
        {
            cboNamDoanhThu.Items.Clear();

            List<int> danhSachNam = thongKeBUS.LayDanhSachNamDoanhThu();

            foreach (int nam in danhSachNam)
            {
                cboNamDoanhThu.Items.Add("Doanh thu năm " + nam);
            }

            if (cboNamDoanhThu.Items.Count > 0)
                cboNamDoanhThu.SelectedIndex = 0;
        }

        private void KhoiTaoDataGridView()
        {
            dgvDoanhThu.AutoGenerateColumns = true;
            dgvDoanhThu.AllowUserToAddRows = false;
            dgvDoanhThu.AllowUserToDeleteRows = false;
            dgvDoanhThu.ReadOnly = true;
            dgvDoanhThu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoanhThu.MultiSelect = false;
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThu.BackgroundColor = Color.White;
            dgvDoanhThu.RowHeadersVisible = false;
        }

        private void KhoiTaoBieuDo()
        {
            KhoiTaoMotBieuDo(
                chartDienNuoc,
                "Doanh Thu Tiền Điện và Tiền Nước"
            );

            KhoiTaoMotBieuDo(
                chartTongDoanhThu,
                "Tổng Doanh Thu Theo Tháng"
            );
        }

        private void KhoiTaoMotBieuDo(Chart chart, string tieuDe)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Legends.Clear();
            chart.Titles.Clear();

            ChartArea chartArea = new ChartArea("ChartAreaMain");

            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LabelStyle.Angle = 0;
            chartArea.AxisX.IsLabelAutoFit = true;
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;

            chartArea.AxisY.LabelStyle.Format = "N0";
            chartArea.AxisY.MajorGrid.LineColor = Color.Gray;

            chart.ChartAreas.Add(chartArea);

            Legend legend = new Legend("LegendMain");
            legend.Docking = Docking.Right;
            chart.Legends.Add(legend);

            Title title = new Title(tieuDe);
            title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chart.Titles.Add(title);

            chart.BackColor = Color.White;
            chart.BorderlineColor = Color.Gray;
            chart.BorderlineDashStyle = ChartDashStyle.Solid;
        }

        private void TaiThongKeTongQuan()
        {
            TaiThongKePhongTro();
            TaiThongKeKhachThue();
            TaiThongKeHopDong();
        }

        private void TaiThongKePhongTro()
        {
            DataTable dt = thongKeBUS.LayThongKePhongTro();

            int phongTrong = 0;
            int phongDangChoThue = 0;
            int tongPhong = 0;

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                phongTrong = ChuyenSangInt(row["SoPhongTrong"]);
                phongDangChoThue = ChuyenSangInt(row["SoPhongDangChoThue"]);
                tongPhong = ChuyenSangInt(row["TongPhong"]);
            }

            lblPhongTrong.Text = "Trống: " + phongTrong + " phòng";
            lblPhongDangChoThue.Text = "Đang cho thuê: " + phongDangChoThue + " phòng";
            lblTongPhong.Text = "Tổng " + tongPhong + " phòng";
        }

        private void TaiThongKeKhachThue()
        {
            DataTable dt = thongKeBUS.LayThongKeKhachThue();

            int khachNam = 0;
            int khachNu = 0;
            int tongKhach = 0;

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                khachNam = ChuyenSangInt(row["SoKhachNam"]);
                khachNu = ChuyenSangInt(row["SoKhachNu"]);
                tongKhach = ChuyenSangInt(row["TongKhach"]);
            }

            lblKhachNam.Text = "Khách nam: " + khachNam + " người";
            lblKhachNu.Text = "Khách nữ: " + khachNu + " người";
            lblTongKhach.Text = "Tổng " + tongKhach + " khách thuê";
        }

        private void TaiThongKeHopDong()
        {
            DataTable dt = thongKeBUS.LayThongKeHopDong();

            int conHieuLuc = 0;
            int hetHan = 0;
            int daKetThuc = 0;
            int daHuy = 0;
            int tongHopDong = 0;

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                conHieuLuc = ChuyenSangInt(row["SoHopDongConHieuLuc"]);
                hetHan = ChuyenSangInt(row["SoHopDongHetHan"]);
                daKetThuc = ChuyenSangInt(row["SoHopDongDaKetThuc"]);
                daHuy = ChuyenSangInt(row["SoHopDongDaHuy"]);
                tongHopDong = ChuyenSangInt(row["TongHopDong"]);
            }

            lblHopDongConHieuLuc.Text = "Còn hiệu lực: " + conHieuLuc;
            lblHopDongHetHan.Text = "Hết hạn: " + hetHan;
            lblHopDongDaKetThuc.Text = "Đã kết thúc: " + daKetThuc;
            lblDaHuy.Text = "Đã hủy: " + daHuy;
            lblTongHopDong.Text = "Tổng " + tongHopDong + " hợp đồng";
        }

        private void TaiDoanhThuTheoNam()
        {
            int nam = LayNamDangChon();

            if (nam <= 0)
                nam = DateTime.Now.Year;

            DataTable dt = thongKeBUS.LayDoanhThuTheoThang(nam);

            dgvDoanhThu.DataSource = dt;

            DoiTenCotDataGridView();
            VeBieuDoDienNuoc(dt);
            VeBieuDoTongDoanhThu(dt);
        }

        private void DoiTenCotDataGridView()
        {
            if (dgvDoanhThu.Columns.Count == 0)
                return;

            if (dgvDoanhThu.Columns.Contains("ThangNam"))
                dgvDoanhThu.Columns["ThangNam"].HeaderText = "Tháng Năm";

            DinhDangCotTien("TongTienPhong", "Tổng Tiền Phòng");
            DinhDangCotTien("TongTienNuoc", "Tổng Tiền Nước");
            DinhDangCotTien("TongTienDien", "Tổng Tiền Điện");
            DinhDangCotTien("TongTienDichVu", "Tổng Tiền Dịch Vụ");
            DinhDangCotTien("TongDoanhThu", "Tổng Doanh Thu");

            dgvDoanhThu.ClearSelection();
        }

        private void DinhDangCotTien(string tenCot, string tieuDe)
        {
            if (!dgvDoanhThu.Columns.Contains(tenCot))
                return;

            dgvDoanhThu.Columns[tenCot].HeaderText = tieuDe;
            dgvDoanhThu.Columns[tenCot].DefaultCellStyle.Format = "N0";
        }

        private void VeBieuDoDienNuoc(DataTable dt)
        {
            chartDienNuoc.Series.Clear();

            Series seriesDien = new Series("Tiền Điện");
            seriesDien.ChartType = SeriesChartType.Column;
            seriesDien.ChartArea = "ChartAreaMain";
            seriesDien.Legend = "LegendMain";
            seriesDien.IsXValueIndexed = true;

            Series seriesNuoc = new Series("Tiền Nước");
            seriesNuoc.ChartType = SeriesChartType.Column;
            seriesNuoc.ChartArea = "ChartAreaMain";
            seriesNuoc.Legend = "LegendMain";
            seriesNuoc.IsXValueIndexed = true;

            foreach (DataRow row in dt.Rows)
            {
                string thangNam = row["ThangNam"].ToString() ?? "";

                decimal tienDien = ChuyenSangDecimal(row["TongTienDien"]);
                decimal tienNuoc = ChuyenSangDecimal(row["TongTienNuoc"]);

                if (tienDien == 0 && tienNuoc == 0)
                    continue;

                int indexDien = seriesDien.Points.AddY(tienDien);
                seriesDien.Points[indexDien].AxisLabel = thangNam;

                if (tienDien > 0)
                    seriesDien.Points[indexDien].Label = tienDien.ToString("N0");

                int indexNuoc = seriesNuoc.Points.AddY(tienNuoc);
                seriesNuoc.Points[indexNuoc].AxisLabel = thangNam;

                if (tienNuoc > 0)
                    seriesNuoc.Points[indexNuoc].Label = tienNuoc.ToString("N0");
            }

            chartDienNuoc.Series.Add(seriesDien);
            chartDienNuoc.Series.Add(seriesNuoc);

            chartDienNuoc.ChartAreas["ChartAreaMain"].AxisX.Interval = 1;
            chartDienNuoc.ChartAreas["ChartAreaMain"].AxisX.LabelStyle.Angle = 0;
            chartDienNuoc.ChartAreas["ChartAreaMain"].AxisX.IsLabelAutoFit = true;
        }

        private void VeBieuDoTongDoanhThu(DataTable dt)
        {
            chartTongDoanhThu.Series.Clear();

            Series seriesTong = new Series("Tổng Doanh Thu");
            seriesTong.ChartType = SeriesChartType.Column;
            seriesTong.ChartArea = "ChartAreaMain";
            seriesTong.Legend = "LegendMain";
            seriesTong.IsXValueIndexed = true;

            foreach (DataRow row in dt.Rows)
            {
                string thangNam = row["ThangNam"].ToString() ?? "";
                decimal tongDoanhThu = ChuyenSangDecimal(row["TongDoanhThu"]);

                if (tongDoanhThu == 0)
                    continue;

                int index = seriesTong.Points.AddY(tongDoanhThu);
                seriesTong.Points[index].AxisLabel = thangNam;
                seriesTong.Points[index].Label = tongDoanhThu.ToString("N0");
            }

            chartTongDoanhThu.Series.Add(seriesTong);

            chartTongDoanhThu.ChartAreas["ChartAreaMain"].AxisX.Interval = 1;
            chartTongDoanhThu.ChartAreas["ChartAreaMain"].AxisX.LabelStyle.Angle = 0;
            chartTongDoanhThu.ChartAreas["ChartAreaMain"].AxisX.IsLabelAutoFit = true;
        }

        private int LayNamDangChon()
        {
            string text = cboNamDoanhThu.Text.Trim();

            Match match = Regex.Match(text, @"\d{4}");

            if (match.Success && int.TryParse(match.Value, out int nam))
                return nam;

            return DateTime.Now.Year;
        }

        private void cboNamDoanhThu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!daLoadForm)
                return;

            TaiDoanhThuTheoNam();
        }

        private int ChuyenSangInt(object giaTri)
        {
            if (giaTri == null || giaTri == DBNull.Value)
                return 0;

            if (int.TryParse(giaTri.ToString(), out int ketQua))
                return ketQua;

            return 0;
        }

        private decimal ChuyenSangDecimal(object giaTri)
        {
            if (giaTri == null || giaTri == DBNull.Value)
                return 0;

            if (decimal.TryParse(giaTri.ToString(), out decimal ketQua))
                return ketQua;

            return 0;
        }
    }
}
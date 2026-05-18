namespace QuanLyNhaTro.GUI
{
    partial class ucThongKeBaoCao
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucThongKeBaoCao));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            tlpMain = new TableLayoutPanel();
            lblTitle = new Label();
            tlpTongQuan = new TableLayoutPanel();
            grbHopDong = new GroupBox();
            tlpHopDong = new TableLayoutPanel();
            lblTongHopDong = new Label();
            lblDaHuy = new Label();
            lblHopDongDaKetThuc = new Label();
            lblHopDongHetHan = new Label();
            picHopDong = new PictureBox();
            lblHopDongConHieuLuc = new Label();
            grbKhachHang = new GroupBox();
            tlpKhachHang = new TableLayoutPanel();
            lblTongKhach = new Label();
            lblKhachNu = new Label();
            picKhachHang = new PictureBox();
            lblKhachNam = new Label();
            grbPhongTro = new GroupBox();
            tlpPhongTro = new TableLayoutPanel();
            lblTongPhong = new Label();
            lblPhongDangChoThue = new Label();
            picPhongTro = new PictureBox();
            lblPhongTrong = new Label();
            tlpChonNam = new TableLayoutPanel();
            lblChonNam = new Label();
            cboNamDoanhThu = new ComboBox();
            tlpBieuDo = new TableLayoutPanel();
            chartTongDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartDienNuoc = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dgvDoanhThu = new DataGridView();
            tlpMain.SuspendLayout();
            tlpTongQuan.SuspendLayout();
            grbHopDong.SuspendLayout();
            tlpHopDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHopDong).BeginInit();
            grbKhachHang.SuspendLayout();
            tlpKhachHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picKhachHang).BeginInit();
            grbPhongTro.SuspendLayout();
            tlpPhongTro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPhongTro).BeginInit();
            tlpChonNam.SuspendLayout();
            tlpBieuDo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTongDoanhThu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDienNuoc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(lblTitle, 0, 0);
            tlpMain.Controls.Add(tlpTongQuan, 0, 1);
            tlpMain.Controls.Add(tlpChonNam, 0, 2);
            tlpMain.Controls.Add(tlpBieuDo, 0, 3);
            tlpMain.Controls.Add(dgvDoanhThu, 0, 4);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(10, 8, 10, 8);
            tlpMain.RowCount = 5;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 7F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            tlpMain.Size = new Size(1777, 1146);
            tlpMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(13, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1751, 67);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THỐNG KÊ THEO SỐ LIỆU HIỆN TẠI";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpTongQuan
            // 
            tlpTongQuan.ColumnCount = 3;
            tlpTongQuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpTongQuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpTongQuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpTongQuan.Controls.Add(grbHopDong, 2, 0);
            tlpTongQuan.Controls.Add(grbKhachHang, 1, 0);
            tlpTongQuan.Controls.Add(grbPhongTro, 0, 0);
            tlpTongQuan.Dock = DockStyle.Fill;
            tlpTongQuan.Location = new Point(10, 75);
            tlpTongQuan.Margin = new Padding(0, 0, 0, 5);
            tlpTongQuan.Name = "tlpTongQuan";
            tlpTongQuan.Padding = new Padding(20, 0, 20, 0);
            tlpTongQuan.RowCount = 1;
            tlpTongQuan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTongQuan.Size = new Size(1757, 221);
            tlpTongQuan.TabIndex = 1;
            // 
            // grbHopDong
            // 
            grbHopDong.Controls.Add(tlpHopDong);
            grbHopDong.Dock = DockStyle.Fill;
            grbHopDong.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbHopDong.Location = new Point(1174, 0);
            grbHopDong.Margin = new Padding(10, 0, 20, 0);
            grbHopDong.Name = "grbHopDong";
            grbHopDong.Size = new Size(543, 221);
            grbHopDong.TabIndex = 2;
            grbHopDong.TabStop = false;
            grbHopDong.Text = "Hợp đồng";
            // 
            // tlpHopDong
            // 
            tlpHopDong.ColumnCount = 2;
            tlpHopDong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpHopDong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            tlpHopDong.Controls.Add(lblTongHopDong, 1, 4);
            tlpHopDong.Controls.Add(lblDaHuy, 1, 3);
            tlpHopDong.Controls.Add(lblHopDongDaKetThuc, 1, 2);
            tlpHopDong.Controls.Add(lblHopDongHetHan, 1, 1);
            tlpHopDong.Controls.Add(picHopDong, 0, 0);
            tlpHopDong.Controls.Add(lblHopDongConHieuLuc, 1, 0);
            tlpHopDong.Dock = DockStyle.Fill;
            tlpHopDong.Location = new Point(3, 39);
            tlpHopDong.Name = "tlpHopDong";
            tlpHopDong.Padding = new Padding(8);
            tlpHopDong.RowCount = 5;
            tlpHopDong.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpHopDong.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpHopDong.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpHopDong.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpHopDong.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpHopDong.Size = new Size(537, 179);
            tlpHopDong.TabIndex = 0;
            // 
            // lblTongHopDong
            // 
            lblTongHopDong.AutoSize = true;
            lblTongHopDong.Dock = DockStyle.Fill;
            lblTongHopDong.Location = new Point(156, 136);
            lblTongHopDong.Name = "lblTongHopDong";
            lblTongHopDong.Size = new Size(370, 35);
            lblTongHopDong.TabIndex = 5;
            lblTongHopDong.Text = "Tổng 0 hợp đồng";
            lblTongHopDong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDaHuy
            // 
            lblDaHuy.AutoSize = true;
            lblDaHuy.Dock = DockStyle.Fill;
            lblDaHuy.Location = new Point(156, 104);
            lblDaHuy.Name = "lblDaHuy";
            lblDaHuy.Size = new Size(370, 32);
            lblDaHuy.TabIndex = 4;
            lblDaHuy.Text = "Đã hủy: 0";
            lblDaHuy.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHopDongDaKetThuc
            // 
            lblHopDongDaKetThuc.AutoSize = true;
            lblHopDongDaKetThuc.Dock = DockStyle.Fill;
            lblHopDongDaKetThuc.Location = new Point(156, 72);
            lblHopDongDaKetThuc.Name = "lblHopDongDaKetThuc";
            lblHopDongDaKetThuc.Size = new Size(370, 32);
            lblHopDongDaKetThuc.TabIndex = 3;
            lblHopDongDaKetThuc.Text = "Đã kết thúc: 0";
            lblHopDongDaKetThuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHopDongHetHan
            // 
            lblHopDongHetHan.AutoSize = true;
            lblHopDongHetHan.Dock = DockStyle.Fill;
            lblHopDongHetHan.Location = new Point(156, 40);
            lblHopDongHetHan.Name = "lblHopDongHetHan";
            lblHopDongHetHan.Size = new Size(370, 32);
            lblHopDongHetHan.TabIndex = 2;
            lblHopDongHetHan.Text = "Hết hạn: 0";
            lblHopDongHetHan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picHopDong
            // 
            picHopDong.Dock = DockStyle.Fill;
            picHopDong.Image = (Image)resources.GetObject("picHopDong.Image");
            picHopDong.Location = new Point(13, 13);
            picHopDong.Margin = new Padding(5, 5, 10, 5);
            picHopDong.Name = "picHopDong";
            tlpHopDong.SetRowSpan(picHopDong, 5);
            picHopDong.Size = new Size(130, 153);
            picHopDong.SizeMode = PictureBoxSizeMode.Zoom;
            picHopDong.TabIndex = 0;
            picHopDong.TabStop = false;
            // 
            // lblHopDongConHieuLuc
            // 
            lblHopDongConHieuLuc.AutoSize = true;
            lblHopDongConHieuLuc.Dock = DockStyle.Fill;
            lblHopDongConHieuLuc.Location = new Point(156, 8);
            lblHopDongConHieuLuc.Name = "lblHopDongConHieuLuc";
            lblHopDongConHieuLuc.Size = new Size(370, 32);
            lblHopDongConHieuLuc.TabIndex = 1;
            lblHopDongConHieuLuc.Text = "Còn hiệu lực: 0";
            lblHopDongConHieuLuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grbKhachHang
            // 
            grbKhachHang.Controls.Add(tlpKhachHang);
            grbKhachHang.Dock = DockStyle.Fill;
            grbKhachHang.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbKhachHang.Location = new Point(602, 0);
            grbKhachHang.Margin = new Padding(10, 0, 20, 0);
            grbKhachHang.Name = "grbKhachHang";
            grbKhachHang.Size = new Size(542, 221);
            grbKhachHang.TabIndex = 1;
            grbKhachHang.TabStop = false;
            grbKhachHang.Text = "Khách hàng";
            // 
            // tlpKhachHang
            // 
            tlpKhachHang.ColumnCount = 2;
            tlpKhachHang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpKhachHang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            tlpKhachHang.Controls.Add(lblTongKhach, 1, 2);
            tlpKhachHang.Controls.Add(lblKhachNu, 1, 1);
            tlpKhachHang.Controls.Add(picKhachHang, 0, 0);
            tlpKhachHang.Controls.Add(lblKhachNam, 1, 0);
            tlpKhachHang.Dock = DockStyle.Fill;
            tlpKhachHang.Location = new Point(3, 39);
            tlpKhachHang.Name = "tlpKhachHang";
            tlpKhachHang.Padding = new Padding(8);
            tlpKhachHang.RowCount = 3;
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpKhachHang.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tlpKhachHang.Size = new Size(536, 179);
            tlpKhachHang.TabIndex = 0;
            // 
            // lblTongKhach
            // 
            lblTongKhach.AutoSize = true;
            lblTongKhach.Dock = DockStyle.Fill;
            lblTongKhach.Location = new Point(156, 116);
            lblTongKhach.Name = "lblTongKhach";
            lblTongKhach.Size = new Size(369, 55);
            lblTongKhach.TabIndex = 3;
            lblTongKhach.Text = "Tổng 0 khách thuê";
            lblTongKhach.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKhachNu
            // 
            lblKhachNu.AutoSize = true;
            lblKhachNu.Dock = DockStyle.Fill;
            lblKhachNu.Location = new Point(156, 62);
            lblKhachNu.Name = "lblKhachNu";
            lblKhachNu.Size = new Size(369, 54);
            lblKhachNu.TabIndex = 2;
            lblKhachNu.Text = "Khách nữ: 0 người";
            lblKhachNu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picKhachHang
            // 
            picKhachHang.Dock = DockStyle.Fill;
            picKhachHang.Image = (Image)resources.GetObject("picKhachHang.Image");
            picKhachHang.Location = new Point(13, 13);
            picKhachHang.Margin = new Padding(5, 5, 10, 5);
            picKhachHang.Name = "picKhachHang";
            tlpKhachHang.SetRowSpan(picKhachHang, 3);
            picKhachHang.Size = new Size(130, 153);
            picKhachHang.SizeMode = PictureBoxSizeMode.Zoom;
            picKhachHang.TabIndex = 0;
            picKhachHang.TabStop = false;
            // 
            // lblKhachNam
            // 
            lblKhachNam.AutoSize = true;
            lblKhachNam.Dock = DockStyle.Fill;
            lblKhachNam.Location = new Point(156, 8);
            lblKhachNam.Name = "lblKhachNam";
            lblKhachNam.Size = new Size(369, 54);
            lblKhachNam.TabIndex = 1;
            lblKhachNam.Text = "Khách nam: 0 người";
            lblKhachNam.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grbPhongTro
            // 
            grbPhongTro.Controls.Add(tlpPhongTro);
            grbPhongTro.Dock = DockStyle.Fill;
            grbPhongTro.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbPhongTro.Location = new Point(30, 0);
            grbPhongTro.Margin = new Padding(10, 0, 20, 0);
            grbPhongTro.Name = "grbPhongTro";
            grbPhongTro.Size = new Size(542, 221);
            grbPhongTro.TabIndex = 0;
            grbPhongTro.TabStop = false;
            grbPhongTro.Text = "Phòng trọ";
            // 
            // tlpPhongTro
            // 
            tlpPhongTro.ColumnCount = 2;
            tlpPhongTro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpPhongTro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            tlpPhongTro.Controls.Add(lblTongPhong, 1, 2);
            tlpPhongTro.Controls.Add(lblPhongDangChoThue, 1, 1);
            tlpPhongTro.Controls.Add(picPhongTro, 0, 0);
            tlpPhongTro.Controls.Add(lblPhongTrong, 1, 0);
            tlpPhongTro.Dock = DockStyle.Fill;
            tlpPhongTro.Location = new Point(3, 39);
            tlpPhongTro.Name = "tlpPhongTro";
            tlpPhongTro.Padding = new Padding(8);
            tlpPhongTro.RowCount = 3;
            tlpPhongTro.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpPhongTro.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpPhongTro.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tlpPhongTro.Size = new Size(536, 179);
            tlpPhongTro.TabIndex = 0;
            // 
            // lblTongPhong
            // 
            lblTongPhong.AutoSize = true;
            lblTongPhong.Dock = DockStyle.Fill;
            lblTongPhong.Location = new Point(156, 116);
            lblTongPhong.Name = "lblTongPhong";
            lblTongPhong.Size = new Size(369, 55);
            lblTongPhong.TabIndex = 3;
            lblTongPhong.Text = "Tổng 0 phòng";
            lblTongPhong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPhongDangChoThue
            // 
            lblPhongDangChoThue.AutoSize = true;
            lblPhongDangChoThue.Dock = DockStyle.Fill;
            lblPhongDangChoThue.Location = new Point(156, 62);
            lblPhongDangChoThue.Name = "lblPhongDangChoThue";
            lblPhongDangChoThue.Size = new Size(369, 54);
            lblPhongDangChoThue.TabIndex = 2;
            lblPhongDangChoThue.Text = "Đang cho thuê: 0 phòng";
            lblPhongDangChoThue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picPhongTro
            // 
            picPhongTro.Dock = DockStyle.Fill;
            picPhongTro.Image = (Image)resources.GetObject("picPhongTro.Image");
            picPhongTro.Location = new Point(13, 13);
            picPhongTro.Margin = new Padding(5, 5, 10, 5);
            picPhongTro.Name = "picPhongTro";
            tlpPhongTro.SetRowSpan(picPhongTro, 3);
            picPhongTro.Size = new Size(130, 153);
            picPhongTro.SizeMode = PictureBoxSizeMode.Zoom;
            picPhongTro.TabIndex = 0;
            picPhongTro.TabStop = false;
            // 
            // lblPhongTrong
            // 
            lblPhongTrong.AutoSize = true;
            lblPhongTrong.Dock = DockStyle.Fill;
            lblPhongTrong.Location = new Point(156, 8);
            lblPhongTrong.Name = "lblPhongTrong";
            lblPhongTrong.Size = new Size(369, 54);
            lblPhongTrong.TabIndex = 1;
            lblPhongTrong.Text = "Trống: 0 phòng";
            lblPhongTrong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpChonNam
            // 
            tlpChonNam.ColumnCount = 3;
            tlpChonNam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38.18182F));
            tlpChonNam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.636364F));
            tlpChonNam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38.18182F));
            tlpChonNam.Controls.Add(lblChonNam, 1, 0);
            tlpChonNam.Controls.Add(cboNamDoanhThu, 2, 0);
            tlpChonNam.Dock = DockStyle.Fill;
            tlpChonNam.Location = new Point(13, 304);
            tlpChonNam.Name = "tlpChonNam";
            tlpChonNam.RowCount = 1;
            tlpChonNam.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpChonNam.Size = new Size(1751, 73);
            tlpChonNam.TabIndex = 2;
            // 
            // lblChonNam
            // 
            lblChonNam.AutoSize = true;
            lblChonNam.Dock = DockStyle.Fill;
            lblChonNam.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChonNam.Location = new Point(668, 0);
            lblChonNam.Margin = new Padding(0, 0, 8, 0);
            lblChonNam.Name = "lblChonNam";
            lblChonNam.Size = new Size(405, 73);
            lblChonNam.TabIndex = 0;
            lblChonNam.Text = "Chọn năm:";
            lblChonNam.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboNamDoanhThu
            // 
            cboNamDoanhThu.Anchor = AnchorStyles.Left;
            cboNamDoanhThu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNamDoanhThu.FormattingEnabled = true;
            cboNamDoanhThu.Location = new Point(1081, 16);
            cboNamDoanhThu.Margin = new Padding(0, 8, 0, 8);
            cboNamDoanhThu.Name = "cboNamDoanhThu";
            cboNamDoanhThu.Size = new Size(402, 45);
            cboNamDoanhThu.TabIndex = 1;
            // 
            // tlpBieuDo
            // 
            tlpBieuDo.ColumnCount = 2;
            tlpBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBieuDo.Controls.Add(chartTongDoanhThu, 1, 0);
            tlpBieuDo.Controls.Add(chartDienNuoc, 0, 0);
            tlpBieuDo.Dock = DockStyle.Fill;
            tlpBieuDo.Location = new Point(13, 383);
            tlpBieuDo.Name = "tlpBieuDo";
            tlpBieuDo.Padding = new Padding(0, 0, 0, 5);
            tlpBieuDo.RowCount = 1;
            tlpBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpBieuDo.Size = new Size(1751, 378);
            tlpBieuDo.TabIndex = 3;
            // 
            // chartTongDoanhThu
            // 
            chartTongDoanhThu.BorderlineColor = Color.Gray;
            chartTongDoanhThu.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea1.Name = "ChartArea1";
            chartTongDoanhThu.ChartAreas.Add(chartArea1);
            chartTongDoanhThu.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartTongDoanhThu.Legends.Add(legend1);
            chartTongDoanhThu.Location = new Point(875, 0);
            chartTongDoanhThu.Margin = new Padding(0, 0, 12, 0);
            chartTongDoanhThu.Name = "chartTongDoanhThu";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartTongDoanhThu.Series.Add(series1);
            chartTongDoanhThu.Size = new Size(864, 373);
            chartTongDoanhThu.TabIndex = 1;
            chartTongDoanhThu.Text = "chart1";
            // 
            // chartDienNuoc
            // 
            chartDienNuoc.BorderlineColor = Color.Gray;
            chartDienNuoc.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.Name = "ChartArea1";
            chartDienNuoc.ChartAreas.Add(chartArea2);
            chartDienNuoc.Dock = DockStyle.Fill;
            legend2.Name = "Legend1";
            chartDienNuoc.Legends.Add(legend2);
            chartDienNuoc.Location = new Point(0, 0);
            chartDienNuoc.Margin = new Padding(0, 0, 12, 0);
            chartDienNuoc.Name = "chartDienNuoc";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartDienNuoc.Series.Add(series2);
            chartDienNuoc.Size = new Size(863, 373);
            chartDienNuoc.TabIndex = 0;
            chartDienNuoc.Text = "chart1";
            // 
            // dgvDoanhThu
            // 
            dgvDoanhThu.AllowUserToAddRows = false;
            dgvDoanhThu.AllowUserToDeleteRows = false;
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThu.BackgroundColor = Color.White;
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThu.Dock = DockStyle.Fill;
            dgvDoanhThu.Location = new Point(10, 769);
            dgvDoanhThu.Margin = new Padding(0, 5, 0, 0);
            dgvDoanhThu.MultiSelect = false;
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.ReadOnly = true;
            dgvDoanhThu.RowHeadersVisible = false;
            dgvDoanhThu.RowHeadersWidth = 82;
            dgvDoanhThu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoanhThu.Size = new Size(1757, 369);
            dgvDoanhThu.TabIndex = 4;
            // 
            // ucThongKeBaoCao
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "ucThongKeBaoCao";
            Size = new Size(1777, 1146);
            tlpMain.ResumeLayout(false);
            tlpTongQuan.ResumeLayout(false);
            grbHopDong.ResumeLayout(false);
            tlpHopDong.ResumeLayout(false);
            tlpHopDong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHopDong).EndInit();
            grbKhachHang.ResumeLayout(false);
            tlpKhachHang.ResumeLayout(false);
            tlpKhachHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picKhachHang).EndInit();
            grbPhongTro.ResumeLayout(false);
            tlpPhongTro.ResumeLayout(false);
            tlpPhongTro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPhongTro).EndInit();
            tlpChonNam.ResumeLayout(false);
            tlpChonNam.PerformLayout();
            tlpBieuDo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartTongDoanhThu).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDienNuoc).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Label lblTitle;
        private TableLayoutPanel tlpTongQuan;
        private GroupBox grbPhongTro;
        private TableLayoutPanel tlpPhongTro;
        private GroupBox grbKhachHang;
        private TableLayoutPanel tlpKhachHang;
        private Label lblTongKhach;
        private Label lblKhachNu;
        private PictureBox picKhachHang;
        private Label lblKhachNam;
        private Label lblTongPhong;
        private Label lblPhongDangChoThue;
        private PictureBox picPhongTro;
        private Label lblPhongTrong;
        private GroupBox grbHopDong;
        private TableLayoutPanel tlpHopDong;
        private Label lblHopDongDaKetThuc;
        private Label lblHopDongHetHan;
        private PictureBox picHopDong;
        private Label lblHopDongConHieuLuc;
        private Label lblDaHuy;
        private TableLayoutPanel tlpChonNam;
        private Label lblChonNam;
        private ComboBox cboNamDoanhThu;
        private TableLayoutPanel tlpBieuDo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTongDoanhThu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDienNuoc;
        private DataGridView dgvDoanhThu;
        private Label lblTongHopDong;
    }
}

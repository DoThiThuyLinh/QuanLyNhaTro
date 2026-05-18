namespace QuanLyNhaTro.GUI
{
    partial class ucHoaDon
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
            pnlContent = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblTitle = new Label();
            tlpInputArea = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            txtTongTien = new TextBox();
            cboTrangThai = new ComboBox();
            txtGhiChu = new TextBox();
            label11 = new Label();
            combobox1 = new Label();
            label13 = new Label();
            tlpRoomInfoLeft = new TableLayoutPanel();
            txtMaPhong = new TextBox();
            label2 = new Label();
            txtTienPhong = new TextBox();
            label3 = new Label();
            txtTienDien = new TextBox();
            label4 = new Label();
            txtTienNuoc = new TextBox();
            label14 = new Label();
            label1 = new Label();
            txtMaHoaDon = new TextBox();
            tlpRoomInfoRight = new TableLayoutPanel();
            txtTienDVKhac = new TextBox();
            label7 = new Label();
            txtTienHoanCoc = new TextBox();
            label8 = new Label();
            txtTienBoiThuong = new TextBox();
            label15 = new Label();
            txtTienInternet = new TextBox();
            txtTienVeSinh = new TextBox();
            label6 = new Label();
            label5 = new Label();
            tlpButtons = new TableLayoutPanel();
            btnXuatExcel = new Button();
            btnHienThi = new Button();
            btnXemChiTiet = new Button();
            btnThanhToan = new Button();
            btnCapNhat = new Button();
            btnThem = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            dtpHoaDon = new DateTimePicker();
            label12 = new Label();
            dtpNgayLap = new DateTimePicker();
            label10 = new Label();
            txtTimKiem = new TextBox();
            label9 = new Label();
            dgvHoaDonThanhToan = new DataGridView();
            pnlContent.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tlpInputArea.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tlpRoomInfoLeft.SuspendLayout();
            tlpRoomInfoRight.SuspendLayout();
            tlpButtons.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonThanhToan).BeginInit();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(tableLayoutPanel2);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1770, 1031);
            pnlContent.TabIndex = 8;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.FromArgb(255, 230, 230);
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanel2.Controls.Add(tlpInputArea, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel1, 0, 2);
            tableLayoutPanel2.Controls.Add(dgvHoaDonThanhToan, 0, 3);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 4;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 7F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 49F));
            tableLayoutPanel2.Size = new Size(1770, 1031);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1764, 61);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CHI TIẾT HÓA ĐƠN THANH TOÁN";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpInputArea
            // 
            tlpInputArea.ColumnCount = 4;
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpInputArea.Controls.Add(tableLayoutPanel3, 2, 0);
            tlpInputArea.Controls.Add(tlpRoomInfoLeft, 0, 0);
            tlpInputArea.Controls.Add(tlpRoomInfoRight, 1, 0);
            tlpInputArea.Controls.Add(tlpButtons, 3, 0);
            tlpInputArea.Dock = DockStyle.Fill;
            tlpInputArea.Location = new Point(3, 64);
            tlpInputArea.Name = "tlpInputArea";
            tlpInputArea.RowCount = 1;
            tlpInputArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInputArea.Size = new Size(1764, 385);
            tlpInputArea.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tableLayoutPanel3.Controls.Add(txtTongTien, 1, 0);
            tableLayoutPanel3.Controls.Add(cboTrangThai, 1, 1);
            tableLayoutPanel3.Controls.Add(txtGhiChu, 1, 2);
            tableLayoutPanel3.Controls.Add(label11, 0, 2);
            tableLayoutPanel3.Controls.Add(combobox1, 0, 1);
            tableLayoutPanel3.Controls.Add(label13, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(1025, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(417, 379);
            tableLayoutPanel3.TabIndex = 4;
            // 
            // txtTongTien
            // 
            txtTongTien.BorderStyle = BorderStyle.FixedSingle;
            txtTongTien.Dock = DockStyle.Fill;
            txtTongTien.Location = new Point(154, 6);
            txtTongTien.Margin = new Padding(4, 6, 10, 6);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.ReadOnly = true;
            txtTongTien.Size = new Size(253, 39);
            txtTongTien.TabIndex = 21;
            // 
            // cboTrangThai
            // 
            cboTrangThai.Dock = DockStyle.Fill;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(154, 100);
            cboTrangThai.Margin = new Padding(4, 6, 10, 6);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(253, 40);
            cboTrangThai.TabIndex = 20;
            // 
            // txtGhiChu
            // 
            txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtGhiChu.Dock = DockStyle.Fill;
            txtGhiChu.Location = new Point(154, 194);
            txtGhiChu.Margin = new Padding(4, 6, 10, 6);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(253, 179);
            txtGhiChu.TabIndex = 19;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(4, 192);
            label11.Margin = new Padding(4);
            label11.Name = "label11";
            label11.Size = new Size(142, 183);
            label11.TabIndex = 7;
            label11.Text = "Ghi chú: ";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // combobox1
            // 
            combobox1.AutoSize = true;
            combobox1.Dock = DockStyle.Fill;
            combobox1.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            combobox1.Location = new Point(4, 98);
            combobox1.Margin = new Padding(4);
            combobox1.Name = "combobox1";
            combobox1.Size = new Size(142, 86);
            combobox1.TabIndex = 3;
            combobox1.Text = "Trạng thái: ";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Dock = DockStyle.Fill;
            label13.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(4, 4);
            label13.Margin = new Padding(4);
            label13.Name = "label13";
            label13.Size = new Size(142, 86);
            label13.TabIndex = 1;
            label13.Text = "Tổng tiền: ";
            // 
            // tlpRoomInfoLeft
            // 
            tlpRoomInfoLeft.ColumnCount = 2;
            tlpRoomInfoLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpRoomInfoLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpRoomInfoLeft.Controls.Add(txtMaPhong, 1, 1);
            tlpRoomInfoLeft.Controls.Add(label2, 0, 1);
            tlpRoomInfoLeft.Controls.Add(txtTienPhong, 1, 2);
            tlpRoomInfoLeft.Controls.Add(label3, 0, 2);
            tlpRoomInfoLeft.Controls.Add(txtTienDien, 1, 3);
            tlpRoomInfoLeft.Controls.Add(label4, 0, 3);
            tlpRoomInfoLeft.Controls.Add(txtTienNuoc, 1, 4);
            tlpRoomInfoLeft.Controls.Add(label14, 0, 4);
            tlpRoomInfoLeft.Controls.Add(label1, 0, 0);
            tlpRoomInfoLeft.Controls.Add(txtMaHoaDon, 1, 0);
            tlpRoomInfoLeft.Dock = DockStyle.Fill;
            tlpRoomInfoLeft.Location = new Point(3, 3);
            tlpRoomInfoLeft.Name = "tlpRoomInfoLeft";
            tlpRoomInfoLeft.RowCount = 5;
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoLeft.Size = new Size(505, 379);
            tlpRoomInfoLeft.TabIndex = 0;
            // 
            // txtMaPhong
            // 
            txtMaPhong.BorderStyle = BorderStyle.FixedSingle;
            txtMaPhong.Dock = DockStyle.Fill;
            txtMaPhong.Location = new Point(180, 81);
            txtMaPhong.Margin = new Padding(4, 6, 10, 6);
            txtMaPhong.Name = "txtMaPhong";
            txtMaPhong.ReadOnly = true;
            txtMaPhong.Size = new Size(315, 39);
            txtMaPhong.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(4, 79);
            label2.Margin = new Padding(4);
            label2.Name = "label2";
            label2.Size = new Size(168, 67);
            label2.TabIndex = 20;
            label2.Text = "Mã phòng: ";
            // 
            // txtTienPhong
            // 
            txtTienPhong.BorderStyle = BorderStyle.FixedSingle;
            txtTienPhong.Dock = DockStyle.Fill;
            txtTienPhong.Location = new Point(180, 156);
            txtTienPhong.Margin = new Padding(4, 6, 10, 6);
            txtTienPhong.Name = "txtTienPhong";
            txtTienPhong.ReadOnly = true;
            txtTienPhong.Size = new Size(315, 39);
            txtTienPhong.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 154);
            label3.Margin = new Padding(4);
            label3.Name = "label3";
            label3.Size = new Size(168, 67);
            label3.TabIndex = 18;
            label3.Text = "Tiền phòng: ";
            // 
            // txtTienDien
            // 
            txtTienDien.BorderStyle = BorderStyle.FixedSingle;
            txtTienDien.Dock = DockStyle.Fill;
            txtTienDien.Location = new Point(180, 231);
            txtTienDien.Margin = new Padding(4, 6, 10, 6);
            txtTienDien.Name = "txtTienDien";
            txtTienDien.ReadOnly = true;
            txtTienDien.Size = new Size(315, 39);
            txtTienDien.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(4, 229);
            label4.Margin = new Padding(4);
            label4.Name = "label4";
            label4.Size = new Size(168, 67);
            label4.TabIndex = 16;
            label4.Text = "Tiền điện: ";
            // 
            // txtTienNuoc
            // 
            txtTienNuoc.BorderStyle = BorderStyle.FixedSingle;
            txtTienNuoc.Dock = DockStyle.Fill;
            txtTienNuoc.Location = new Point(180, 306);
            txtTienNuoc.Margin = new Padding(4, 6, 10, 6);
            txtTienNuoc.Name = "txtTienNuoc";
            txtTienNuoc.ReadOnly = true;
            txtTienNuoc.Size = new Size(315, 39);
            txtTienNuoc.TabIndex = 15;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Dock = DockStyle.Fill;
            label14.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(4, 304);
            label14.Margin = new Padding(4);
            label14.Name = "label14";
            label14.Size = new Size(168, 71);
            label14.TabIndex = 14;
            label14.Text = "Tiền nước:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(4, 4);
            label1.Margin = new Padding(4);
            label1.Name = "label1";
            label1.Size = new Size(168, 67);
            label1.TabIndex = 0;
            label1.Text = "Mã hóa đơn: ";
            // 
            // txtMaHoaDon
            // 
            txtMaHoaDon.BorderStyle = BorderStyle.FixedSingle;
            txtMaHoaDon.Dock = DockStyle.Fill;
            txtMaHoaDon.Location = new Point(180, 6);
            txtMaHoaDon.Margin = new Padding(4, 6, 10, 6);
            txtMaHoaDon.Name = "txtMaHoaDon";
            txtMaHoaDon.ReadOnly = true;
            txtMaHoaDon.Size = new Size(315, 39);
            txtMaHoaDon.TabIndex = 1;
            // 
            // tlpRoomInfoRight
            // 
            tlpRoomInfoRight.ColumnCount = 2;
            tlpRoomInfoRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpRoomInfoRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpRoomInfoRight.Controls.Add(txtTienDVKhac, 1, 2);
            tlpRoomInfoRight.Controls.Add(label7, 0, 2);
            tlpRoomInfoRight.Controls.Add(txtTienHoanCoc, 1, 3);
            tlpRoomInfoRight.Controls.Add(label8, 0, 3);
            tlpRoomInfoRight.Controls.Add(txtTienBoiThuong, 1, 4);
            tlpRoomInfoRight.Controls.Add(label15, 0, 4);
            tlpRoomInfoRight.Controls.Add(txtTienInternet, 1, 1);
            tlpRoomInfoRight.Controls.Add(txtTienVeSinh, 1, 0);
            tlpRoomInfoRight.Controls.Add(label6, 0, 1);
            tlpRoomInfoRight.Controls.Add(label5, 0, 0);
            tlpRoomInfoRight.Dock = DockStyle.Fill;
            tlpRoomInfoRight.Location = new Point(514, 3);
            tlpRoomInfoRight.Name = "tlpRoomInfoRight";
            tlpRoomInfoRight.RowCount = 5;
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpRoomInfoRight.Size = new Size(505, 379);
            tlpRoomInfoRight.TabIndex = 1;
            // 
            // txtTienDVKhac
            // 
            txtTienDVKhac.BorderStyle = BorderStyle.FixedSingle;
            txtTienDVKhac.Dock = DockStyle.Fill;
            txtTienDVKhac.Location = new Point(185, 156);
            txtTienDVKhac.Margin = new Padding(4, 6, 10, 6);
            txtTienDVKhac.Name = "txtTienDVKhac";
            txtTienDVKhac.Size = new Size(310, 39);
            txtTienDVKhac.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(4, 154);
            label7.Margin = new Padding(4);
            label7.Name = "label7";
            label7.Size = new Size(173, 67);
            label7.TabIndex = 24;
            label7.Text = "Tiền dịch vụ khác: ";
            // 
            // txtTienHoanCoc
            // 
            txtTienHoanCoc.BorderStyle = BorderStyle.FixedSingle;
            txtTienHoanCoc.Dock = DockStyle.Fill;
            txtTienHoanCoc.Location = new Point(185, 231);
            txtTienHoanCoc.Margin = new Padding(4, 6, 10, 6);
            txtTienHoanCoc.Name = "txtTienHoanCoc";
            txtTienHoanCoc.ReadOnly = true;
            txtTienHoanCoc.Size = new Size(310, 39);
            txtTienHoanCoc.TabIndex = 23;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(4, 229);
            label8.Margin = new Padding(4);
            label8.Name = "label8";
            label8.Size = new Size(173, 67);
            label8.TabIndex = 22;
            label8.Text = "Tiền hoàn cọc:";
            // 
            // txtTienBoiThuong
            // 
            txtTienBoiThuong.BorderStyle = BorderStyle.FixedSingle;
            txtTienBoiThuong.Dock = DockStyle.Fill;
            txtTienBoiThuong.Location = new Point(185, 306);
            txtTienBoiThuong.Margin = new Padding(4, 6, 10, 6);
            txtTienBoiThuong.Name = "txtTienBoiThuong";
            txtTienBoiThuong.ReadOnly = true;
            txtTienBoiThuong.Size = new Size(310, 39);
            txtTienBoiThuong.TabIndex = 21;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Dock = DockStyle.Fill;
            label15.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(4, 304);
            label15.Margin = new Padding(4);
            label15.Name = "label15";
            label15.Size = new Size(173, 71);
            label15.TabIndex = 20;
            label15.Text = "Tiền bồi thường thêm:";
            // 
            // txtTienInternet
            // 
            txtTienInternet.BorderStyle = BorderStyle.FixedSingle;
            txtTienInternet.Dock = DockStyle.Fill;
            txtTienInternet.Location = new Point(185, 81);
            txtTienInternet.Margin = new Padding(4, 6, 10, 6);
            txtTienInternet.Name = "txtTienInternet";
            txtTienInternet.Size = new Size(310, 39);
            txtTienInternet.TabIndex = 18;
            // 
            // txtTienVeSinh
            // 
            txtTienVeSinh.BorderStyle = BorderStyle.FixedSingle;
            txtTienVeSinh.Dock = DockStyle.Fill;
            txtTienVeSinh.Location = new Point(185, 6);
            txtTienVeSinh.Margin = new Padding(4, 6, 10, 6);
            txtTienVeSinh.Name = "txtTienVeSinh";
            txtTienVeSinh.Size = new Size(310, 39);
            txtTienVeSinh.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(4, 79);
            label6.Margin = new Padding(4);
            label6.Name = "label6";
            label6.Size = new Size(173, 67);
            label6.TabIndex = 3;
            label6.Text = "Tiền Internet: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 4);
            label5.Margin = new Padding(4);
            label5.Name = "label5";
            label5.Size = new Size(173, 67);
            label5.TabIndex = 1;
            label5.Text = "Tiền vệ sinh: ";
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 1;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpButtons.Controls.Add(btnXuatExcel, 0, 5);
            tlpButtons.Controls.Add(btnHienThi, 0, 4);
            tlpButtons.Controls.Add(btnXemChiTiet, 0, 3);
            tlpButtons.Controls.Add(btnThanhToan, 0, 2);
            tlpButtons.Controls.Add(btnCapNhat, 0, 1);
            tlpButtons.Controls.Add(btnThem, 0, 0);
            tlpButtons.Dock = DockStyle.Fill;
            tlpButtons.Location = new Point(1448, 3);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.RowCount = 6;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 16.664999F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 16.664999F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 16.664999F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 16.664999F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 16.664999F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6750031F));
            tlpButtons.Size = new Size(313, 379);
            tlpButtons.TabIndex = 3;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.FromArgb(95, 173, 119);
            btnXuatExcel.Dock = DockStyle.Fill;
            btnXuatExcel.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatExcel.Location = new Point(4, 321);
            btnXuatExcel.Margin = new Padding(4, 6, 4, 6);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(305, 52);
            btnXuatExcel.TabIndex = 5;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // btnHienThi
            // 
            btnHienThi.BackColor = Color.FromArgb(125, 167, 217);
            btnHienThi.Dock = DockStyle.Fill;
            btnHienThi.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHienThi.Location = new Point(4, 258);
            btnHienThi.Margin = new Padding(4, 6, 4, 6);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(305, 51);
            btnHienThi.TabIndex = 4;
            btnHienThi.Text = "Hiển thị";
            btnHienThi.UseVisualStyleBackColor = false;
            // 
            // btnXemChiTiet
            // 
            btnXemChiTiet.BackColor = Color.FromArgb(184, 166, 166);
            btnXemChiTiet.Dock = DockStyle.Fill;
            btnXemChiTiet.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXemChiTiet.Location = new Point(4, 195);
            btnXemChiTiet.Margin = new Padding(4, 6, 4, 6);
            btnXemChiTiet.Name = "btnXemChiTiet";
            btnXemChiTiet.Size = new Size(305, 51);
            btnXemChiTiet.TabIndex = 3;
            btnXemChiTiet.Text = "Xem chi tiết";
            btnXemChiTiet.UseVisualStyleBackColor = false;
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = Color.FromArgb(91, 174, 156);
            btnThanhToan.Dock = DockStyle.Fill;
            btnThanhToan.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.Location = new Point(4, 132);
            btnThanhToan.Margin = new Padding(4, 6, 4, 6);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(305, 51);
            btnThanhToan.TabIndex = 2;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(217, 164, 65);
            btnCapNhat.Dock = DockStyle.Fill;
            btnCapNhat.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapNhat.Location = new Point(4, 69);
            btnCapNhat.Margin = new Padding(4, 6, 4, 6);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(305, 51);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập nhật hóa đơn";
            btnCapNhat.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(127, 183, 126);
            btnThem.Dock = DockStyle.Fill;
            btnThem.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(4, 6);
            btnThem.Margin = new Padding(4, 6, 4, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(305, 51);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm hóa đơn";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 6;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.5F));
            tableLayoutPanel1.Controls.Add(dtpHoaDon, 5, 0);
            tableLayoutPanel1.Controls.Add(label12, 4, 0);
            tableLayoutPanel1.Controls.Add(dtpNgayLap, 3, 0);
            tableLayoutPanel1.Controls.Add(label10, 2, 0);
            tableLayoutPanel1.Controls.Add(txtTimKiem, 1, 0);
            tableLayoutPanel1.Controls.Add(label9, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 455);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1764, 66);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // dtpHoaDon
            // 
            dtpHoaDon.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpHoaDon.CustomFormat = "MM/yyyy";
            dtpHoaDon.Format = DateTimePickerFormat.Custom;
            dtpHoaDon.Location = new Point(1440, 13);
            dtpHoaDon.Margin = new Padding(4, 8, 10, 8);
            dtpHoaDon.Name = "dtpHoaDon";
            dtpHoaDon.Size = new Size(314, 39);
            dtpHoaDon.TabIndex = 16;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Fill;
            label12.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(1176, 4);
            label12.Margin = new Padding(4, 4, 8, 4);
            label12.Name = "label12";
            label12.Size = new Size(252, 58);
            label12.TabIndex = 15;
            label12.Text = "Hóa đơn:";
            label12.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.Location = new Point(850, 13);
            dtpNgayLap.Margin = new Padding(4, 8, 10, 8);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(312, 39);
            dtpNgayLap.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Fill;
            label10.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(586, 4);
            label10.Margin = new Padding(4, 4, 8, 4);
            label10.Name = "label10";
            label10.Size = new Size(252, 58);
            label10.TabIndex = 13;
            label10.Text = "Ngày lập:";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.Location = new Point(145, 13);
            txtTimKiem.Margin = new Padding(4, 8, 10, 8);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(427, 39);
            txtTimKiem.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(4, 4);
            label9.Margin = new Padding(4);
            label9.Name = "label9";
            label9.Size = new Size(133, 58);
            label9.TabIndex = 1;
            label9.Text = "Tìm Kiếm:";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvHoaDonThanhToan
            // 
            dgvHoaDonThanhToan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonThanhToan.BackgroundColor = Color.White;
            dgvHoaDonThanhToan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonThanhToan.Dock = DockStyle.Fill;
            dgvHoaDonThanhToan.Location = new Point(3, 527);
            dgvHoaDonThanhToan.Name = "dgvHoaDonThanhToan";
            dgvHoaDonThanhToan.ReadOnly = true;
            dgvHoaDonThanhToan.RowHeadersWidth = 82;
            dgvHoaDonThanhToan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonThanhToan.Size = new Size(1764, 501);
            dgvHoaDonThanhToan.TabIndex = 3;
            // 
            // ucHoaDon
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlContent);
            Name = "ucHoaDon";
            Size = new Size(1770, 1031);
            pnlContent.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tlpInputArea.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tlpRoomInfoLeft.ResumeLayout(false);
            tlpRoomInfoLeft.PerformLayout();
            tlpRoomInfoRight.ResumeLayout(false);
            tlpRoomInfoRight.PerformLayout();
            tlpButtons.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonThanhToan).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContent;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblTitle;
        private TableLayoutPanel tlpInputArea;
        private TableLayoutPanel tlpRoomInfoLeft;
        private Label label1;
        private TextBox txtMaHoaDon;
        private TableLayoutPanel tlpRoomInfoRight;
        private Label label6;
        private Label label5;
        private TableLayoutPanel tlpButtons;
        private Button btnXemChiTiet;
        private Button btnThanhToan;
        private Button btnCapNhat;
        private Button btnThem;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox txtTimKiem;
        private Label label9;
        private DataGridView dgvHoaDonThanhToan;
        private TextBox txtTienInternet;
        private TextBox txtTienVeSinh;
        private TableLayoutPanel tableLayoutPanel3;
        private TextBox txtGhiChu;
        private Label label11;
        private Label combobox1;
        private Label label13;
        private TextBox txtTongTien;
        private ComboBox cboTrangThai;
        private Button btnHienThi;
        private TextBox txtMaPhong;
        private Label label2;
        private TextBox txtTienPhong;
        private Label label3;
        private TextBox txtTienDien;
        private Label label4;
        private TextBox txtTienNuoc;
        private Label label14;
        private TextBox txtTienDVKhac;
        private Label label7;
        private TextBox txtTienHoanCoc;
        private Label label8;
        private TextBox txtTienBoiThuong;
        private Label label15;
        private DateTimePicker dtpHoaDon;
        private Label label12;
        private DateTimePicker dtpNgayLap;
        private Label label10;
        private Button btnXuatExcel;
    }
}

namespace QuanLyNhaTro.GUI
{
    partial class ucDienNuoc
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
            label8 = new Label();
            cboMaPhongTro = new ComboBox();
            dtpThangTieuThu = new DateTimePicker();
            tlpButtonDienNuoc = new TableLayoutPanel();
            btnXuatExcel = new Button();
            btnHienThi = new Button();
            btnXoa = new Button();
            btnCapNhat = new Button();
            btnThem = new Button();
            label7 = new Label();
            txtThanhTienNuoc = new TextBox();
            txtTieuThuNuoc = new TextBox();
            txtDonGiaNuoc = new TextBox();
            txtChiSoMoiNuoc = new TextBox();
            txtChiSoCuNuoc = new TextBox();
            dgvNuoc = new DataGridView();
            tlpBangNuoc = new TableLayoutPanel();
            label12 = new Label();
            dgvDien = new DataGridView();
            lblTienNuoc = new Label();
            txtThanhTienDien = new TextBox();
            txtTieuThuDien = new TextBox();
            txtDonGiaDien = new TextBox();
            txtChiSoMoiDien = new TextBox();
            label11 = new Label();
            tlpBangDien = new TableLayoutPanel();
            lblTienDien = new Label();
            label6 = new Label();
            tlpBangDienNuoc = new TableLayoutPanel();
            label5 = new Label();
            label4 = new Label();
            tlpPhongThang = new TableLayoutPanel();
            label10 = new Label();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            txtChiSoCuDien = new TextBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            tlpInputLeft = new TableLayoutPanel();
            tlpInputDienNuoc = new TableLayoutPanel();
            txtTimKiem = new TextBox();
            label9 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tlpContent = new TableLayoutPanel();
            lblTitle = new Label();
            pnlContent = new Panel();
            tlpButtonDienNuoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNuoc).BeginInit();
            tlpBangNuoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDien).BeginInit();
            tlpBangDien.SuspendLayout();
            tlpBangDienNuoc.SuspendLayout();
            tlpPhongThang.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tlpInputLeft.SuspendLayout();
            tlpInputDienNuoc.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tlpContent.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(250, 4);
            label8.Margin = new Padding(4, 4, 8, 4);
            label8.Name = "label8";
            label8.Size = new Size(152, 100);
            label8.TabIndex = 8;
            label8.Text = "Mã phòng: ";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboMaPhongTro
            // 
            cboMaPhongTro.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboMaPhongTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaPhongTro.FormattingEnabled = true;
            cboMaPhongTro.Location = new Point(414, 34);
            cboMaPhongTro.Margin = new Padding(4, 8, 10, 8);
            cboMaPhongTro.Name = "cboMaPhongTro";
            cboMaPhongTro.Size = new Size(328, 40);
            cboMaPhongTro.TabIndex = 9;
            // 
            // dtpThangTieuThu
            // 
            dtpThangTieuThu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpThangTieuThu.CustomFormat = "MM/yyyy";
            dtpThangTieuThu.Format = DateTimePickerFormat.Custom;
            dtpThangTieuThu.Location = new Point(961, 34);
            dtpThangTieuThu.Margin = new Padding(4, 8, 10, 8);
            dtpThangTieuThu.Name = "dtpThangTieuThu";
            dtpThangTieuThu.Size = new Size(399, 39);
            dtpThangTieuThu.TabIndex = 11;
            // 
            // tlpButtonDienNuoc
            // 
            tlpButtonDienNuoc.ColumnCount = 1;
            tlpButtonDienNuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpButtonDienNuoc.Controls.Add(btnXuatExcel, 0, 4);
            tlpButtonDienNuoc.Controls.Add(btnHienThi, 0, 0);
            tlpButtonDienNuoc.Controls.Add(btnXoa, 0, 1);
            tlpButtonDienNuoc.Controls.Add(btnCapNhat, 0, 2);
            tlpButtonDienNuoc.Controls.Add(btnThem, 0, 3);
            tlpButtonDienNuoc.Dock = DockStyle.Fill;
            tlpButtonDienNuoc.Location = new Point(1385, 3);
            tlpButtonDienNuoc.Name = "tlpButtonDienNuoc";
            tlpButtonDienNuoc.RowCount = 5;
            tlpButtonDienNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonDienNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonDienNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonDienNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonDienNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonDienNuoc.Size = new Size(258, 325);
            tlpButtonDienNuoc.TabIndex = 1;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.FromArgb(95, 173, 119);
            btnXuatExcel.Dock = DockStyle.Fill;
            btnXuatExcel.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatExcel.Location = new Point(4, 266);
            btnXuatExcel.Margin = new Padding(4, 6, 4, 6);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(250, 53);
            btnXuatExcel.TabIndex = 8;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // btnHienThi
            // 
            btnHienThi.BackColor = Color.FromArgb(125, 167, 217);
            btnHienThi.Dock = DockStyle.Fill;
            btnHienThi.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHienThi.Location = new Point(4, 6);
            btnHienThi.Margin = new Padding(4, 6, 4, 6);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(250, 53);
            btnHienThi.TabIndex = 7;
            btnHienThi.Text = "Hiển Thị ";
            btnHienThi.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(217, 108, 108);
            btnXoa.Dock = DockStyle.Fill;
            btnXoa.Enabled = false;
            btnXoa.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(4, 71);
            btnXoa.Margin = new Padding(4, 6, 4, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(250, 53);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa ";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(217, 164, 65);
            btnCapNhat.Dock = DockStyle.Fill;
            btnCapNhat.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapNhat.Location = new Point(4, 136);
            btnCapNhat.Margin = new Padding(4, 6, 4, 6);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(250, 53);
            btnCapNhat.TabIndex = 5;
            btnCapNhat.Text = "Cập nhật ";
            btnCapNhat.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(127, 183, 126);
            btnThem.Dock = DockStyle.Fill;
            btnThem.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(4, 201);
            btnThem.Margin = new Padding(4, 6, 4, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(250, 53);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(4, 4);
            label7.Margin = new Padding(4, 4, 8, 4);
            label7.Name = "label7";
            label7.Size = new Size(234, 100);
            label7.TabIndex = 7;
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtThanhTienNuoc
            // 
            txtThanhTienNuoc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtThanhTienNuoc.BorderStyle = BorderStyle.FixedSingle;
            txtThanhTienNuoc.Location = new Point(1130, 149);
            txtThanhTienNuoc.Margin = new Padding(8, 6, 8, 6);
            txtThanhTienNuoc.Name = "txtThanhTienNuoc";
            txtThanhTienNuoc.ReadOnly = true;
            txtThanhTienNuoc.Size = new Size(232, 39);
            txtThanhTienNuoc.TabIndex = 17;
            // 
            // txtTieuThuNuoc
            // 
            txtTieuThuNuoc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTieuThuNuoc.BorderStyle = BorderStyle.FixedSingle;
            txtTieuThuNuoc.Location = new Point(911, 149);
            txtTieuThuNuoc.Margin = new Padding(8, 6, 8, 6);
            txtTieuThuNuoc.Name = "txtTieuThuNuoc";
            txtTieuThuNuoc.ReadOnly = true;
            txtTieuThuNuoc.Size = new Size(203, 39);
            txtTieuThuNuoc.TabIndex = 16;
            // 
            // txtDonGiaNuoc
            // 
            txtDonGiaNuoc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDonGiaNuoc.BorderStyle = BorderStyle.FixedSingle;
            txtDonGiaNuoc.Location = new Point(692, 149);
            txtDonGiaNuoc.Margin = new Padding(8, 6, 8, 6);
            txtDonGiaNuoc.Name = "txtDonGiaNuoc";
            txtDonGiaNuoc.Size = new Size(203, 39);
            txtDonGiaNuoc.TabIndex = 15;
            // 
            // txtChiSoMoiNuoc
            // 
            txtChiSoMoiNuoc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtChiSoMoiNuoc.BorderStyle = BorderStyle.FixedSingle;
            txtChiSoMoiNuoc.Location = new Point(473, 149);
            txtChiSoMoiNuoc.Margin = new Padding(8, 6, 8, 6);
            txtChiSoMoiNuoc.Name = "txtChiSoMoiNuoc";
            txtChiSoMoiNuoc.Size = new Size(203, 39);
            txtChiSoMoiNuoc.TabIndex = 14;
            // 
            // txtChiSoCuNuoc
            // 
            txtChiSoCuNuoc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtChiSoCuNuoc.BorderStyle = BorderStyle.FixedSingle;
            txtChiSoCuNuoc.Location = new Point(254, 149);
            txtChiSoCuNuoc.Margin = new Padding(8, 6, 8, 6);
            txtChiSoCuNuoc.Name = "txtChiSoCuNuoc";
            txtChiSoCuNuoc.Size = new Size(203, 39);
            txtChiSoCuNuoc.TabIndex = 13;
            // 
            // dgvNuoc
            // 
            dgvNuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNuoc.BackgroundColor = Color.White;
            dgvNuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNuoc.Dock = DockStyle.Fill;
            dgvNuoc.Location = new Point(3, 3);
            dgvNuoc.Name = "dgvNuoc";
            dgvNuoc.ReadOnly = true;
            dgvNuoc.RowHeadersWidth = 82;
            dgvNuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNuoc.Size = new Size(805, 627);
            dgvNuoc.TabIndex = 5;
            // 
            // tlpBangNuoc
            // 
            tlpBangNuoc.ColumnCount = 1;
            tlpBangNuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBangNuoc.Controls.Add(label12, 0, 1);
            tlpBangNuoc.Controls.Add(dgvNuoc, 0, 0);
            tlpBangNuoc.Dock = DockStyle.Fill;
            tlpBangNuoc.Location = new Point(835, 4);
            tlpBangNuoc.Margin = new Padding(12, 0, 0, 0);
            tlpBangNuoc.Name = "tlpBangNuoc";
            tlpBangNuoc.RowCount = 2;
            tlpBangNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            tlpBangNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tlpBangNuoc.Size = new Size(811, 704);
            tlpBangNuoc.TabIndex = 1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Fill;
            label12.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(4, 637);
            label12.Margin = new Padding(4, 4, 8, 4);
            label12.Name = "label12";
            label12.Size = new Size(799, 63);
            label12.TabIndex = 8;
            label12.Text = "Bảng nước tiêu thụ";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvDien
            // 
            dgvDien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDien.BackgroundColor = Color.White;
            dgvDien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDien.Dock = DockStyle.Fill;
            dgvDien.Location = new Point(3, 3);
            dgvDien.Name = "dgvDien";
            dgvDien.ReadOnly = true;
            dgvDien.RowHeadersWidth = 82;
            dgvDien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDien.Size = new Size(805, 627);
            dgvDien.TabIndex = 4;
            // 
            // lblTienNuoc
            // 
            lblTienNuoc.AutoSize = true;
            lblTienNuoc.Dock = DockStyle.Fill;
            lblTienNuoc.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTienNuoc.Location = new Point(4, 136);
            lblTienNuoc.Margin = new Padding(4, 4, 8, 4);
            lblTienNuoc.Name = "lblTienNuoc";
            lblTienNuoc.Size = new Size(234, 65);
            lblTienNuoc.TabIndex = 12;
            lblTienNuoc.Text = "Tiền nước: ";
            lblTienNuoc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtThanhTienDien
            // 
            txtThanhTienDien.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtThanhTienDien.BorderStyle = BorderStyle.FixedSingle;
            txtThanhTienDien.Location = new Point(1130, 77);
            txtThanhTienDien.Margin = new Padding(8, 6, 8, 6);
            txtThanhTienDien.Name = "txtThanhTienDien";
            txtThanhTienDien.ReadOnly = true;
            txtThanhTienDien.Size = new Size(232, 39);
            txtThanhTienDien.TabIndex = 11;
            // 
            // txtTieuThuDien
            // 
            txtTieuThuDien.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTieuThuDien.BorderStyle = BorderStyle.FixedSingle;
            txtTieuThuDien.Location = new Point(911, 77);
            txtTieuThuDien.Margin = new Padding(8, 6, 8, 6);
            txtTieuThuDien.Name = "txtTieuThuDien";
            txtTieuThuDien.ReadOnly = true;
            txtTieuThuDien.Size = new Size(203, 39);
            txtTieuThuDien.TabIndex = 10;
            // 
            // txtDonGiaDien
            // 
            txtDonGiaDien.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDonGiaDien.BorderStyle = BorderStyle.FixedSingle;
            txtDonGiaDien.Location = new Point(692, 77);
            txtDonGiaDien.Margin = new Padding(8, 6, 8, 6);
            txtDonGiaDien.Name = "txtDonGiaDien";
            txtDonGiaDien.Size = new Size(203, 39);
            txtDonGiaDien.TabIndex = 9;
            // 
            // txtChiSoMoiDien
            // 
            txtChiSoMoiDien.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtChiSoMoiDien.BorderStyle = BorderStyle.FixedSingle;
            txtChiSoMoiDien.Location = new Point(473, 77);
            txtChiSoMoiDien.Margin = new Padding(8, 6, 8, 6);
            txtChiSoMoiDien.Name = "txtChiSoMoiDien";
            txtChiSoMoiDien.Size = new Size(203, 39);
            txtChiSoMoiDien.TabIndex = 8;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(4, 637);
            label11.Margin = new Padding(4, 4, 8, 4);
            label11.Name = "label11";
            label11.Size = new Size(799, 63);
            label11.TabIndex = 7;
            label11.Text = "Bảng điện tiêu thụ";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpBangDien
            // 
            tlpBangDien.ColumnCount = 1;
            tlpBangDien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBangDien.Controls.Add(label11, 0, 1);
            tlpBangDien.Controls.Add(dgvDien, 0, 0);
            tlpBangDien.Dock = DockStyle.Fill;
            tlpBangDien.Location = new Point(0, 4);
            tlpBangDien.Margin = new Padding(0, 0, 12, 0);
            tlpBangDien.Name = "tlpBangDien";
            tlpBangDien.RowCount = 2;
            tlpBangDien.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            tlpBangDien.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tlpBangDien.Size = new Size(811, 704);
            tlpBangDien.TabIndex = 0;
            // 
            // lblTienDien
            // 
            lblTienDien.AutoSize = true;
            lblTienDien.Dock = DockStyle.Fill;
            lblTienDien.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTienDien.Location = new Point(4, 65);
            lblTienDien.Margin = new Padding(4, 4, 8, 4);
            lblTienDien.Name = "lblTienDien";
            lblTienDien.Size = new Size(234, 63);
            lblTienDien.TabIndex = 6;
            lblTienDien.Text = "Tiền điện: ";
            lblTienDien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(1125, 0);
            label6.Name = "label6";
            label6.Size = new Size(242, 61);
            label6.TabIndex = 5;
            label6.Text = "Thành tiền:";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpBangDienNuoc
            // 
            tlpBangDienNuoc.ColumnCount = 2;
            tlpBangDienNuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBangDienNuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBangDienNuoc.Controls.Add(tlpBangDien, 0, 0);
            tlpBangDienNuoc.Controls.Add(tlpBangNuoc, 1, 0);
            tlpBangDienNuoc.Dock = DockStyle.Fill;
            tlpBangDienNuoc.Location = new Point(3, 496);
            tlpBangDienNuoc.Name = "tlpBangDienNuoc";
            tlpBangDienNuoc.Padding = new Padding(0, 4, 0, 0);
            tlpBangDienNuoc.RowCount = 1;
            tlpBangDienNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBangDienNuoc.Size = new Size(1646, 708);
            tlpBangDienNuoc.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(906, 0);
            label5.Name = "label5";
            label5.Size = new Size(213, 61);
            label5.TabIndex = 4;
            label5.Text = "Tiêu thụ:";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(687, 0);
            label4.Name = "label4";
            label4.Size = new Size(213, 61);
            label4.TabIndex = 3;
            label4.Text = "Đơn Giá:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpPhongThang
            // 
            tlpPhongThang.ColumnCount = 5;
            tlpPhongThang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpPhongThang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpPhongThang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpPhongThang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpPhongThang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpPhongThang.Controls.Add(label10, 3, 0);
            tlpPhongThang.Controls.Add(label8, 1, 0);
            tlpPhongThang.Controls.Add(label7, 0, 0);
            tlpPhongThang.Controls.Add(cboMaPhongTro, 2, 0);
            tlpPhongThang.Controls.Add(dtpThangTieuThu, 4, 0);
            tlpPhongThang.Dock = DockStyle.Fill;
            tlpPhongThang.Location = new Point(3, 214);
            tlpPhongThang.Name = "tlpPhongThang";
            tlpPhongThang.RowCount = 1;
            tlpPhongThang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPhongThang.Size = new Size(1370, 108);
            tlpPhongThang.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Fill;
            label10.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(756, 4);
            label10.Margin = new Padding(4, 4, 8, 4);
            label10.Name = "label10";
            label10.Size = new Size(193, 100);
            label10.TabIndex = 10;
            label10.Text = "Bảng tiêu thụ:";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(468, 0);
            label3.Name = "label3";
            label3.Size = new Size(213, 61);
            label3.TabIndex = 2;
            label3.Text = "Chỉ số mới:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(240, 61);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(249, 0);
            label2.Name = "label2";
            label2.Size = new Size(213, 61);
            label2.TabIndex = 1;
            label2.Text = "Chỉ số cũ:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtChiSoCuDien
            // 
            txtChiSoCuDien.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtChiSoCuDien.BorderStyle = BorderStyle.FixedSingle;
            txtChiSoCuDien.Location = new Point(254, 77);
            txtChiSoCuDien.Margin = new Padding(8, 6, 8, 6);
            txtChiSoCuDien.Name = "txtChiSoCuDien";
            txtChiSoCuDien.Size = new Size(203, 39);
            txtChiSoCuDien.TabIndex = 7;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 6;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tableLayoutPanel2.Controls.Add(txtThanhTienNuoc, 5, 2);
            tableLayoutPanel2.Controls.Add(txtTieuThuNuoc, 4, 2);
            tableLayoutPanel2.Controls.Add(txtDonGiaNuoc, 3, 2);
            tableLayoutPanel2.Controls.Add(txtChiSoMoiNuoc, 2, 2);
            tableLayoutPanel2.Controls.Add(txtChiSoCuNuoc, 1, 2);
            tableLayoutPanel2.Controls.Add(lblTienNuoc, 0, 2);
            tableLayoutPanel2.Controls.Add(txtThanhTienDien, 5, 1);
            tableLayoutPanel2.Controls.Add(txtTieuThuDien, 4, 1);
            tableLayoutPanel2.Controls.Add(txtDonGiaDien, 3, 1);
            tableLayoutPanel2.Controls.Add(txtChiSoMoiDien, 2, 1);
            tableLayoutPanel2.Controls.Add(lblTienDien, 0, 1);
            tableLayoutPanel2.Controls.Add(label6, 5, 0);
            tableLayoutPanel2.Controls.Add(label5, 4, 0);
            tableLayoutPanel2.Controls.Add(label4, 3, 0);
            tableLayoutPanel2.Controls.Add(label3, 2, 0);
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(label2, 1, 0);
            tableLayoutPanel2.Controls.Add(txtChiSoCuDien, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.Size = new Size(1370, 205);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // tlpInputLeft
            // 
            tlpInputLeft.ColumnCount = 1;
            tlpInputLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInputLeft.Controls.Add(tableLayoutPanel2, 0, 0);
            tlpInputLeft.Controls.Add(tlpPhongThang, 0, 1);
            tlpInputLeft.Dock = DockStyle.Fill;
            tlpInputLeft.Location = new Point(3, 3);
            tlpInputLeft.Name = "tlpInputLeft";
            tlpInputLeft.RowCount = 2;
            tlpInputLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
            tlpInputLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpInputLeft.Size = new Size(1376, 325);
            tlpInputLeft.TabIndex = 0;
            // 
            // tlpInputDienNuoc
            // 
            tlpInputDienNuoc.ColumnCount = 2;
            tlpInputDienNuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84F));
            tlpInputDienNuoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tlpInputDienNuoc.Controls.Add(tlpInputLeft, 0, 0);
            tlpInputDienNuoc.Controls.Add(tlpButtonDienNuoc, 1, 0);
            tlpInputDienNuoc.Dock = DockStyle.Fill;
            tlpInputDienNuoc.Location = new Point(3, 75);
            tlpInputDienNuoc.Name = "tlpInputDienNuoc";
            tlpInputDienNuoc.RowCount = 1;
            tlpInputDienNuoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInputDienNuoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpInputDienNuoc.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpInputDienNuoc.Size = new Size(1646, 331);
            tlpInputDienNuoc.TabIndex = 4;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.Dock = DockStyle.Fill;
            txtTimKiem.Location = new Point(135, 8);
            txtTimKiem.Margin = new Padding(4, 8, 10, 8);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(397, 39);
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
            label9.Size = new Size(123, 70);
            label9.TabIndex = 1;
            label9.Text = "Tìm Kiếm:";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            tableLayoutPanel1.Controls.Add(txtTimKiem, 1, 0);
            tableLayoutPanel1.Controls.Add(label9, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 412);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1646, 78);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // tlpContent
            // 
            tlpContent.ColumnCount = 1;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContent.Controls.Add(lblTitle, 0, 0);
            tlpContent.Controls.Add(tableLayoutPanel1, 0, 2);
            tlpContent.Controls.Add(tlpInputDienNuoc, 0, 1);
            tlpContent.Controls.Add(tlpBangDienNuoc, 0, 3);
            tlpContent.Dock = DockStyle.Fill;
            tlpContent.Location = new Point(0, 0);
            tlpContent.Name = "tlpContent";
            tlpContent.RowCount = 4;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 7F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 59F));
            tlpContent.Size = new Size(1652, 1207);
            tlpContent.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1646, 72);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CHỈ SỐ ĐIỆN NƯỚC";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(tlpContent);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1652, 1207);
            pnlContent.TabIndex = 5;
            // 
            // ucDienNuoc
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlContent);
            Name = "ucDienNuoc";
            Size = new Size(1652, 1207);
            Load += ucDienNuoc_Load;
            tlpButtonDienNuoc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNuoc).EndInit();
            tlpBangNuoc.ResumeLayout(false);
            tlpBangNuoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDien).EndInit();
            tlpBangDien.ResumeLayout(false);
            tlpBangDien.PerformLayout();
            tlpBangDienNuoc.ResumeLayout(false);
            tlpPhongThang.ResumeLayout(false);
            tlpPhongThang.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tlpInputLeft.ResumeLayout(false);
            tlpInputDienNuoc.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tlpContent.ResumeLayout(false);
            tlpContent.PerformLayout();
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label8;
        private ComboBox cboMaPhongTro;
        private DateTimePicker dtpThangTieuThu;
        private TableLayoutPanel tlpButtonDienNuoc;
        private Button btnHienThi;
        private Button btnXoa;
        private Button btnCapNhat;
        private Button btnThem;
        private Label label7;
        private TextBox txtThanhTienNuoc;
        private TextBox txtTieuThuNuoc;
        private TextBox txtDonGiaNuoc;
        private TextBox txtChiSoMoiNuoc;
        private TextBox txtChiSoCuNuoc;
        private DataGridView dgvNuoc;
        private TableLayoutPanel tlpBangNuoc;
        private Label label12;
        private DataGridView dgvDien;
        private Label lblTienNuoc;
        private TextBox txtThanhTienDien;
        private TextBox txtTieuThuDien;
        private TextBox txtDonGiaDien;
        private TextBox txtChiSoMoiDien;
        private Label label11;
        private TableLayoutPanel tlpBangDien;
        private Label lblTienDien;
        private Label label6;
        private TableLayoutPanel tlpBangDienNuoc;
        private Label label5;
        private Label label4;
        private TableLayoutPanel tlpPhongThang;
        private Label label10;
        private Label label3;
        private Label label1;
        private Label label2;
        private TextBox txtChiSoCuDien;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tlpInputLeft;
        private TableLayoutPanel tlpInputDienNuoc;
        private TextBox txtTimKiem;
        private Label label9;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tlpContent;
        private Label lblTitle;
        private Panel pnlContent;
        private Button btnXuatExcel;
    }
}

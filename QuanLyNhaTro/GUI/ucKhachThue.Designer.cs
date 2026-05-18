namespace QuanLyNhaTro.GUI
{
    partial class ucKhachThue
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
            dgvKhachThue = new DataGridView();
            txtTimKiemKhachThue = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            label9 = new Label();
            tlpButtons = new TableLayoutPanel();
            btnXuatExcel = new Button();
            btnHienThi = new Button();
            btnXoa = new Button();
            btnCapNhat = new Button();
            btnThem = new Button();
            txtQueQuan = new TextBox();
            tlpRoomInfoRight = new TableLayoutPanel();
            txtSoDienThoai = new TextBox();
            label11 = new Label();
            txtCMNDCCCD = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            dtpNgaySinh = new DateTimePicker();
            pnlContent = new Panel();
            tlpContent = new TableLayoutPanel();
            lblTitle = new Label();
            tlpInputArea = new TableLayoutPanel();
            tlpRoomInfoLeft = new TableLayoutPanel();
            cboGioiTinh = new ComboBox();
            cboMaPhongTro = new ComboBox();
            label4 = new Label();
            txtHoTen = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtMaKhachThue = new TextBox();
            tlpMember = new TableLayoutPanel();
            label8 = new Label();
            txtGhiChu = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvKhachThue).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tlpButtons.SuspendLayout();
            tlpRoomInfoRight.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpContent.SuspendLayout();
            tlpInputArea.SuspendLayout();
            tlpRoomInfoLeft.SuspendLayout();
            tlpMember.SuspendLayout();
            SuspendLayout();
            // 
            // dgvKhachThue
            // 
            dgvKhachThue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachThue.BackgroundColor = Color.White;
            dgvKhachThue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachThue.Dock = DockStyle.Fill;
            dgvKhachThue.Location = new Point(3, 444);
            dgvKhachThue.Name = "dgvKhachThue";
            dgvKhachThue.ReadOnly = true;
            dgvKhachThue.RowHeadersWidth = 82;
            dgvKhachThue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachThue.Size = new Size(1503, 634);
            dgvKhachThue.TabIndex = 3;
            // 
            // txtTimKiemKhachThue
            // 
            txtTimKiemKhachThue.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiemKhachThue.Dock = DockStyle.Fill;
            txtTimKiemKhachThue.Location = new Point(124, 8);
            txtTimKiemKhachThue.Margin = new Padding(4, 8, 10, 8);
            txtTimKiemKhachThue.Name = "txtTimKiemKhachThue";
            txtTimKiemKhachThue.Size = new Size(361, 39);
            txtTimKiemKhachThue.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            tableLayoutPanel1.Controls.Add(txtTimKiemKhachThue, 1, 0);
            tableLayoutPanel1.Controls.Add(label9, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 369);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1503, 69);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(4, 4);
            label9.Margin = new Padding(4);
            label9.Name = "label9";
            label9.Size = new Size(112, 61);
            label9.TabIndex = 1;
            label9.Text = "Tìm Kiếm:";
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 1;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpButtons.Controls.Add(btnXuatExcel, 0, 4);
            tlpButtons.Controls.Add(btnHienThi, 0, 3);
            tlpButtons.Controls.Add(btnXoa, 0, 2);
            tlpButtons.Controls.Add(btnCapNhat, 0, 1);
            tlpButtons.Controls.Add(btnThem, 0, 0);
            tlpButtons.Dock = DockStyle.Fill;
            tlpButtons.Location = new Point(1264, 3);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.RowCount = 5;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.Size = new Size(236, 290);
            tlpButtons.TabIndex = 3;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.FromArgb(95, 173, 119);
            btnXuatExcel.Dock = DockStyle.Fill;
            btnXuatExcel.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatExcel.Location = new Point(4, 238);
            btnXuatExcel.Margin = new Padding(4, 6, 4, 6);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(228, 46);
            btnXuatExcel.TabIndex = 10;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // btnHienThi
            // 
            btnHienThi.BackColor = Color.FromArgb(125, 167, 217);
            btnHienThi.Dock = DockStyle.Fill;
            btnHienThi.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHienThi.Location = new Point(4, 180);
            btnHienThi.Margin = new Padding(4, 6, 4, 6);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(228, 46);
            btnHienThi.TabIndex = 9;
            btnHienThi.Text = "Hiển thị ";
            btnHienThi.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(217, 108, 108);
            btnXoa.Dock = DockStyle.Fill;
            btnXoa.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(4, 122);
            btnXoa.Margin = new Padding(4, 6, 4, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(228, 46);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa ";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(217, 164, 65);
            btnCapNhat.Dock = DockStyle.Fill;
            btnCapNhat.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapNhat.Location = new Point(4, 64);
            btnCapNhat.Margin = new Padding(4, 6, 4, 6);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(228, 46);
            btnCapNhat.TabIndex = 7;
            btnCapNhat.Text = "Cập nhật ";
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
            btnThem.Size = new Size(228, 46);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // txtQueQuan
            // 
            txtQueQuan.BorderStyle = BorderStyle.FixedSingle;
            txtQueQuan.Dock = DockStyle.Fill;
            txtQueQuan.Location = new Point(212, 222);
            txtQueQuan.Margin = new Padding(4, 6, 10, 6);
            txtQueQuan.Name = "txtQueQuan";
            txtQueQuan.Size = new Size(358, 39);
            txtQueQuan.TabIndex = 10;
            // 
            // tlpRoomInfoRight
            // 
            tlpRoomInfoRight.ColumnCount = 2;
            tlpRoomInfoRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpRoomInfoRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpRoomInfoRight.Controls.Add(txtSoDienThoai, 1, 1);
            tlpRoomInfoRight.Controls.Add(txtQueQuan, 1, 3);
            tlpRoomInfoRight.Controls.Add(label11, 0, 3);
            tlpRoomInfoRight.Controls.Add(txtCMNDCCCD, 1, 2);
            tlpRoomInfoRight.Controls.Add(label7, 0, 2);
            tlpRoomInfoRight.Controls.Add(label6, 0, 1);
            tlpRoomInfoRight.Controls.Add(label5, 0, 0);
            tlpRoomInfoRight.Controls.Add(dtpNgaySinh, 1, 0);
            tlpRoomInfoRight.Dock = DockStyle.Fill;
            tlpRoomInfoRight.Location = new Point(378, 3);
            tlpRoomInfoRight.Name = "tlpRoomInfoRight";
            tlpRoomInfoRight.RowCount = 4;
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.Size = new Size(580, 290);
            tlpRoomInfoRight.TabIndex = 1;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.BorderStyle = BorderStyle.FixedSingle;
            txtSoDienThoai.Dock = DockStyle.Fill;
            txtSoDienThoai.Location = new Point(212, 78);
            txtSoDienThoai.Margin = new Padding(4, 6, 10, 6);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(358, 39);
            txtSoDienThoai.TabIndex = 12;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(4, 220);
            label11.Margin = new Padding(4);
            label11.Name = "label11";
            label11.Size = new Size(200, 66);
            label11.TabIndex = 9;
            label11.Text = "Quê quán: ";
            // 
            // txtCMNDCCCD
            // 
            txtCMNDCCCD.BorderStyle = BorderStyle.FixedSingle;
            txtCMNDCCCD.Dock = DockStyle.Fill;
            txtCMNDCCCD.Location = new Point(212, 150);
            txtCMNDCCCD.Margin = new Padding(4, 6, 10, 6);
            txtCMNDCCCD.Name = "txtCMNDCCCD";
            txtCMNDCCCD.Size = new Size(358, 39);
            txtCMNDCCCD.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(4, 148);
            label7.Margin = new Padding(4);
            label7.Name = "label7";
            label7.Size = new Size(200, 64);
            label7.TabIndex = 7;
            label7.Text = "CMND/CCCD:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(4, 76);
            label6.Margin = new Padding(4);
            label6.Name = "label6";
            label6.Size = new Size(200, 64);
            label6.TabIndex = 3;
            label6.Text = "Số điện thoại:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 4);
            label5.Margin = new Padding(4);
            label5.Name = "label5";
            label5.Size = new Size(200, 64);
            label5.TabIndex = 1;
            label5.Text = "Ngày sinh: ";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Dock = DockStyle.Fill;
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(212, 6);
            dtpNgaySinh.Margin = new Padding(4, 6, 10, 6);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(358, 39);
            dtpNgaySinh.TabIndex = 11;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(tlpContent);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1509, 1081);
            pnlContent.TabIndex = 3;
            // 
            // tlpContent
            // 
            tlpContent.ColumnCount = 1;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContent.Controls.Add(lblTitle, 0, 0);
            tlpContent.Controls.Add(tlpInputArea, 0, 1);
            tlpContent.Controls.Add(tableLayoutPanel1, 0, 2);
            tlpContent.Controls.Add(dgvKhachThue, 0, 3);
            tlpContent.Dock = DockStyle.Fill;
            tlpContent.Location = new Point(0, 0);
            tlpContent.Name = "tlpContent";
            tlpContent.RowCount = 4;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 7F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 59F));
            tlpContent.Size = new Size(1509, 1081);
            tlpContent.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1503, 64);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THÔNG TIN KHÁCH THUÊ";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpInputArea
            // 
            tlpInputArea.ColumnCount = 4;
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tlpInputArea.Controls.Add(tlpRoomInfoLeft, 0, 0);
            tlpInputArea.Controls.Add(tlpRoomInfoRight, 1, 0);
            tlpInputArea.Controls.Add(tlpMember, 2, 0);
            tlpInputArea.Controls.Add(tlpButtons, 3, 0);
            tlpInputArea.Dock = DockStyle.Fill;
            tlpInputArea.Location = new Point(3, 67);
            tlpInputArea.Name = "tlpInputArea";
            tlpInputArea.RowCount = 1;
            tlpInputArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInputArea.Size = new Size(1503, 296);
            tlpInputArea.TabIndex = 1;
            // 
            // tlpRoomInfoLeft
            // 
            tlpRoomInfoLeft.ColumnCount = 2;
            tlpRoomInfoLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpRoomInfoLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpRoomInfoLeft.Controls.Add(cboGioiTinh, 1, 3);
            tlpRoomInfoLeft.Controls.Add(cboMaPhongTro, 1, 1);
            tlpRoomInfoLeft.Controls.Add(label4, 0, 3);
            tlpRoomInfoLeft.Controls.Add(txtHoTen, 1, 2);
            tlpRoomInfoLeft.Controls.Add(label3, 0, 2);
            tlpRoomInfoLeft.Controls.Add(label2, 0, 1);
            tlpRoomInfoLeft.Controls.Add(label1, 0, 0);
            tlpRoomInfoLeft.Controls.Add(txtMaKhachThue, 1, 0);
            tlpRoomInfoLeft.Dock = DockStyle.Fill;
            tlpRoomInfoLeft.Location = new Point(3, 3);
            tlpRoomInfoLeft.Name = "tlpRoomInfoLeft";
            tlpRoomInfoLeft.RowCount = 4;
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.Size = new Size(369, 290);
            tlpRoomInfoLeft.TabIndex = 0;
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.Dock = DockStyle.Fill;
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.ForeColor = Color.Black;
            cboGioiTinh.FormattingEnabled = true;
            cboGioiTinh.Location = new Point(133, 222);
            cboGioiTinh.Margin = new Padding(4, 6, 10, 6);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(226, 40);
            cboGioiTinh.TabIndex = 9;
            // 
            // cboMaPhongTro
            // 
            cboMaPhongTro.Dock = DockStyle.Fill;
            cboMaPhongTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaPhongTro.ForeColor = Color.Black;
            cboMaPhongTro.FormattingEnabled = true;
            cboMaPhongTro.Location = new Point(133, 78);
            cboMaPhongTro.Margin = new Padding(4, 6, 10, 6);
            cboMaPhongTro.Name = "cboMaPhongTro";
            cboMaPhongTro.Size = new Size(226, 40);
            cboMaPhongTro.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(4, 220);
            label4.Margin = new Padding(4);
            label4.Name = "label4";
            label4.Size = new Size(121, 66);
            label4.TabIndex = 6;
            label4.Text = "Giới tính: ";
            // 
            // txtHoTen
            // 
            txtHoTen.BorderStyle = BorderStyle.FixedSingle;
            txtHoTen.Dock = DockStyle.Fill;
            txtHoTen.Location = new Point(133, 150);
            txtHoTen.Margin = new Padding(4, 6, 10, 6);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(226, 39);
            txtHoTen.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 148);
            label3.Margin = new Padding(4);
            label3.Name = "label3";
            label3.Size = new Size(121, 64);
            label3.TabIndex = 4;
            label3.Text = "Họ và tên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(4, 76);
            label2.Margin = new Padding(4);
            label2.Name = "label2";
            label2.Size = new Size(121, 64);
            label2.TabIndex = 2;
            label2.Text = "Mã phòng trọ:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(4, 4);
            label1.Margin = new Padding(4);
            label1.Name = "label1";
            label1.Size = new Size(121, 64);
            label1.TabIndex = 0;
            label1.Text = "Mã khách thuê:";
            // 
            // txtMaKhachThue
            // 
            txtMaKhachThue.BorderStyle = BorderStyle.FixedSingle;
            txtMaKhachThue.Dock = DockStyle.Fill;
            txtMaKhachThue.Location = new Point(133, 6);
            txtMaKhachThue.Margin = new Padding(4, 6, 10, 6);
            txtMaKhachThue.Name = "txtMaKhachThue";
            txtMaKhachThue.Size = new Size(226, 39);
            txtMaKhachThue.TabIndex = 1;
            // 
            // tlpMember
            // 
            tlpMember.ColumnCount = 1;
            tlpMember.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMember.Controls.Add(label8, 0, 0);
            tlpMember.Controls.Add(txtGhiChu, 0, 1);
            tlpMember.Dock = DockStyle.Fill;
            tlpMember.Location = new Point(964, 3);
            tlpMember.Name = "tlpMember";
            tlpMember.RowCount = 4;
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpMember.Size = new Size(294, 290);
            tlpMember.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(4, 4);
            label8.Margin = new Padding(4);
            label8.Name = "label8";
            label8.Size = new Size(286, 32);
            label8.TabIndex = 10;
            label8.Text = "Ghi chú: ";
            // 
            // txtGhiChu
            // 
            txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtGhiChu.Dock = DockStyle.Fill;
            txtGhiChu.Location = new Point(4, 46);
            txtGhiChu.Margin = new Padding(4, 6, 10, 6);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(280, 123);
            txtGhiChu.TabIndex = 9;
            // 
            // ucKhachThue
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlContent);
            Name = "ucKhachThue";
            Size = new Size(1509, 1081);
            ((System.ComponentModel.ISupportInitialize)dgvKhachThue).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tlpButtons.ResumeLayout(false);
            tlpRoomInfoRight.ResumeLayout(false);
            tlpRoomInfoRight.PerformLayout();
            pnlContent.ResumeLayout(false);
            tlpContent.ResumeLayout(false);
            tlpContent.PerformLayout();
            tlpInputArea.ResumeLayout(false);
            tlpRoomInfoLeft.ResumeLayout(false);
            tlpRoomInfoLeft.PerformLayout();
            tlpMember.ResumeLayout(false);
            tlpMember.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvKhachThue;
        private TextBox txtTimKiemKhachThue;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label9;
        private TableLayoutPanel tlpButtons;
        private TextBox txtQueQuan;
        private TableLayoutPanel tlpRoomInfoRight;
        private Label label11;
        private TextBox txtCMNDCCCD;
        private Label label7;
        private Label label6;
        private Label label5;
        private Panel pnlContent;
        private TableLayoutPanel tlpContent;
        private Label lblTitle;
        private TableLayoutPanel tlpInputArea;
        private TableLayoutPanel tlpRoomInfoLeft;
        private ComboBox cboGioiTinh;
        private ComboBox cboMaPhongTro;
        private Label label4;
        private TextBox txtHoTen;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtMaKhachThue;
        private TableLayoutPanel tlpMember;
        private Label label8;
        private TextBox txtGhiChu;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtSoDienThoai;
        private Button btnThem;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnHienThi;
        private Button btnXuatExcel;
    }
}

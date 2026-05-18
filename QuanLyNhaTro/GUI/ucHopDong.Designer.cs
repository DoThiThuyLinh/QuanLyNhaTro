namespace QuanLyNhaTro.GUI
{
    partial class ucHopDong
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
            label9 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            txtTimKiem = new TextBox();
            flpKetThucButton = new FlowLayoutPanel();
            btnInHopDong = new Button();
            btnXuatExcel = new Button();
            btnHienThi = new Button();
            btnKetThuc = new Button();
            btnCapNhat = new Button();
            tlpButtons = new TableLayoutPanel();
            btnThem = new Button();
            txtGhiChuHopDong = new Label();
            tlpMember = new TableLayoutPanel();
            txtGhiChu = new TextBox();
            dtpNgayKy = new DateTimePicker();
            label7 = new Label();
            label6 = new Label();
            tlpRoomInfoRight = new TableLayoutPanel();
            dtpNgayHetHan = new DateTimePicker();
            cboTrangThai = new ComboBox();
            label5 = new Label();
            cboMaPhongTro = new ComboBox();
            cboHoTen = new ComboBox();
            label3 = new Label();
            txtTienCoc = new TextBox();
            label4 = new Label();
            txtMaHopDong = new TextBox();
            lblTitle = new Label();
            tlpInputArea = new TableLayoutPanel();
            tlpRoomInfoLeft = new TableLayoutPanel();
            label2 = new Label();
            label1 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            dgvHopDong = new DataGridView();
            pnlContent = new Panel();
            tableLayoutPanel1.SuspendLayout();
            flpKetThucButton.SuspendLayout();
            tlpButtons.SuspendLayout();
            tlpMember.SuspendLayout();
            tlpRoomInfoRight.SuspendLayout();
            tlpInputArea.SuspendLayout();
            tlpRoomInfoLeft.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHopDong).BeginInit();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(4, 4);
            label9.Margin = new Padding(4);
            label9.Name = "label9";
            label9.Size = new Size(96, 100);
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
            tableLayoutPanel1.Controls.Add(flpKetThucButton, 2, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 355);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1311, 108);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.Dock = DockStyle.Fill;
            txtTimKiem.Location = new Point(108, 8);
            txtTimKiem.Margin = new Padding(4, 8, 10, 8);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(313, 39);
            txtTimKiem.TabIndex = 2;
            // 
            // flpKetThucButton
            // 
            flpKetThucButton.Anchor = AnchorStyles.None;
            flpKetThucButton.Controls.Add(btnInHopDong);
            flpKetThucButton.Controls.Add(btnXuatExcel);
            flpKetThucButton.Location = new Point(528, 3);
            flpKetThucButton.Name = "flpKetThucButton";
            flpKetThucButton.Padding = new Padding(0, 15, 10, 10);
            flpKetThucButton.Size = new Size(685, 102);
            flpKetThucButton.TabIndex = 4;
            // 
            // btnInHopDong
            // 
            btnInHopDong.BackColor = Color.Red;
            btnInHopDong.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInHopDong.Location = new Point(8, 20);
            btnInHopDong.Margin = new Padding(8, 5, 8, 5);
            btnInHopDong.Name = "btnInHopDong";
            btnInHopDong.Size = new Size(288, 81);
            btnInHopDong.TabIndex = 0;
            btnInHopDong.Text = "In hợp đồng";
            btnInHopDong.UseVisualStyleBackColor = false;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Right;
            btnXuatExcel.BackColor = Color.FromArgb(95, 173, 119);
            btnXuatExcel.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatExcel.Location = new Point(312, 20);
            btnXuatExcel.Margin = new Padding(8, 5, 8, 5);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(282, 81);
            btnXuatExcel.TabIndex = 1;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // btnHienThi
            // 
            btnHienThi.BackColor = Color.FromArgb(125, 167, 217);
            btnHienThi.Dock = DockStyle.Fill;
            btnHienThi.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHienThi.Location = new Point(4, 213);
            btnHienThi.Margin = new Padding(4, 6, 4, 6);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(223, 59);
            btnHienThi.TabIndex = 3;
            btnHienThi.Text = "Hiển Thị ";
            btnHienThi.UseVisualStyleBackColor = false;
            // 
            // btnKetThuc
            // 
            btnKetThuc.BackColor = Color.FromArgb(183, 110, 121);
            btnKetThuc.Dock = DockStyle.Fill;
            btnKetThuc.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKetThuc.Location = new Point(4, 144);
            btnKetThuc.Margin = new Padding(4, 6, 4, 6);
            btnKetThuc.Name = "btnKetThuc";
            btnKetThuc.Size = new Size(223, 57);
            btnKetThuc.TabIndex = 2;
            btnKetThuc.Text = "Kết Thúc";
            btnKetThuc.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(217, 164, 65);
            btnCapNhat.Dock = DockStyle.Fill;
            btnCapNhat.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapNhat.Location = new Point(4, 75);
            btnCapNhat.Margin = new Padding(4, 6, 4, 6);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(223, 57);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập nhật ";
            btnCapNhat.UseVisualStyleBackColor = false;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 1;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpButtons.Controls.Add(btnHienThi, 0, 3);
            tlpButtons.Controls.Add(btnKetThuc, 0, 2);
            tlpButtons.Controls.Add(btnCapNhat, 0, 1);
            tlpButtons.Controls.Add(btnThem, 0, 0);
            tlpButtons.Dock = DockStyle.Fill;
            tlpButtons.Location = new Point(1077, 3);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.RowCount = 4;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpButtons.Size = new Size(231, 278);
            tlpButtons.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(127, 183, 126);
            btnThem.Dock = DockStyle.Fill;
            btnThem.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(4, 6);
            btnThem.Margin = new Padding(4, 6, 4, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(223, 57);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // txtGhiChuHopDong
            // 
            txtGhiChuHopDong.AutoSize = true;
            txtGhiChuHopDong.Dock = DockStyle.Fill;
            txtGhiChuHopDong.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtGhiChuHopDong.Location = new Point(4, 4);
            txtGhiChuHopDong.Margin = new Padding(4);
            txtGhiChuHopDong.Name = "txtGhiChuHopDong";
            txtGhiChuHopDong.Size = new Size(300, 30);
            txtGhiChuHopDong.TabIndex = 10;
            txtGhiChuHopDong.Text = "Ghi chú: ";
            // 
            // tlpMember
            // 
            tlpMember.ColumnCount = 1;
            tlpMember.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMember.Controls.Add(txtGhiChuHopDong, 0, 0);
            tlpMember.Controls.Add(txtGhiChu, 0, 1);
            tlpMember.Dock = DockStyle.Fill;
            tlpMember.Location = new Point(763, 3);
            tlpMember.Name = "tlpMember";
            tlpMember.RowCount = 4;
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpMember.Size = new Size(308, 278);
            tlpMember.TabIndex = 2;
            // 
            // txtGhiChu
            // 
            txtGhiChu.BorderStyle = BorderStyle.FixedSingle;
            txtGhiChu.Dock = DockStyle.Fill;
            txtGhiChu.Location = new Point(4, 44);
            txtGhiChu.Margin = new Padding(4, 6, 10, 6);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(294, 117);
            txtGhiChu.TabIndex = 9;
            // 
            // dtpNgayKy
            // 
            dtpNgayKy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpNgayKy.CustomFormat = "dd/MM/yyyy";
            dtpNgayKy.Format = DateTimePickerFormat.Custom;
            dtpNgayKy.Location = new Point(138, 8);
            dtpNgayKy.Margin = new Padding(4, 8, 10, 8);
            dtpNgayKy.Name = "dtpNgayKy";
            dtpNgayKy.Size = new Size(226, 39);
            dtpNgayKy.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(4, 142);
            label7.Margin = new Padding(4);
            label7.Name = "label7";
            label7.Size = new Size(126, 61);
            label7.TabIndex = 7;
            label7.Text = "Trạng thái:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(4, 73);
            label6.Margin = new Padding(4);
            label6.Name = "label6";
            label6.Size = new Size(126, 61);
            label6.TabIndex = 3;
            label6.Text = "Ngày hết hạn:";
            // 
            // tlpRoomInfoRight
            // 
            tlpRoomInfoRight.ColumnCount = 2;
            tlpRoomInfoRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpRoomInfoRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpRoomInfoRight.Controls.Add(dtpNgayKy, 1, 0);
            tlpRoomInfoRight.Controls.Add(dtpNgayHetHan, 1, 1);
            tlpRoomInfoRight.Controls.Add(cboTrangThai, 1, 2);
            tlpRoomInfoRight.Controls.Add(label7, 0, 2);
            tlpRoomInfoRight.Controls.Add(label6, 0, 1);
            tlpRoomInfoRight.Controls.Add(label5, 0, 0);
            tlpRoomInfoRight.Dock = DockStyle.Fill;
            tlpRoomInfoRight.Location = new Point(383, 3);
            tlpRoomInfoRight.Name = "tlpRoomInfoRight";
            tlpRoomInfoRight.RowCount = 4;
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.Size = new Size(374, 278);
            tlpRoomInfoRight.TabIndex = 1;
            // 
            // dtpNgayHetHan
            // 
            dtpNgayHetHan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpNgayHetHan.CustomFormat = "dd/MM/yyyy";
            dtpNgayHetHan.Format = DateTimePickerFormat.Custom;
            dtpNgayHetHan.Location = new Point(138, 77);
            dtpNgayHetHan.Margin = new Padding(4, 8, 10, 8);
            dtpNgayHetHan.Name = "dtpNgayHetHan";
            dtpNgayHetHan.Size = new Size(226, 39);
            dtpNgayHetHan.TabIndex = 13;
            // 
            // cboTrangThai
            // 
            cboTrangThai.Dock = DockStyle.Fill;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(138, 144);
            cboTrangThai.Margin = new Padding(4, 6, 10, 6);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(226, 40);
            cboTrangThai.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 4);
            label5.Margin = new Padding(4);
            label5.Name = "label5";
            label5.Size = new Size(126, 61);
            label5.TabIndex = 1;
            label5.Text = "Ngày ký:";
            // 
            // cboMaPhongTro
            // 
            cboMaPhongTro.Dock = DockStyle.Fill;
            cboMaPhongTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaPhongTro.FormattingEnabled = true;
            cboMaPhongTro.Location = new Point(134, 75);
            cboMaPhongTro.Margin = new Padding(4, 6, 10, 6);
            cboMaPhongTro.Name = "cboMaPhongTro";
            cboMaPhongTro.Size = new Size(230, 40);
            cboMaPhongTro.TabIndex = 11;
            // 
            // cboHoTen
            // 
            cboHoTen.Dock = DockStyle.Fill;
            cboHoTen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHoTen.FormattingEnabled = true;
            cboHoTen.Location = new Point(134, 144);
            cboHoTen.Margin = new Padding(4, 6, 10, 6);
            cboHoTen.Name = "cboHoTen";
            cboHoTen.Size = new Size(230, 40);
            cboHoTen.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 142);
            label3.Margin = new Padding(4);
            label3.Name = "label3";
            label3.Size = new Size(122, 61);
            label3.TabIndex = 9;
            label3.Text = "Họ và Tên:";
            // 
            // txtTienCoc
            // 
            txtTienCoc.BorderStyle = BorderStyle.FixedSingle;
            txtTienCoc.Dock = DockStyle.Fill;
            txtTienCoc.Location = new Point(134, 213);
            txtTienCoc.Margin = new Padding(4, 6, 10, 6);
            txtTienCoc.Name = "txtTienCoc";
            txtTienCoc.Size = new Size(230, 39);
            txtTienCoc.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(4, 211);
            label4.Margin = new Padding(4);
            label4.Name = "label4";
            label4.Size = new Size(122, 63);
            label4.TabIndex = 7;
            label4.Text = "Tiền cọc:";
            // 
            // txtMaHopDong
            // 
            txtMaHopDong.BorderStyle = BorderStyle.FixedSingle;
            txtMaHopDong.Dock = DockStyle.Fill;
            txtMaHopDong.Location = new Point(134, 6);
            txtMaHopDong.Margin = new Padding(4, 6, 10, 6);
            txtMaHopDong.Name = "txtMaHopDong";
            txtMaHopDong.ReadOnly = true;
            txtMaHopDong.Size = new Size(230, 39);
            txtMaHopDong.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1311, 62);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ HỢP ĐỒNG CHO THUÊ";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpInputArea
            // 
            tlpInputArea.ColumnCount = 4;
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tlpInputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tlpInputArea.Controls.Add(tlpRoomInfoLeft, 0, 0);
            tlpInputArea.Controls.Add(tlpRoomInfoRight, 1, 0);
            tlpInputArea.Controls.Add(tlpMember, 2, 0);
            tlpInputArea.Controls.Add(tlpButtons, 3, 0);
            tlpInputArea.Dock = DockStyle.Fill;
            tlpInputArea.Location = new Point(3, 65);
            tlpInputArea.Name = "tlpInputArea";
            tlpInputArea.RowCount = 1;
            tlpInputArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInputArea.Size = new Size(1311, 284);
            tlpInputArea.TabIndex = 1;
            // 
            // tlpRoomInfoLeft
            // 
            tlpRoomInfoLeft.ColumnCount = 2;
            tlpRoomInfoLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpRoomInfoLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpRoomInfoLeft.Controls.Add(cboMaPhongTro, 1, 1);
            tlpRoomInfoLeft.Controls.Add(cboHoTen, 1, 2);
            tlpRoomInfoLeft.Controls.Add(label3, 0, 2);
            tlpRoomInfoLeft.Controls.Add(txtTienCoc, 1, 3);
            tlpRoomInfoLeft.Controls.Add(label4, 0, 3);
            tlpRoomInfoLeft.Controls.Add(label2, 0, 1);
            tlpRoomInfoLeft.Controls.Add(label1, 0, 0);
            tlpRoomInfoLeft.Controls.Add(txtMaHopDong, 1, 0);
            tlpRoomInfoLeft.Dock = DockStyle.Fill;
            tlpRoomInfoLeft.Location = new Point(3, 3);
            tlpRoomInfoLeft.Name = "tlpRoomInfoLeft";
            tlpRoomInfoLeft.RowCount = 4;
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.Size = new Size(374, 278);
            tlpRoomInfoLeft.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(4, 73);
            label2.Margin = new Padding(4);
            label2.Name = "label2";
            label2.Size = new Size(122, 61);
            label2.TabIndex = 2;
            label2.Text = "Mã phòng trọ: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(4, 4);
            label1.Margin = new Padding(4);
            label1.Name = "label1";
            label1.Size = new Size(122, 61);
            label1.TabIndex = 0;
            label1.Text = "Mã hợp đồng: ";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.FromArgb(255, 230, 230);
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(lblTitle, 0, 0);
            tableLayoutPanel2.Controls.Add(tlpInputArea, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel1, 0, 2);
            tableLayoutPanel2.Controls.Add(dgvHopDong, 0, 3);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 4;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 11F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tableLayoutPanel2.Size = new Size(1317, 1038);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // dgvHopDong
            // 
            dgvHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHopDong.BackgroundColor = Color.White;
            dgvHopDong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHopDong.Dock = DockStyle.Fill;
            dgvHopDong.Location = new Point(3, 469);
            dgvHopDong.Name = "dgvHopDong";
            dgvHopDong.ReadOnly = true;
            dgvHopDong.RowHeadersWidth = 82;
            dgvHopDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHopDong.Size = new Size(1311, 566);
            dgvHopDong.TabIndex = 3;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(tableLayoutPanel2);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1317, 1038);
            pnlContent.TabIndex = 7;
            // 
            // ucHopDong
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlContent);
            Name = "ucHopDong";
            Size = new Size(1317, 1038);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flpKetThucButton.ResumeLayout(false);
            tlpButtons.ResumeLayout(false);
            tlpMember.ResumeLayout(false);
            tlpMember.PerformLayout();
            tlpRoomInfoRight.ResumeLayout(false);
            tlpRoomInfoRight.PerformLayout();
            tlpInputArea.ResumeLayout(false);
            tlpRoomInfoLeft.ResumeLayout(false);
            tlpRoomInfoLeft.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHopDong).EndInit();
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtSoPhong;
        private TextBox txtTang;
        private TextBox txtToaNha;
        private TextBox txtGiaThue;
        private Label label9;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox txtTimKiem;
        private Button btnHienThi;
        private Button btnKetThuc;
        private Button btnCapNhat;
        private TableLayoutPanel tlpButtons;
        private Button btnThem;
        private Label txtGhiChuHopDong;
        private TableLayoutPanel tlpMember;
        private TextBox txtGhiChu;
        private DateTimePicker dtpNgayKy;
        private Label label7;
        private Label label6;
        private TableLayoutPanel tlpRoomInfoRight;
        private DateTimePicker dtpNgayHetHan;
        private ComboBox cboTrangThai;
        private Label label5;
        private ComboBox cboMaPhongTro;
        private ComboBox cboHoTen;
        private Label label3;
        private TextBox txtTienCoc;
        private Label label4;
        private TextBox txtMaHopDong;
        private Label lblTitle;
        private TableLayoutPanel tlpInputArea;
        private TableLayoutPanel tlpRoomInfoLeft;
        private Label label2;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel2;
        private DataGridView dgvHopDong;
        private Panel pnlContent;
        private FlowLayoutPanel flpKetThucButton;
        private Button btnInHopDong;
        private Button btnXuatExcel;
    }
}

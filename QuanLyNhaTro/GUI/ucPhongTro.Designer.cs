namespace QuanLyNhaTro.GUI
{
    partial class ucPhongTro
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
            btnHienThi = new Button();
            btnXoa = new Button();
            btnCapNhat = new Button();
            label8 = new Label();
            cboTrangThai = new ComboBox();
            tlpRoomInfoLeft = new TableLayoutPanel();
            txtSoPhong = new TextBox();
            label3 = new Label();
            txtTang = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtMaPhong = new TextBox();
            txtThanhVien = new TextBox();
            label11 = new Label();
            txtSoNguoiToiDa = new TextBox();
            label7 = new Label();
            label6 = new Label();
            txtGiaThue = new TextBox();
            label5 = new Label();
            tlpRoomInfoRight = new TableLayoutPanel();
            btnThem = new Button();
            txtMoTa = new TextBox();
            dgvPhongTro = new DataGridView();
            pnlContent = new Panel();
            tlpContent = new TableLayoutPanel();
            lblTitle = new Label();
            tlpInputArea = new TableLayoutPanel();
            tlpMember = new TableLayoutPanel();
            tlpButtons = new TableLayoutPanel();
            btnXuatExcel = new Button();
            tableLayoutPanel1.SuspendLayout();
            tlpRoomInfoLeft.SuspendLayout();
            tlpRoomInfoRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhongTro).BeginInit();
            pnlContent.SuspendLayout();
            tlpContent.SuspendLayout();
            tlpInputArea.SuspendLayout();
            tlpMember.SuspendLayout();
            tlpButtons.SuspendLayout();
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
            label9.Size = new Size(98, 45);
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
            tableLayoutPanel1.Location = new Point(3, 293);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1331, 53);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.Dock = DockStyle.Fill;
            txtTimKiem.Location = new Point(110, 8);
            txtTimKiem.Margin = new Padding(4, 8, 10, 8);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(318, 39);
            txtTimKiem.TabIndex = 2;
            // 
            // btnHienThi
            // 
            btnHienThi.BackColor = Color.FromArgb(125, 167, 217);
            btnHienThi.Dock = DockStyle.Fill;
            btnHienThi.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHienThi.Location = new Point(4, 141);
            btnHienThi.Margin = new Padding(4, 6, 4, 6);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(200, 33);
            btnHienThi.TabIndex = 3;
            btnHienThi.Text = "Hiển thị ";
            btnHienThi.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(217, 108, 108);
            btnXoa.Dock = DockStyle.Fill;
            btnXoa.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(4, 96);
            btnXoa.Margin = new Padding(4, 6, 4, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(200, 33);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa ";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(217, 164, 65);
            btnCapNhat.Dock = DockStyle.Fill;
            btnCapNhat.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapNhat.Location = new Point(4, 51);
            btnCapNhat.Margin = new Padding(4, 6, 4, 6);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(200, 33);
            btnCapNhat.TabIndex = 1;
            btnCapNhat.Text = "Cập nhật ";
            btnCapNhat.UseVisualStyleBackColor = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(4, 4);
            label8.Margin = new Padding(4);
            label8.Name = "label8";
            label8.Size = new Size(252, 23);
            label8.TabIndex = 10;
            label8.Text = "Mô tả:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.Dock = DockStyle.Fill;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(188, 62);
            cboTrangThai.Margin = new Padding(4, 6, 10, 6);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(315, 40);
            cboTrangThai.TabIndex = 4;
            // 
            // tlpRoomInfoLeft
            // 
            tlpRoomInfoLeft.ColumnCount = 2;
            tlpRoomInfoLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpRoomInfoLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpRoomInfoLeft.Controls.Add(txtSoPhong, 1, 2);
            tlpRoomInfoLeft.Controls.Add(label3, 0, 2);
            tlpRoomInfoLeft.Controls.Add(txtTang, 1, 1);
            tlpRoomInfoLeft.Controls.Add(label2, 0, 1);
            tlpRoomInfoLeft.Controls.Add(label1, 0, 0);
            tlpRoomInfoLeft.Controls.Add(txtMaPhong, 1, 0);
            tlpRoomInfoLeft.Dock = DockStyle.Fill;
            tlpRoomInfoLeft.Location = new Point(3, 3);
            tlpRoomInfoLeft.Name = "tlpRoomInfoLeft";
            tlpRoomInfoLeft.RowCount = 3;
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoLeft.Size = new Size(326, 227);
            tlpRoomInfoLeft.TabIndex = 0;
            // 
            // txtSoPhong
            // 
            txtSoPhong.BorderStyle = BorderStyle.FixedSingle;
            txtSoPhong.Dock = DockStyle.Fill;
            txtSoPhong.Location = new Point(118, 156);
            txtSoPhong.Margin = new Padding(4, 6, 10, 6);
            txtSoPhong.Name = "txtSoPhong";
            txtSoPhong.Size = new Size(198, 39);
            txtSoPhong.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 154);
            label3.Margin = new Padding(4);
            label3.Name = "label3";
            label3.Size = new Size(106, 69);
            label3.TabIndex = 10;
            label3.Text = "Số phòng: ";
            // 
            // txtTang
            // 
            txtTang.BorderStyle = BorderStyle.FixedSingle;
            txtTang.Dock = DockStyle.Fill;
            txtTang.Location = new Point(118, 81);
            txtTang.Margin = new Padding(4, 6, 10, 6);
            txtTang.Name = "txtTang";
            txtTang.Size = new Size(198, 39);
            txtTang.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(4, 79);
            label2.Margin = new Padding(4);
            label2.Name = "label2";
            label2.Size = new Size(106, 67);
            label2.TabIndex = 8;
            label2.Text = "Tầng: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(4, 4);
            label1.Margin = new Padding(4);
            label1.Name = "label1";
            label1.Size = new Size(106, 67);
            label1.TabIndex = 0;
            label1.Text = "Mã phòng trọ: ";
            // 
            // txtMaPhong
            // 
            txtMaPhong.BorderStyle = BorderStyle.FixedSingle;
            txtMaPhong.Dock = DockStyle.Fill;
            txtMaPhong.Location = new Point(118, 6);
            txtMaPhong.Margin = new Padding(4, 6, 10, 6);
            txtMaPhong.Name = "txtMaPhong";
            txtMaPhong.Size = new Size(198, 39);
            txtMaPhong.TabIndex = 1;
            // 
            // txtThanhVien
            // 
            txtThanhVien.BorderStyle = BorderStyle.FixedSingle;
            txtThanhVien.Dock = DockStyle.Fill;
            txtThanhVien.Location = new Point(188, 174);
            txtThanhVien.Margin = new Padding(4, 6, 10, 6);
            txtThanhVien.Multiline = true;
            txtThanhVien.Name = "txtThanhVien";
            txtThanhVien.Size = new Size(315, 47);
            txtThanhVien.TabIndex = 10;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(4, 172);
            label11.Margin = new Padding(4);
            label11.Name = "label11";
            label11.Size = new Size(176, 51);
            label11.TabIndex = 9;
            label11.Text = "Tên thành viên phòng:";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSoNguoiToiDa
            // 
            txtSoNguoiToiDa.BorderStyle = BorderStyle.FixedSingle;
            txtSoNguoiToiDa.Dock = DockStyle.Fill;
            txtSoNguoiToiDa.Location = new Point(188, 118);
            txtSoNguoiToiDa.Margin = new Padding(4, 6, 10, 6);
            txtSoNguoiToiDa.Name = "txtSoNguoiToiDa";
            txtSoNguoiToiDa.Size = new Size(315, 39);
            txtSoNguoiToiDa.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(4, 116);
            label7.Margin = new Padding(4);
            label7.Name = "label7";
            label7.Size = new Size(176, 48);
            label7.TabIndex = 7;
            label7.Text = "Số người tối đa: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(4, 60);
            label6.Margin = new Padding(4);
            label6.Name = "label6";
            label6.Size = new Size(176, 48);
            label6.TabIndex = 3;
            label6.Text = "Trạng thái phòng: ";
            // 
            // txtGiaThue
            // 
            txtGiaThue.BorderStyle = BorderStyle.FixedSingle;
            txtGiaThue.Dock = DockStyle.Fill;
            txtGiaThue.Location = new Point(188, 6);
            txtGiaThue.Margin = new Padding(4, 6, 10, 6);
            txtGiaThue.Name = "txtGiaThue";
            txtGiaThue.Size = new Size(315, 39);
            txtGiaThue.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 4);
            label5.Margin = new Padding(4);
            label5.Name = "label5";
            label5.Size = new Size(176, 48);
            label5.TabIndex = 1;
            label5.Text = "Giá thuê:";
            // 
            // tlpRoomInfoRight
            // 
            tlpRoomInfoRight.ColumnCount = 2;
            tlpRoomInfoRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpRoomInfoRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpRoomInfoRight.Controls.Add(txtThanhVien, 1, 3);
            tlpRoomInfoRight.Controls.Add(label11, 0, 3);
            tlpRoomInfoRight.Controls.Add(txtSoNguoiToiDa, 1, 2);
            tlpRoomInfoRight.Controls.Add(label7, 0, 2);
            tlpRoomInfoRight.Controls.Add(label6, 0, 1);
            tlpRoomInfoRight.Controls.Add(txtGiaThue, 1, 0);
            tlpRoomInfoRight.Controls.Add(label5, 0, 0);
            tlpRoomInfoRight.Controls.Add(cboTrangThai, 1, 1);
            tlpRoomInfoRight.Dock = DockStyle.Fill;
            tlpRoomInfoRight.Location = new Point(335, 3);
            tlpRoomInfoRight.Name = "tlpRoomInfoRight";
            tlpRoomInfoRight.RowCount = 4;
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpRoomInfoRight.Size = new Size(513, 227);
            tlpRoomInfoRight.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(127, 183, 126);
            btnThem.Dock = DockStyle.Fill;
            btnThem.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(4, 6);
            btnThem.Margin = new Padding(4, 6, 4, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(200, 33);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click_1;
            // 
            // txtMoTa
            // 
            txtMoTa.BorderStyle = BorderStyle.FixedSingle;
            txtMoTa.Dock = DockStyle.Fill;
            txtMoTa.Location = new Point(4, 37);
            txtMoTa.Margin = new Padding(4, 6, 10, 6);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(246, 91);
            txtMoTa.TabIndex = 9;
            // 
            // dgvPhongTro
            // 
            dgvPhongTro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhongTro.BackgroundColor = Color.White;
            dgvPhongTro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhongTro.Dock = DockStyle.Fill;
            dgvPhongTro.Location = new Point(3, 352);
            dgvPhongTro.Name = "dgvPhongTro";
            dgvPhongTro.ReadOnly = true;
            dgvPhongTro.RowHeadersWidth = 82;
            dgvPhongTro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhongTro.Size = new Size(1331, 500);
            dgvPhongTro.TabIndex = 3;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(tlpContent);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1337, 855);
            pnlContent.TabIndex = 5;
            // 
            // tlpContent
            // 
            tlpContent.ColumnCount = 1;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContent.Controls.Add(lblTitle, 0, 0);
            tlpContent.Controls.Add(tlpInputArea, 0, 1);
            tlpContent.Controls.Add(tableLayoutPanel1, 0, 2);
            tlpContent.Controls.Add(dgvPhongTro, 0, 3);
            tlpContent.Dock = DockStyle.Fill;
            tlpContent.Location = new Point(0, 0);
            tlpContent.Name = "tlpContent";
            tlpContent.RowCount = 4;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 6F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 7F));
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 59F));
            tlpContent.Size = new Size(1337, 855);
            tlpContent.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1331, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "DANH SÁCH PHÒNG";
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
            tlpInputArea.Location = new Point(3, 54);
            tlpInputArea.Name = "tlpInputArea";
            tlpInputArea.RowCount = 1;
            tlpInputArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInputArea.Size = new Size(1331, 233);
            tlpInputArea.TabIndex = 1;
            // 
            // tlpMember
            // 
            tlpMember.ColumnCount = 1;
            tlpMember.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMember.Controls.Add(label8, 0, 0);
            tlpMember.Controls.Add(txtMoTa, 0, 1);
            tlpMember.Dock = DockStyle.Fill;
            tlpMember.Location = new Point(854, 3);
            tlpMember.Name = "tlpMember";
            tlpMember.RowCount = 4;
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpMember.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpMember.Size = new Size(260, 227);
            tlpMember.TabIndex = 2;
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
            tlpButtons.Location = new Point(1120, 3);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.RowCount = 5;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.Size = new Size(208, 227);
            tlpButtons.TabIndex = 3;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.FromArgb(95, 173, 119);
            btnXuatExcel.Dock = DockStyle.Fill;
            btnXuatExcel.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatExcel.Location = new Point(4, 186);
            btnXuatExcel.Margin = new Padding(4, 6, 4, 6);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(200, 35);
            btnXuatExcel.TabIndex = 4;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // ucPhongTro
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlContent);
            Name = "ucPhongTro";
            Size = new Size(1337, 855);
            Load += ucPhongTro_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tlpRoomInfoLeft.ResumeLayout(false);
            tlpRoomInfoLeft.PerformLayout();
            tlpRoomInfoRight.ResumeLayout(false);
            tlpRoomInfoRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhongTro).EndInit();
            pnlContent.ResumeLayout(false);
            tlpContent.ResumeLayout(false);
            tlpContent.PerformLayout();
            tlpInputArea.ResumeLayout(false);
            tlpMember.ResumeLayout(false);
            tlpMember.PerformLayout();
            tlpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label9;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox txtTimKiem;
        private Button btnHienThi;
        private Button btnXoa;
        private Button btnCapNhat;
        private Label label8;
        private ComboBox cboTrangThai;
        private TableLayoutPanel tlpRoomInfoLeft;
        private Label label1;
        private TextBox txtMaPhong;
        private TextBox txtThanhVien;
        private Label label11;
        private TextBox txtSoNguoiToiDa;
        private Label label7;
        private Label label6;
        private TextBox txtGiaThue;
        private Label label5;
        private TableLayoutPanel tlpRoomInfoRight;
        private Button btnThem;
        private TextBox txtMoTa;
        private DataGridView dgvPhongTro;
        private Panel pnlContent;
        private TableLayoutPanel tlpContent;
        private Label lblTitle;
        private TableLayoutPanel tlpInputArea;
        private TableLayoutPanel tlpMember;
        private TableLayoutPanel tlpButtons;
        private TextBox txtSoPhong;
        private Label label3;
        private TextBox txtTang;
        private Label label2;
        private Button btnXuatExcel;
    }
}

namespace QuanLyNhaTro.GUI
{
    partial class ucChiTiet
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            btnInHoaDon = new Button();
            tlpMain = new TableLayoutPanel();
            lblTieuDe = new Label();
            tlpThongTin = new TableLayoutPanel();
            lblTrangThai = new Label();
            lblNgayLap = new Label();
            lblHoaDonThang = new Label();
            lblMaPhong = new Label();
            lblMaHoaDon = new Label();
            dgvChiTiet = new DataGridView();
            colSTT = new DataGridViewTextBoxColumn();
            colTenKhoanThu = new DataGridViewTextBoxColumn();
            colSoTien = new DataGridViewTextBoxColumn();
            lblTongTien = new Label();
            flpButton = new FlowLayoutPanel();
            btnHuyBo = new Button();
            tlpMain.SuspendLayout();
            tlpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            flpButton.SuspendLayout();
            SuspendLayout();
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.BackColor = Color.Red;
            btnInHoaDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInHoaDon.Location = new Point(417, 13);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(248, 73);
            btnInHoaDon.TabIndex = 1;
            btnInHoaDon.Text = "In hóa đơn";
            btnInHoaDon.UseVisualStyleBackColor = false;
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.MistyRose;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(lblTieuDe, 0, 0);
            tlpMain.Controls.Add(tlpThongTin, 0, 1);
            tlpMain.Controls.Add(dgvChiTiet, 0, 2);
            tlpMain.Controls.Add(lblTongTien, 0, 3);
            tlpMain.Controls.Add(flpButton, 0, 4);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(30, 10, 30, 20);
            tlpMain.RowCount = 5;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 335F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpMain.Size = new Size(1008, 778);
            tlpMain.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(33, 10);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(942, 80);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "HÓA ĐƠN THU TIỀN PHÒNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpThongTin
            // 
            tlpThongTin.ColumnCount = 2;
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpThongTin.Controls.Add(lblTrangThai, 0, 2);
            tlpThongTin.Controls.Add(lblNgayLap, 1, 1);
            tlpThongTin.Controls.Add(lblHoaDonThang, 0, 1);
            tlpThongTin.Controls.Add(lblMaPhong, 1, 0);
            tlpThongTin.Controls.Add(lblMaHoaDon, 0, 0);
            tlpThongTin.Dock = DockStyle.Fill;
            tlpThongTin.Location = new Point(33, 93);
            tlpThongTin.Name = "tlpThongTin";
            tlpThongTin.RowCount = 3;
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tlpThongTin.Size = new Size(942, 129);
            tlpThongTin.TabIndex = 1;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Dock = DockStyle.Fill;
            lblTrangThai.Font = new Font("Segoe UI", 12F);
            lblTrangThai.Location = new Point(3, 84);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Padding = new Padding(10, 0, 0, 0);
            lblTrangThai.Size = new Size(465, 45);
            lblTrangThai.TabIndex = 4;
            lblTrangThai.Text = "Trạng thái: ";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNgayLap
            // 
            lblNgayLap.Dock = DockStyle.Fill;
            lblNgayLap.Font = new Font("Segoe UI", 12F);
            lblNgayLap.Location = new Point(474, 42);
            lblNgayLap.Name = "lblNgayLap";
            lblNgayLap.Padding = new Padding(10, 0, 0, 0);
            lblNgayLap.Size = new Size(465, 42);
            lblNgayLap.TabIndex = 3;
            lblNgayLap.Text = "Ngày lập:";
            lblNgayLap.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHoaDonThang
            // 
            lblHoaDonThang.Dock = DockStyle.Fill;
            lblHoaDonThang.Font = new Font("Segoe UI", 12F);
            lblHoaDonThang.Location = new Point(3, 42);
            lblHoaDonThang.Name = "lblHoaDonThang";
            lblHoaDonThang.Padding = new Padding(10, 0, 0, 0);
            lblHoaDonThang.Size = new Size(465, 42);
            lblHoaDonThang.TabIndex = 2;
            lblHoaDonThang.Text = "Hóa đơn tháng:";
            lblHoaDonThang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMaPhong
            // 
            lblMaPhong.Dock = DockStyle.Fill;
            lblMaPhong.Font = new Font("Segoe UI", 12F);
            lblMaPhong.Location = new Point(474, 0);
            lblMaPhong.Name = "lblMaPhong";
            lblMaPhong.Padding = new Padding(10, 0, 0, 0);
            lblMaPhong.Size = new Size(465, 42);
            lblMaPhong.TabIndex = 1;
            lblMaPhong.Text = "Mã phòng:";
            lblMaPhong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMaHoaDon
            // 
            lblMaHoaDon.Dock = DockStyle.Fill;
            lblMaHoaDon.Font = new Font("Segoe UI", 12F);
            lblMaHoaDon.Location = new Point(3, 0);
            lblMaHoaDon.Name = "lblMaHoaDon";
            lblMaHoaDon.Padding = new Padding(10, 0, 0, 0);
            lblMaHoaDon.Size = new Size(465, 42);
            lblMaHoaDon.TabIndex = 0;
            lblMaHoaDon.Text = "Mã hóa đơn:";
            lblMaHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.ColumnHeadersHeight = 46;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colSTT, colTenKhoanThu, colSoTien });
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Location = new Point(33, 228);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 82;
            dgvChiTiet.ScrollBars = ScrollBars.None;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(942, 329);
            dgvChiTiet.TabIndex = 2;
            // 
            // colSTT
            // 
            colSTT.DataPropertyName = "STT";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSTT.DefaultCellStyle = dataGridViewCellStyle1;
            colSTT.FillWeight = 15F;
            colSTT.HeaderText = "STT";
            colSTT.MinimumWidth = 10;
            colSTT.Name = "colSTT";
            colSTT.ReadOnly = true;
            // 
            // colTenKhoanThu
            // 
            colTenKhoanThu.DataPropertyName = "TenKhoanThu";
            colTenKhoanThu.FillWeight = 55F;
            colTenKhoanThu.HeaderText = "Khoản thu";
            colTenKhoanThu.MinimumWidth = 10;
            colTenKhoanThu.Name = "colTenKhoanThu";
            colTenKhoanThu.ReadOnly = true;
            // 
            // colSoTien
            // 
            colSoTien.DataPropertyName = "SoTien";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N0";
            dataGridViewCellStyle2.NullValue = "N0";
            colSoTien.DefaultCellStyle = dataGridViewCellStyle2;
            colSoTien.FillWeight = 30F;
            colSoTien.HeaderText = "Số tiền";
            colSoTien.MinimumWidth = 10;
            colSoTien.Name = "colSoTien";
            colSoTien.ReadOnly = true;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Dock = DockStyle.Bottom;
            lblTongTien.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.DarkRed;
            lblTongTien.Location = new Point(33, 566);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Padding = new Padding(0, 0, 20, 0);
            lblTongTien.Size = new Size(942, 59);
            lblTongTien.TabIndex = 3;
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpButton
            // 
            flpButton.Controls.Add(btnHuyBo);
            flpButton.Controls.Add(btnInHoaDon);
            flpButton.Dock = DockStyle.Fill;
            flpButton.FlowDirection = FlowDirection.RightToLeft;
            flpButton.Location = new Point(33, 628);
            flpButton.Name = "flpButton";
            flpButton.Padding = new Padding(0, 10, 20, 0);
            flpButton.Size = new Size(942, 127);
            flpButton.TabIndex = 4;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuyBo.Location = new Point(671, 13);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(248, 73);
            btnHuyBo.TabIndex = 0;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            // 
            // ucChiTiet
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tlpMain);
            Name = "ucChiTiet";
            Size = new Size(1008, 778);
            tlpMain.ResumeLayout(false);
            tlpMain.PerformLayout();
            tlpThongTin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            flpButton.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnInHoaDon;
        private TableLayoutPanel tlpMain;
        private Label lblTieuDe;
        private TableLayoutPanel tlpThongTin;
        private Label lblNgayLap;
        private Label lblHoaDonThang;
        private Label lblMaPhong;
        private Label lblMaHoaDon;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colSTT;
        private DataGridViewTextBoxColumn colTenKhoanThu;
        private DataGridViewTextBoxColumn colSoTien;
        private Label lblTongTien;
        private FlowLayoutPanel flpButton;
        private Button btnHuyBo;
        private Label lblTrangThai;
    }
}

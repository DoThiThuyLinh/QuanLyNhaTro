namespace QuanLyNhaTro.GUI
{
    partial class ucKetThucHopDong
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
            tlpKetThucMain = new TableLayoutPanel();
            grbXuLyTienCoc = new GroupBox();
            tlpXuLyTienCoc = new TableLayoutPanel();
            dtpNgayKetThuc = new DateTimePicker();
            cboTrangThaiCoc = new ComboBox();
            txtLyDoKhauTru = new TextBox();
            label8 = new Label();
            txtTienKhauTru = new TextBox();
            label9 = new Label();
            txtTienBoiThuongThem = new TextBox();
            label10 = new Label();
            label11 = new Label();
            txtTienHoanLai = new TextBox();
            label12 = new Label();
            label13 = new Label();
            label1 = new Label();
            grbThongTinHopDong = new GroupBox();
            tlpThongTinHopDong = new TableLayoutPanel();
            txtNgayHetHanKT = new TextBox();
            label7 = new Label();
            txtMaPhongKT = new TextBox();
            label6 = new Label();
            txtNgayKyKT = new TextBox();
            label5 = new Label();
            txtTenKhachKT = new TextBox();
            label4 = new Label();
            txtTienCocKT = new TextBox();
            label3 = new Label();
            txtMaHopDongKT = new TextBox();
            label2 = new Label();
            flpKetThucButton = new FlowLayoutPanel();
            btnXacNhanKetThuc = new Button();
            btnQuayLaiHopDong = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            tlpKetThucMain.SuspendLayout();
            grbXuLyTienCoc.SuspendLayout();
            tlpXuLyTienCoc.SuspendLayout();
            grbThongTinHopDong.SuspendLayout();
            tlpThongTinHopDong.SuspendLayout();
            flpKetThucButton.SuspendLayout();
            SuspendLayout();
            // 
            // tlpKetThucMain
            // 
            tlpKetThucMain.BackColor = Color.MistyRose;
            tlpKetThucMain.ColumnCount = 1;
            tlpKetThucMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpKetThucMain.Controls.Add(grbXuLyTienCoc, 0, 2);
            tlpKetThucMain.Controls.Add(label1, 0, 0);
            tlpKetThucMain.Controls.Add(grbThongTinHopDong, 0, 1);
            tlpKetThucMain.Controls.Add(flpKetThucButton, 0, 3);
            tlpKetThucMain.Dock = DockStyle.Fill;
            tlpKetThucMain.Location = new Point(0, 0);
            tlpKetThucMain.Name = "tlpKetThucMain";
            tlpKetThucMain.Padding = new Padding(20, 15, 20, 15);
            tlpKetThucMain.RowCount = 5;
            tlpKetThucMain.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tlpKetThucMain.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlpKetThucMain.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlpKetThucMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tlpKetThucMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tlpKetThucMain.Size = new Size(1485, 984);
            tlpKetThucMain.TabIndex = 0;
            // 
            // grbXuLyTienCoc
            // 
            grbXuLyTienCoc.Controls.Add(tlpXuLyTienCoc);
            grbXuLyTienCoc.Dock = DockStyle.Fill;
            grbXuLyTienCoc.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbXuLyTienCoc.Location = new Point(23, 351);
            grbXuLyTienCoc.Name = "grbXuLyTienCoc";
            grbXuLyTienCoc.Size = new Size(1439, 327);
            grbXuLyTienCoc.TabIndex = 2;
            grbXuLyTienCoc.TabStop = false;
            grbXuLyTienCoc.Text = "Xử lý tiền cọc";
            // 
            // tlpXuLyTienCoc
            // 
            tlpXuLyTienCoc.ColumnCount = 4;
            tlpXuLyTienCoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpXuLyTienCoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpXuLyTienCoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpXuLyTienCoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpXuLyTienCoc.Controls.Add(dtpNgayKetThuc, 1, 0);
            tlpXuLyTienCoc.Controls.Add(cboTrangThaiCoc, 1, 1);
            tlpXuLyTienCoc.Controls.Add(txtLyDoKhauTru, 3, 2);
            tlpXuLyTienCoc.Controls.Add(label8, 2, 2);
            tlpXuLyTienCoc.Controls.Add(txtTienKhauTru, 1, 2);
            tlpXuLyTienCoc.Controls.Add(label9, 0, 2);
            tlpXuLyTienCoc.Controls.Add(txtTienBoiThuongThem, 3, 1);
            tlpXuLyTienCoc.Controls.Add(label10, 2, 1);
            tlpXuLyTienCoc.Controls.Add(label11, 0, 1);
            tlpXuLyTienCoc.Controls.Add(txtTienHoanLai, 3, 0);
            tlpXuLyTienCoc.Controls.Add(label12, 2, 0);
            tlpXuLyTienCoc.Controls.Add(label13, 0, 0);
            tlpXuLyTienCoc.Dock = DockStyle.Fill;
            tlpXuLyTienCoc.Location = new Point(3, 39);
            tlpXuLyTienCoc.Name = "tlpXuLyTienCoc";
            tlpXuLyTienCoc.Padding = new Padding(10, 8, 10, 8);
            tlpXuLyTienCoc.RowCount = 3;
            tlpXuLyTienCoc.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpXuLyTienCoc.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpXuLyTienCoc.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpXuLyTienCoc.Size = new Size(1433, 285);
            tlpXuLyTienCoc.TabIndex = 0;
            // 
            // dtpNgayKetThuc
            // 
            dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";
            dtpNgayKetThuc.Dock = DockStyle.Fill;
            dtpNgayKetThuc.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtpNgayKetThuc.Location = new Point(225, 14);
            dtpNgayKetThuc.Margin = new Padding(4, 6, 10, 6);
            dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            dtpNgayKetThuc.Size = new Size(480, 43);
            dtpNgayKetThuc.TabIndex = 15;
            // 
            // cboTrangThaiCoc
            // 
            cboTrangThaiCoc.Dock = DockStyle.Fill;
            cboTrangThaiCoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiCoc.FormattingEnabled = true;
            cboTrangThaiCoc.Location = new Point(225, 103);
            cboTrangThaiCoc.Margin = new Padding(4, 6, 10, 6);
            cboTrangThaiCoc.Name = "cboTrangThaiCoc";
            cboTrangThaiCoc.Size = new Size(480, 45);
            cboTrangThaiCoc.TabIndex = 14;
            // 
            // txtLyDoKhauTru
            // 
            txtLyDoKhauTru.BorderStyle = BorderStyle.FixedSingle;
            txtLyDoKhauTru.Dock = DockStyle.Fill;
            txtLyDoKhauTru.Location = new Point(930, 192);
            txtLyDoKhauTru.Margin = new Padding(4, 6, 10, 6);
            txtLyDoKhauTru.Multiline = true;
            txtLyDoKhauTru.Name = "txtLyDoKhauTru";
            txtLyDoKhauTru.Size = new Size(483, 79);
            txtLyDoKhauTru.TabIndex = 12;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(719, 190);
            label8.Margin = new Padding(4);
            label8.Name = "label8";
            label8.Size = new Size(203, 83);
            label8.TabIndex = 11;
            label8.Text = "Lý do khấu trừ:";
            // 
            // txtTienKhauTru
            // 
            txtTienKhauTru.BorderStyle = BorderStyle.FixedSingle;
            txtTienKhauTru.Location = new Point(225, 192);
            txtTienKhauTru.Margin = new Padding(4, 6, 10, 6);
            txtTienKhauTru.Name = "txtTienKhauTru";
            txtTienKhauTru.Size = new Size(480, 43);
            txtTienKhauTru.TabIndex = 10;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(14, 190);
            label9.Margin = new Padding(4);
            label9.Name = "label9";
            label9.Size = new Size(203, 83);
            label9.TabIndex = 9;
            label9.Text = "Tiền khấu trừ:";
            // 
            // txtTienBoiThuongThem
            // 
            txtTienBoiThuongThem.BorderStyle = BorderStyle.FixedSingle;
            txtTienBoiThuongThem.Dock = DockStyle.Fill;
            txtTienBoiThuongThem.Location = new Point(930, 103);
            txtTienBoiThuongThem.Margin = new Padding(4, 6, 10, 6);
            txtTienBoiThuongThem.Name = "txtTienBoiThuongThem";
            txtTienBoiThuongThem.Size = new Size(483, 43);
            txtTienBoiThuongThem.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Fill;
            label10.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(719, 101);
            label10.Margin = new Padding(4);
            label10.Name = "label10";
            label10.Size = new Size(203, 81);
            label10.TabIndex = 7;
            label10.Text = " Tiền bồi thường thêm: ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(14, 101);
            label11.Margin = new Padding(4);
            label11.Name = "label11";
            label11.Size = new Size(203, 81);
            label11.TabIndex = 5;
            label11.Text = "Trạng thái cọc:";
            // 
            // txtTienHoanLai
            // 
            txtTienHoanLai.BorderStyle = BorderStyle.FixedSingle;
            txtTienHoanLai.Location = new Point(930, 14);
            txtTienHoanLai.Margin = new Padding(4, 6, 10, 6);
            txtTienHoanLai.Name = "txtTienHoanLai";
            txtTienHoanLai.ReadOnly = true;
            txtTienHoanLai.Size = new Size(480, 43);
            txtTienHoanLai.TabIndex = 4;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Fill;
            label12.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(719, 12);
            label12.Margin = new Padding(4);
            label12.Name = "label12";
            label12.Size = new Size(203, 81);
            label12.TabIndex = 3;
            label12.Text = "Tiền hoàn lại:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Dock = DockStyle.Fill;
            label13.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(14, 12);
            label13.Margin = new Padding(4);
            label13.Name = "label13";
            label13.Size = new Size(203, 81);
            label13.TabIndex = 1;
            label13.Text = "Ngày kết thúc:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 15);
            label1.Name = "label1";
            label1.Size = new Size(1439, 95);
            label1.TabIndex = 0;
            label1.Text = "KẾT THÚC HỢP ĐỒNG";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grbThongTinHopDong
            // 
            grbThongTinHopDong.Controls.Add(tlpThongTinHopDong);
            grbThongTinHopDong.Dock = DockStyle.Fill;
            grbThongTinHopDong.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grbThongTinHopDong.Location = new Point(23, 113);
            grbThongTinHopDong.Name = "grbThongTinHopDong";
            grbThongTinHopDong.Size = new Size(1439, 232);
            grbThongTinHopDong.TabIndex = 1;
            grbThongTinHopDong.TabStop = false;
            grbThongTinHopDong.Text = "Thông tin hợp đồng";
            // 
            // tlpThongTinHopDong
            // 
            tlpThongTinHopDong.ColumnCount = 4;
            tlpThongTinHopDong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpThongTinHopDong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpThongTinHopDong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpThongTinHopDong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpThongTinHopDong.Controls.Add(txtNgayHetHanKT, 3, 2);
            tlpThongTinHopDong.Controls.Add(label7, 2, 2);
            tlpThongTinHopDong.Controls.Add(txtMaPhongKT, 1, 2);
            tlpThongTinHopDong.Controls.Add(label6, 0, 2);
            tlpThongTinHopDong.Controls.Add(txtNgayKyKT, 3, 1);
            tlpThongTinHopDong.Controls.Add(label5, 2, 1);
            tlpThongTinHopDong.Controls.Add(txtTenKhachKT, 1, 1);
            tlpThongTinHopDong.Controls.Add(label4, 0, 1);
            tlpThongTinHopDong.Controls.Add(txtTienCocKT, 3, 0);
            tlpThongTinHopDong.Controls.Add(label3, 2, 0);
            tlpThongTinHopDong.Controls.Add(txtMaHopDongKT, 1, 0);
            tlpThongTinHopDong.Controls.Add(label2, 0, 0);
            tlpThongTinHopDong.Dock = DockStyle.Fill;
            tlpThongTinHopDong.Location = new Point(3, 39);
            tlpThongTinHopDong.Name = "tlpThongTinHopDong";
            tlpThongTinHopDong.Padding = new Padding(10, 8, 10, 8);
            tlpThongTinHopDong.RowCount = 3;
            tlpThongTinHopDong.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpThongTinHopDong.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpThongTinHopDong.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpThongTinHopDong.Size = new Size(1433, 190);
            tlpThongTinHopDong.TabIndex = 0;
            // 
            // txtNgayHetHanKT
            // 
            txtNgayHetHanKT.BorderStyle = BorderStyle.FixedSingle;
            txtNgayHetHanKT.Location = new Point(930, 130);
            txtNgayHetHanKT.Margin = new Padding(4, 6, 10, 6);
            txtNgayHetHanKT.Name = "txtNgayHetHanKT";
            txtNgayHetHanKT.ReadOnly = true;
            txtNgayHetHanKT.Size = new Size(483, 43);
            txtNgayHetHanKT.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(719, 128);
            label7.Margin = new Padding(4);
            label7.Name = "label7";
            label7.Size = new Size(203, 50);
            label7.TabIndex = 11;
            label7.Text = "Ngày hết hạn:";
            // 
            // txtMaPhongKT
            // 
            txtMaPhongKT.BorderStyle = BorderStyle.FixedSingle;
            txtMaPhongKT.Location = new Point(225, 130);
            txtMaPhongKT.Margin = new Padding(4, 6, 10, 6);
            txtMaPhongKT.Name = "txtMaPhongKT";
            txtMaPhongKT.ReadOnly = true;
            txtMaPhongKT.Size = new Size(480, 43);
            txtMaPhongKT.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(14, 128);
            label6.Margin = new Padding(4);
            label6.Name = "label6";
            label6.Size = new Size(203, 50);
            label6.TabIndex = 9;
            label6.Text = "Mã phòng:";
            // 
            // txtNgayKyKT
            // 
            txtNgayKyKT.BorderStyle = BorderStyle.FixedSingle;
            txtNgayKyKT.Location = new Point(930, 72);
            txtNgayKyKT.Margin = new Padding(4, 6, 10, 6);
            txtNgayKyKT.Name = "txtNgayKyKT";
            txtNgayKyKT.ReadOnly = true;
            txtNgayKyKT.Size = new Size(483, 43);
            txtNgayKyKT.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(719, 70);
            label5.Margin = new Padding(4);
            label5.Name = "label5";
            label5.Size = new Size(203, 50);
            label5.TabIndex = 7;
            label5.Text = "Ngày ký:";
            // 
            // txtTenKhachKT
            // 
            txtTenKhachKT.BorderStyle = BorderStyle.FixedSingle;
            txtTenKhachKT.Location = new Point(225, 72);
            txtTenKhachKT.Margin = new Padding(4, 6, 10, 6);
            txtTenKhachKT.Name = "txtTenKhachKT";
            txtTenKhachKT.ReadOnly = true;
            txtTenKhachKT.Size = new Size(480, 43);
            txtTenKhachKT.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(14, 70);
            label4.Margin = new Padding(4);
            label4.Name = "label4";
            label4.Size = new Size(203, 50);
            label4.TabIndex = 5;
            label4.Text = "Khách thuê:";
            // 
            // txtTienCocKT
            // 
            txtTienCocKT.BorderStyle = BorderStyle.FixedSingle;
            txtTienCocKT.Location = new Point(930, 14);
            txtTienCocKT.Margin = new Padding(4, 6, 10, 6);
            txtTienCocKT.Name = "txtTienCocKT";
            txtTienCocKT.ReadOnly = true;
            txtTienCocKT.Size = new Size(480, 43);
            txtTienCocKT.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(719, 12);
            label3.Margin = new Padding(4);
            label3.Name = "label3";
            label3.Size = new Size(203, 50);
            label3.TabIndex = 3;
            label3.Text = "Tiền cọc:";
            // 
            // txtMaHopDongKT
            // 
            txtMaHopDongKT.BorderStyle = BorderStyle.FixedSingle;
            txtMaHopDongKT.Dock = DockStyle.Fill;
            txtMaHopDongKT.Location = new Point(225, 14);
            txtMaHopDongKT.Margin = new Padding(4, 6, 10, 6);
            txtMaHopDongKT.Name = "txtMaHopDongKT";
            txtMaHopDongKT.ReadOnly = true;
            txtMaHopDongKT.Size = new Size(480, 43);
            txtMaHopDongKT.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 12);
            label2.Margin = new Padding(4);
            label2.Name = "label2";
            label2.Size = new Size(203, 50);
            label2.TabIndex = 1;
            label2.Text = "Mã hợp đồng: ";
            // 
            // flpKetThucButton
            // 
            flpKetThucButton.Anchor = AnchorStyles.None;
            flpKetThucButton.Controls.Add(btnXacNhanKetThuc);
            flpKetThucButton.Controls.Add(btnQuayLaiHopDong);
            flpKetThucButton.Location = new Point(381, 684);
            flpKetThucButton.Name = "flpKetThucButton";
            flpKetThucButton.Padding = new Padding(0, 15, 10, 10);
            flpKetThucButton.Size = new Size(723, 137);
            flpKetThucButton.TabIndex = 3;
            // 
            // btnXacNhanKetThuc
            // 
            btnXacNhanKetThuc.BackColor = Color.FromArgb(183, 110, 121);
            btnXacNhanKetThuc.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXacNhanKetThuc.Location = new Point(8, 20);
            btnXacNhanKetThuc.Margin = new Padding(8, 5, 8, 5);
            btnXacNhanKetThuc.Name = "btnXacNhanKetThuc";
            btnXacNhanKetThuc.Size = new Size(332, 93);
            btnXacNhanKetThuc.TabIndex = 0;
            btnXacNhanKetThuc.Text = "Xác Nhận Kết Thúc";
            btnXacNhanKetThuc.UseVisualStyleBackColor = false;
            // 
            // btnQuayLaiHopDong
            // 
            btnQuayLaiHopDong.BackColor = Color.Tan;
            btnQuayLaiHopDong.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuayLaiHopDong.Location = new Point(356, 20);
            btnQuayLaiHopDong.Margin = new Padding(8, 5, 8, 5);
            btnQuayLaiHopDong.Name = "btnQuayLaiHopDong";
            btnQuayLaiHopDong.Size = new Size(337, 93);
            btnQuayLaiHopDong.TabIndex = 1;
            btnQuayLaiHopDong.Text = "Quay Lại";
            btnQuayLaiHopDong.UseVisualStyleBackColor = false;
            btnQuayLaiHopDong.Click += btnQuayLaiHopDong_Click;
            // 
            // ucKetThucHopDong
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tlpKetThucMain);
            Name = "ucKetThucHopDong";
            Size = new Size(1485, 984);
            tlpKetThucMain.ResumeLayout(false);
            tlpKetThucMain.PerformLayout();
            grbXuLyTienCoc.ResumeLayout(false);
            tlpXuLyTienCoc.ResumeLayout(false);
            tlpXuLyTienCoc.PerformLayout();
            grbThongTinHopDong.ResumeLayout(false);
            tlpThongTinHopDong.ResumeLayout(false);
            tlpThongTinHopDong.PerformLayout();
            flpKetThucButton.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKetThucMain;
        private Label label1;
        private GroupBox grbThongTinHopDong;
        private TableLayoutPanel tlpThongTinHopDong;
        private Label label2;
        private TextBox txtNgayHetHanKT;
        private Label label7;
        private TextBox txtMaPhongKT;
        private Label label6;
        private TextBox txtNgayKyKT;
        private Label label5;
        private TextBox txtTenKhachKT;
        private Label label4;
        private TextBox txtTienCocKT;
        private Label label3;
        private TextBox txtMaHopDongKT;
        private GroupBox grbXuLyTienCoc;
        private TableLayoutPanel tlpXuLyTienCoc;
        private TextBox txtLyDoKhauTru;
        private Label label8;
        private TextBox txtTienKhauTru;
        private Label label9;
        private TextBox txtTienBoiThuongThem;
        private Label label10;
        private Label label11;
        private TextBox txtTienHoanLai;
        private Label label12;
        private Label label13;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ComboBox cboTrangThaiCoc;
        private FlowLayoutPanel flpKetThucButton;
        private Button btnXacNhanKetThuc;
        private Button btnQuayLaiHopDong;
        private DateTimePicker dtpNgayKetThuc;
    }
}

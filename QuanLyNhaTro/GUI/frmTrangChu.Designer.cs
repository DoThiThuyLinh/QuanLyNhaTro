namespace QuanLyNhaTro.GUI
{
    partial class frmTrangChu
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTrangChu));
            tlpRoot = new TableLayoutPanel();
            pnlMenu = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnDangXuat = new Button();
            btnThongKe = new Button();
            btnHoaDon = new Button();
            btnDienNuoc = new Button();
            btnHopDong = new Button();
            btnKhachThue = new Button();
            picLogo = new PictureBox();
            btnPhongTro = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel1 = new Panel();
            pnlNoiDung = new TableLayoutPanel();
            tlpRoot.SuspendLayout();
            pnlMenu.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.BackColor = Color.White;
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tlpRoot.Controls.Add(pnlMenu, 0, 0);
            tlpRoot.Controls.Add(tableLayoutPanel2, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1356, 855);
            tlpRoot.TabIndex = 0;
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(tableLayoutPanel1);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(3, 3);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(265, 849);
            pnlMenu.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.MistyRose;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(btnDangXuat, 0, 7);
            tableLayoutPanel1.Controls.Add(btnThongKe, 0, 6);
            tableLayoutPanel1.Controls.Add(btnHoaDon, 0, 5);
            tableLayoutPanel1.Controls.Add(btnDienNuoc, 0, 4);
            tableLayoutPanel1.Controls.Add(btnHopDong, 0, 3);
            tableLayoutPanel1.Controls.Add(btnKhachThue, 0, 2);
            tableLayoutPanel1.Controls.Add(picLogo, 0, 0);
            tableLayoutPanel1.Controls.Add(btnPhongTro, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 10;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tableLayoutPanel1.Size = new Size(265, 849);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(255, 192, 192);
            btnDangXuat.Dock = DockStyle.Fill;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnDangXuat.Location = new Point(5, 610);
            btnDangXuat.Margin = new Padding(5);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(255, 57);
            btnDangXuat.TabIndex = 16;
            btnDangXuat.Text = "🚪➡️  Đăng Xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(255, 192, 192);
            btnThongKe.Dock = DockStyle.Fill;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnThongKe.Location = new Point(5, 543);
            btnThongKe.Margin = new Padding(5);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(255, 57);
            btnThongKe.TabIndex = 13;
            btnThongKe.Text = "📊  Thống Kê";
            btnThongKe.UseVisualStyleBackColor = false;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.FromArgb(255, 192, 192);
            btnHoaDon.Dock = DockStyle.Fill;
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnHoaDon.Location = new Point(5, 476);
            btnHoaDon.Margin = new Padding(5);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(255, 57);
            btnHoaDon.TabIndex = 12;
            btnHoaDon.Text = "\U0001f9fe  Hóa Đơn";
            btnHoaDon.UseVisualStyleBackColor = false;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnDienNuoc
            // 
            btnDienNuoc.BackColor = Color.FromArgb(255, 192, 192);
            btnDienNuoc.Dock = DockStyle.Fill;
            btnDienNuoc.FlatStyle = FlatStyle.Flat;
            btnDienNuoc.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnDienNuoc.Location = new Point(5, 409);
            btnDienNuoc.Margin = new Padding(5);
            btnDienNuoc.Name = "btnDienNuoc";
            btnDienNuoc.Size = new Size(255, 57);
            btnDienNuoc.TabIndex = 11;
            btnDienNuoc.Text = "⚡💧  Điện Nước";
            btnDienNuoc.UseVisualStyleBackColor = false;
            btnDienNuoc.Click += btnDienNuoc_Click;
            // 
            // btnHopDong
            // 
            btnHopDong.BackColor = Color.FromArgb(255, 192, 192);
            btnHopDong.Dock = DockStyle.Fill;
            btnHopDong.FlatStyle = FlatStyle.Flat;
            btnHopDong.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnHopDong.Location = new Point(5, 342);
            btnHopDong.Margin = new Padding(5);
            btnHopDong.Name = "btnHopDong";
            btnHopDong.Size = new Size(255, 57);
            btnHopDong.TabIndex = 10;
            btnHopDong.Text = "📝  Hợp Đồng";
            btnHopDong.UseVisualStyleBackColor = false;
            btnHopDong.Click += btnHopDong_Click;
            // 
            // btnKhachThue
            // 
            btnKhachThue.BackColor = Color.FromArgb(255, 192, 192);
            btnKhachThue.Dock = DockStyle.Fill;
            btnKhachThue.FlatStyle = FlatStyle.Flat;
            btnKhachThue.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnKhachThue.Location = new Point(5, 275);
            btnKhachThue.Margin = new Padding(5);
            btnKhachThue.Name = "btnKhachThue";
            btnKhachThue.Size = new Size(255, 57);
            btnKhachThue.TabIndex = 9;
            btnKhachThue.Text = "👤  Khách Thuê";
            btnKhachThue.UseVisualStyleBackColor = false;
            btnKhachThue.Click += btnKhachThue_Click;
            // 
            // picLogo
            // 
            picLogo.Dock = DockStyle.Fill;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(3, 3);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(259, 197);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // btnPhongTro
            // 
            btnPhongTro.BackColor = Color.FromArgb(255, 192, 192);
            btnPhongTro.Dock = DockStyle.Fill;
            btnPhongTro.FlatStyle = FlatStyle.Flat;
            btnPhongTro.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold);
            btnPhongTro.Location = new Point(5, 208);
            btnPhongTro.Margin = new Padding(5);
            btnPhongTro.Name = "btnPhongTro";
            btnPhongTro.Size = new Size(255, 57);
            btnPhongTro.TabIndex = 1;
            btnPhongTro.Text = "🏠  Phòng Trọ";
            btnPhongTro.UseVisualStyleBackColor = false;
            btnPhongTro.Click += btnPhongTro_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.FromArgb(255, 230, 230);
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(panel1, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(274, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(1079, 849);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(pnlNoiDung);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1073, 843);
            panel1.TabIndex = 0;
            // 
            // pnlNoiDung
            // 
            pnlNoiDung.ColumnCount = 1;
            pnlNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(0, 0);
            pnlNoiDung.Margin = new Padding(0);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.RowCount = 1;
            pnlNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 52.63158F));
            pnlNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 47.36842F));
            pnlNoiDung.Size = new Size(1073, 843);
            pnlNoiDung.TabIndex = 0;
            // 
            // frmTrangChu
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1356, 855);
            Controls.Add(tlpRoot);
            Name = "frmTrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Phần Mềm Xây Dựng Quản Lý Nhà Trọ Hương Dũng";
            Load += frmTrangChu_Load;
            tlpRoot.ResumeLayout(false);
            pnlMenu.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private Panel pnlMenu;
        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox picLogo;
        private Button btnThongKe;
        private Button btnHoaDon;
        private Button btnDienNuoc;
        private Button btnHopDong;
        private Button btnKhachThue;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel1;
        private TableLayoutPanel pnlNoiDung;
        private Button btnPhongTro;
        private Button btnDangXuat;
    }
}
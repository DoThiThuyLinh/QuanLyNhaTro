namespace QuanLyNhaTro.GUI
{
    partial class frmDangKy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDangKy));
            lblDaCoTaiKhoan = new Label();
            lblTaiDay = new Label();
            lblDieuKienMatKhau = new Label();
            btnDangKy = new Button();
            flpLoginLink = new FlowLayoutPanel();
            llblDangNhap = new LinkLabel();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            tlpTenDangNhap = new TableLayoutPanel();
            label1 = new Label();
            pnlTitle = new Panel();
            lblEmail = new Label();
            txtMatKhau = new TextBox();
            txtEmail = new TextBox();
            lblMatKhau = new Label();
            tplMatKhau = new TableLayoutPanel();
            lblXacNhan = new Label();
            txtXacNhanMatKhau = new TextBox();
            tplXacNhan = new TableLayoutPanel();
            tlpRegisterContent = new TableLayoutPanel();
            tplEmail = new TableLayoutPanel();
            pnlRegister = new Panel();
            picDangKy = new PictureBox();
            pnlImage = new Panel();
            tlpRegisterRoot = new TableLayoutPanel();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            flpLoginLink.SuspendLayout();
            tlpTenDangNhap.SuspendLayout();
            pnlTitle.SuspendLayout();
            tplMatKhau.SuspendLayout();
            tplXacNhan.SuspendLayout();
            tlpRegisterContent.SuspendLayout();
            tplEmail.SuspendLayout();
            pnlRegister.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDangKy).BeginInit();
            pnlImage.SuspendLayout();
            tlpRegisterRoot.SuspendLayout();
            SuspendLayout();
            // 
            // lblDaCoTaiKhoan
            // 
            lblDaCoTaiKhoan.AutoSize = true;
            lblDaCoTaiKhoan.Location = new Point(80, 0);
            lblDaCoTaiKhoan.Margin = new Padding(0, 0, 3, 0);
            lblDaCoTaiKhoan.Name = "lblDaCoTaiKhoan";
            lblDaCoTaiKhoan.Size = new Size(217, 30);
            lblDaCoTaiKhoan.TabIndex = 0;
            lblDaCoTaiKhoan.Text = "Bạn đã có tài khoản?";
            // 
            // lblTaiDay
            // 
            lblTaiDay.AutoSize = true;
            lblTaiDay.Location = new Point(465, 0);
            lblTaiDay.Name = "lblTaiDay";
            lblTaiDay.Size = new Size(79, 30);
            lblTaiDay.TabIndex = 2;
            lblTaiDay.Text = "tại đây";
            // 
            // lblDieuKienMatKhau
            // 
            lblDieuKienMatKhau.AutoSize = true;
            lblDieuKienMatKhau.Dock = DockStyle.Fill;
            lblDieuKienMatKhau.Font = new Font("Segoe UI", 7.875F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDieuKienMatKhau.ForeColor = Color.DimGray;
            lblDieuKienMatKhau.Location = new Point(3, 508);
            lblDieuKienMatKhau.Name = "lblDieuKienMatKhau";
            lblDieuKienMatKhau.Size = new Size(746, 98);
            lblDieuKienMatKhau.TabIndex = 5;
            lblDieuKienMatKhau.Text = "* Mật khẩu tối thiểu 6 ký tự\r\n* Chứa ít nhất 1 ký tự viết hoa\r\n* Hoặc chứa ít nhất 1 ký tự số\r\n";
            // 
            // btnDangKy
            // 
            btnDangKy.BackColor = Color.SkyBlue;
            btnDangKy.Dock = DockStyle.Fill;
            btnDangKy.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(150, 626);
            btnDangKy.Margin = new Padding(150, 20, 150, 20);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(452, 66);
            btnDangKy.TabIndex = 6;
            btnDangKy.Text = "Đăng Ký";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
            // 
            // flpLoginLink
            // 
            flpLoginLink.Anchor = AnchorStyles.None;
            flpLoginLink.Controls.Add(lblDaCoTaiKhoan);
            flpLoginLink.Controls.Add(llblDangNhap);
            flpLoginLink.Controls.Add(lblTaiDay);
            flpLoginLink.Font = new Font("Segoe UI", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            flpLoginLink.Location = new Point(89, 741);
            flpLoginLink.Name = "flpLoginLink";
            flpLoginLink.Padding = new Padding(80, 0, 0, 0);
            flpLoginLink.Size = new Size(573, 52);
            flpLoginLink.TabIndex = 7;
            // 
            // llblDangNhap
            // 
            llblDangNhap.AutoSize = true;
            llblDangNhap.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            llblDangNhap.Location = new Point(303, 0);
            llblDangNhap.Name = "llblDangNhap";
            llblDangNhap.Size = new Size(156, 37);
            llblDangNhap.TabIndex = 3;
            llblDangNhap.TabStop = true;
            llblDangNhap.Text = "Đăng nhập";
            llblDangNhap.Click += llblDangNhap_Click;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Dock = DockStyle.Fill;
            lblTenDangNhap.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenDangNhap.Location = new Point(3, 0);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(292, 84);
            lblTenDangNhap.TabIndex = 0;
            lblTenDangNhap.Text = "Tên Đăng Nhập:";
            lblTenDangNhap.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
            txtTenDangNhap.Location = new Point(301, 22);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(442, 39);
            txtTenDangNhap.TabIndex = 1;
            // 
            // tlpTenDangNhap
            // 
            tlpTenDangNhap.ColumnCount = 2;
            tlpTenDangNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpTenDangNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpTenDangNhap.Controls.Add(lblTenDangNhap, 0, 0);
            tlpTenDangNhap.Controls.Add(txtTenDangNhap, 1, 0);
            tlpTenDangNhap.Dock = DockStyle.Fill;
            tlpTenDangNhap.Location = new Point(3, 151);
            tlpTenDangNhap.Name = "tlpTenDangNhap";
            tlpTenDangNhap.RowCount = 1;
            tlpTenDangNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTenDangNhap.Size = new Size(746, 84);
            tlpTenDangNhap.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(166, 24);
            label1.Name = "label1";
            label1.Size = new Size(423, 90);
            label1.TabIndex = 0;
            label1.Text = "Xin chào bạn,\r\nNhập thông tin để đăng ký\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTitle
            // 
            pnlTitle.Controls.Add(label1);
            pnlTitle.Dock = DockStyle.Fill;
            pnlTitle.Location = new Point(3, 3);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(746, 142);
            pnlTitle.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Dock = DockStyle.Fill;
            lblEmail.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(3, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(292, 84);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Emali: ";
            lblEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Location = new Point(301, 22);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(442, 39);
            txtMatKhau.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(301, 22);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(442, 39);
            txtEmail.TabIndex = 1;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Dock = DockStyle.Fill;
            lblMatKhau.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMatKhau.Location = new Point(3, 0);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(292, 84);
            lblMatKhau.TabIndex = 0;
            lblMatKhau.Text = "Mật Khẩu:";
            lblMatKhau.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tplMatKhau
            // 
            tplMatKhau.ColumnCount = 2;
            tplMatKhau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tplMatKhau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tplMatKhau.Controls.Add(lblMatKhau, 0, 0);
            tplMatKhau.Controls.Add(txtMatKhau, 1, 0);
            tplMatKhau.Dock = DockStyle.Fill;
            tplMatKhau.Location = new Point(3, 331);
            tplMatKhau.Name = "tplMatKhau";
            tplMatKhau.RowCount = 1;
            tplMatKhau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplMatKhau.Size = new Size(746, 84);
            tplMatKhau.TabIndex = 3;
            // 
            // lblXacNhan
            // 
            lblXacNhan.AutoSize = true;
            lblXacNhan.Dock = DockStyle.Fill;
            lblXacNhan.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblXacNhan.Location = new Point(3, 0);
            lblXacNhan.Name = "lblXacNhan";
            lblXacNhan.Size = new Size(292, 84);
            lblXacNhan.TabIndex = 0;
            lblXacNhan.Text = "Xác Nhận Mật Khẩu: ";
            lblXacNhan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtXacNhanMatKhau
            // 
            txtXacNhanMatKhau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtXacNhanMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtXacNhanMatKhau.Location = new Point(301, 22);
            txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            txtXacNhanMatKhau.Size = new Size(442, 39);
            txtXacNhanMatKhau.TabIndex = 1;
            // 
            // tplXacNhan
            // 
            tplXacNhan.ColumnCount = 2;
            tplXacNhan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tplXacNhan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tplXacNhan.Controls.Add(lblXacNhan, 0, 0);
            tplXacNhan.Controls.Add(txtXacNhanMatKhau, 1, 0);
            tplXacNhan.Dock = DockStyle.Fill;
            tplXacNhan.Location = new Point(3, 421);
            tplXacNhan.Name = "tplXacNhan";
            tplXacNhan.RowCount = 1;
            tplXacNhan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplXacNhan.Size = new Size(746, 84);
            tplXacNhan.TabIndex = 4;
            // 
            // tlpRegisterContent
            // 
            tlpRegisterContent.ColumnCount = 1;
            tlpRegisterContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRegisterContent.Controls.Add(tplXacNhan, 0, 4);
            tlpRegisterContent.Controls.Add(tplMatKhau, 0, 3);
            tlpRegisterContent.Controls.Add(tplEmail, 0, 2);
            tlpRegisterContent.Controls.Add(pnlTitle, 0, 0);
            tlpRegisterContent.Controls.Add(tlpTenDangNhap, 0, 1);
            tlpRegisterContent.Controls.Add(lblDieuKienMatKhau, 0, 5);
            tlpRegisterContent.Controls.Add(btnDangKy, 0, 6);
            tlpRegisterContent.Controls.Add(flpLoginLink, 0, 8);
            tlpRegisterContent.Dock = DockStyle.Fill;
            tlpRegisterContent.Location = new Point(0, 0);
            tlpRegisterContent.Margin = new Padding(10);
            tlpRegisterContent.Name = "tlpRegisterContent";
            tlpRegisterContent.RowCount = 9;
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 17.9999981F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 11F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 11F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 11F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 11F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 12.999999F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 0F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 12.999999F));
            tlpRegisterContent.Size = new Size(752, 823);
            tlpRegisterContent.TabIndex = 0;
            // 
            // tplEmail
            // 
            tplEmail.ColumnCount = 2;
            tplEmail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tplEmail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tplEmail.Controls.Add(lblEmail, 0, 0);
            tplEmail.Controls.Add(txtEmail, 1, 0);
            tplEmail.Dock = DockStyle.Fill;
            tplEmail.Location = new Point(3, 241);
            tplEmail.Name = "tplEmail";
            tplEmail.RowCount = 1;
            tplEmail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplEmail.Size = new Size(746, 84);
            tplEmail.TabIndex = 2;
            // 
            // pnlRegister
            // 
            pnlRegister.Controls.Add(tlpRegisterContent);
            pnlRegister.Dock = DockStyle.Fill;
            pnlRegister.Location = new Point(760, 3);
            pnlRegister.Name = "pnlRegister";
            pnlRegister.Size = new Size(752, 823);
            pnlRegister.TabIndex = 1;
            // 
            // picDangKy
            // 
            picDangKy.Dock = DockStyle.Fill;
            picDangKy.Image = (Image)resources.GetObject("picDangKy.Image");
            picDangKy.Location = new Point(0, 0);
            picDangKy.Name = "picDangKy";
            picDangKy.Size = new Size(751, 823);
            picDangKy.SizeMode = PictureBoxSizeMode.StretchImage;
            picDangKy.TabIndex = 0;
            picDangKy.TabStop = false;
            // 
            // pnlImage
            // 
            pnlImage.Controls.Add(picDangKy);
            pnlImage.Dock = DockStyle.Fill;
            pnlImage.Location = new Point(3, 3);
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new Size(751, 823);
            pnlImage.TabIndex = 0;
            // 
            // tlpRegisterRoot
            // 
            tlpRegisterRoot.ColumnCount = 2;
            tlpRegisterRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRegisterRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRegisterRoot.Controls.Add(pnlImage, 0, 0);
            tlpRegisterRoot.Controls.Add(pnlRegister, 1, 0);
            tlpRegisterRoot.Dock = DockStyle.Fill;
            tlpRegisterRoot.Location = new Point(0, 0);
            tlpRegisterRoot.Name = "tlpRegisterRoot";
            tlpRegisterRoot.RowCount = 1;
            tlpRegisterRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRegisterRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRegisterRoot.Size = new Size(1515, 829);
            tlpRegisterRoot.TabIndex = 1;
            // 
            // frmDangKy
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1515, 829);
            Controls.Add(tlpRegisterRoot);
            Name = "frmDangKy";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng ký tài khoản";
            flpLoginLink.ResumeLayout(false);
            flpLoginLink.PerformLayout();
            tlpTenDangNhap.ResumeLayout(false);
            tlpTenDangNhap.PerformLayout();
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            tplMatKhau.ResumeLayout(false);
            tplMatKhau.PerformLayout();
            tplXacNhan.ResumeLayout(false);
            tplXacNhan.PerformLayout();
            tlpRegisterContent.ResumeLayout(false);
            tlpRegisterContent.PerformLayout();
            tplEmail.ResumeLayout(false);
            tplEmail.PerformLayout();
            pnlRegister.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picDangKy).EndInit();
            pnlImage.ResumeLayout(false);
            tlpRegisterRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblDaCoTaiKhoan;
        private Label lblTaiDay;
        private Label lblDieuKienMatKhau;
        private Button btnDangKy;
        private FlowLayoutPanel flpLoginLink;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private TableLayoutPanel tlpTenDangNhap;
        private Label label1;
        private Panel pnlTitle;
        private Label lblEmail;
        private TextBox txtMatKhau;
        private TextBox txtEmail;
        private Label lblMatKhau;
        private TableLayoutPanel tplMatKhau;
        private Label lblXacNhan;
        private TextBox txtXacNhanMatKhau;
        private TableLayoutPanel tplXacNhan;
        private TableLayoutPanel tlpRegisterContent;
        private TableLayoutPanel tplEmail;
        private Panel pnlRegister;
        private PictureBox picDangKy;
        private Panel pnlImage;
        private TableLayoutPanel tlpRegisterRoot;
        private LinkLabel llblDangNhap;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
    }
}
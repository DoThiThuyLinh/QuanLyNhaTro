namespace QuanLyNhaTro.GUI
{
    partial class frmDangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDangNhap));
            tlpRegisterRoot = new TableLayoutPanel();
            pnlImage = new Panel();
            picDangKy = new PictureBox();
            pnlRegister = new Panel();
            tlpRegisterContent = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            chkHienMatKhau = new CheckBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            label2 = new Label();
            txtMatKhau = new TextBox();
            tplXacNhan = new TableLayoutPanel();
            btnDangNhap = new Button();
            pnlTitle = new Panel();
            label1 = new Label();
            tlpTenDangNhap = new TableLayoutPanel();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            label4 = new Label();
            llblDangKy = new LinkLabel();
            label3 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            tlpRegisterRoot.SuspendLayout();
            pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDangKy).BeginInit();
            pnlRegister.SuspendLayout();
            tlpRegisterContent.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tplXacNhan.SuspendLayout();
            pnlTitle.SuspendLayout();
            tlpTenDangNhap.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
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
            tlpRegisterRoot.Size = new Size(1307, 795);
            tlpRegisterRoot.TabIndex = 2;
            // 
            // pnlImage
            // 
            pnlImage.Controls.Add(picDangKy);
            pnlImage.Dock = DockStyle.Fill;
            pnlImage.Location = new Point(3, 3);
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new Size(647, 789);
            pnlImage.TabIndex = 0;
            // 
            // picDangKy
            // 
            picDangKy.Dock = DockStyle.Fill;
            picDangKy.Image = (Image)resources.GetObject("picDangKy.Image");
            picDangKy.Location = new Point(0, 0);
            picDangKy.Name = "picDangKy";
            picDangKy.Size = new Size(647, 789);
            picDangKy.SizeMode = PictureBoxSizeMode.StretchImage;
            picDangKy.TabIndex = 0;
            picDangKy.TabStop = false;
            // 
            // pnlRegister
            // 
            pnlRegister.Controls.Add(tlpRegisterContent);
            pnlRegister.Dock = DockStyle.Fill;
            pnlRegister.Location = new Point(656, 3);
            pnlRegister.Name = "pnlRegister";
            pnlRegister.Size = new Size(648, 789);
            pnlRegister.TabIndex = 1;
            // 
            // tlpRegisterContent
            // 
            tlpRegisterContent.ColumnCount = 1;
            tlpRegisterContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRegisterContent.Controls.Add(flowLayoutPanel1, 0, 6);
            tlpRegisterContent.Controls.Add(tableLayoutPanel2, 0, 3);
            tlpRegisterContent.Controls.Add(tableLayoutPanel1, 0, 2);
            tlpRegisterContent.Controls.Add(tplXacNhan, 0, 4);
            tlpRegisterContent.Controls.Add(pnlTitle, 0, 0);
            tlpRegisterContent.Controls.Add(tlpTenDangNhap, 0, 1);
            tlpRegisterContent.Dock = DockStyle.Fill;
            tlpRegisterContent.Location = new Point(0, 0);
            tlpRegisterContent.Margin = new Padding(10);
            tlpRegisterContent.Name = "tlpRegisterContent";
            tlpRegisterContent.RowCount = 7;
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 23.8095245F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 9.523809F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 9.523809F));
            tlpRegisterContent.RowStyles.Add(new RowStyle(SizeType.Percent, 14.2857141F));
            tlpRegisterContent.Size = new Size(648, 789);
            tlpRegisterContent.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel2.Controls.Add(chkHienMatKhau, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 414);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(642, 69);
            tableLayoutPanel2.TabIndex = 7;
            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkHienMatKhau.Location = new Point(259, 3);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(236, 41);
            chkHienMatKhau.TabIndex = 0;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.Controls.Add(label2, 0, 0);
            tableLayoutPanel1.Controls.Add(txtMatKhau, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 302);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(642, 106);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(250, 106);
            label2.TabIndex = 0;
            label2.Text = "Mật Khẩu:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Location = new Point(259, 33);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(380, 39);
            txtMatKhau.TabIndex = 1;
            txtMatKhau.Text = "NhanVien12";
            // 
            // tplXacNhan
            // 
            tplXacNhan.ColumnCount = 1;
            tplXacNhan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tplXacNhan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tplXacNhan.Controls.Add(btnDangNhap, 0, 0);
            tplXacNhan.Dock = DockStyle.Fill;
            tplXacNhan.Location = new Point(3, 489);
            tplXacNhan.Name = "tplXacNhan";
            tplXacNhan.RowCount = 1;
            tplXacNhan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplXacNhan.Size = new Size(642, 106);
            tplXacNhan.TabIndex = 4;
            // 
            // btnDangNhap
            // 
            btnDangNhap.BackColor = Color.SkyBlue;
            btnDangNhap.Dock = DockStyle.Fill;
            btnDangNhap.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(150, 20);
            btnDangNhap.Margin = new Padding(150, 20, 150, 20);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(342, 66);
            btnDangNhap.TabIndex = 7;
            btnDangNhap.Text = "Đăng Nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // pnlTitle
            // 
            pnlTitle.Controls.Add(label1);
            pnlTitle.Dock = DockStyle.Fill;
            pnlTitle.Location = new Point(3, 3);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(642, 181);
            pnlTitle.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(114, 43);
            label1.Name = "label1";
            label1.Size = new Size(405, 100);
            label1.TabIndex = 0;
            label1.Text = "Xin chào bạn,\r\nĐăng nhập để tiếp tục\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpTenDangNhap
            // 
            tlpTenDangNhap.ColumnCount = 2;
            tlpTenDangNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpTenDangNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpTenDangNhap.Controls.Add(lblTenDangNhap, 0, 0);
            tlpTenDangNhap.Controls.Add(txtTenDangNhap, 1, 0);
            tlpTenDangNhap.Dock = DockStyle.Fill;
            tlpTenDangNhap.Location = new Point(3, 190);
            tlpTenDangNhap.Name = "tlpTenDangNhap";
            tlpTenDangNhap.RowCount = 1;
            tlpTenDangNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTenDangNhap.Size = new Size(642, 106);
            tlpTenDangNhap.TabIndex = 1;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Dock = DockStyle.Fill;
            lblTenDangNhap.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenDangNhap.Location = new Point(3, 0);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(250, 106);
            lblTenDangNhap.TabIndex = 0;
            lblTenDangNhap.Text = "Tên Đăng Nhập:";
            lblTenDangNhap.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
            txtTenDangNhap.Location = new Point(259, 33);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(380, 39);
            txtTenDangNhap.TabIndex = 1;
            txtTenDangNhap.Text = "nhanvien";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(431, 0);
            label4.Name = "label4";
            label4.Size = new Size(79, 30);
            label4.TabIndex = 2;
            label4.Text = "tại đây";
            // 
            // llblDangKy
            // 
            llblDangKy.AutoSize = true;
            llblDangKy.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            llblDangKy.ForeColor = Color.Red;
            llblDangKy.Location = new Point(303, 0);
            llblDangKy.Name = "llblDangKy";
            llblDangKy.Size = new Size(122, 37);
            llblDangKy.TabIndex = 3;
            llblDangKy.TabStop = true;
            llblDangKy.Text = "Đăng ký";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 0);
            label3.Margin = new Padding(0, 0, 3, 0);
            label3.Name = "label3";
            label3.Size = new Size(217, 30);
            label3.TabIndex = 0;
            label3.Text = "Bạn đã có tài khoản?";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.None;
            flowLayoutPanel1.Controls.Add(label3);
            flowLayoutPanel1.Controls.Add(llblDangKy);
            flowLayoutPanel1.Controls.Add(label4);
            flowLayoutPanel1.Font = new Font("Segoe UI", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            flowLayoutPanel1.Location = new Point(37, 696);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(80, 0, 0, 0);
            flowLayoutPanel1.Size = new Size(573, 69);
            flowLayoutPanel1.TabIndex = 9;
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1307, 795);
            Controls.Add(tlpRegisterRoot);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập tài khoản";
            tlpRegisterRoot.ResumeLayout(false);
            pnlImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picDangKy).EndInit();
            pnlRegister.ResumeLayout(false);
            tlpRegisterContent.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tplXacNhan.ResumeLayout(false);
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            tlpTenDangNhap.ResumeLayout(false);
            tlpTenDangNhap.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRegisterRoot;
        private Panel pnlImage;
        private PictureBox picDangKy;
        private Panel pnlRegister;
        private TableLayoutPanel tlpRegisterContent;
        private Panel pnlTitle;
        private Label label1;
        private TableLayoutPanel tlpTenDangNhap;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private TableLayoutPanel tableLayoutPanel2;
        private CheckBox chkHienMatKhau;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label2;
        private TextBox txtMatKhau;
        private TableLayoutPanel tplXacNhan;
        private Button btnDangNhap;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label3;
        private LinkLabel llblDangKy;
        private Label label4;
    }
}
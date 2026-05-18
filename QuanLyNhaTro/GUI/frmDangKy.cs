using QuanLyNhaTro.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyNhaTro.GUI
{
    public partial class frmDangKy : Form
    {
        private readonly TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();
        public frmDangKy()
        {
            InitializeComponent();
            btnDangKy.Click -= btnDangKy_Click;
            btnDangKy.Click += btnDangKy_Click;

            llblDangNhap.Click -= llblDangNhap_Click;
            llblDangNhap.Click += llblDangNhap_Click;

            txtMatKhau.UseSystemPasswordChar = true;
            txtXacNhanMatKhau.UseSystemPasswordChar = true;

            txtTenDangNhap.MaxLength = 50;
            txtEmail.MaxLength = 100;
            txtMatKhau.MaxLength = 100;
            txtXacNhanMatKhau.MaxLength = 100;

            this.AcceptButton = btnDangKy;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text;
            string email = txtEmail.Text;
            string matKhau = txtMatKhau.Text;
            string xacNhanMatKhau = txtXacNhanMatKhau.Text;

            bool ketQua = taiKhoanBUS.DangKy(
                tenDangNhap,
                email,
                matKhau,
                xacNhanMatKhau,
                out string thongBao
            );

            if (ketQua)
            {
                MessageBox.Show(
                    thongBao,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                frmDangNhap frm = new frmDangNhap();
                frm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    thongBao,
                    "Lỗi đăng ký",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

        }

        private void llblDangNhap_Click(object sender, EventArgs e)
        {
            frmDangNhap frm = new frmDangNhap();
            frm.Show();
            this.Hide();
        }
        private void LamMoiForm()
        {
            txtTenDangNhap.Clear();
            txtEmail.Clear();
            txtMatKhau.Clear();
            txtXacNhanMatKhau.Clear();

            txtTenDangNhap.Focus();
        }
    }
}

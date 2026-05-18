using QuanLyNhaTro.BUS;
using QuanLyNhaTro.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace QuanLyNhaTro.GUI
{
    public partial class frmDangNhap : Form
    {
        private TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();
        public frmDangNhap()
        {
            InitializeComponent();
            btnDangNhap.Click -= btnDangNhap_Click;
            btnDangNhap.Click += btnDangNhap_Click;

            chkHienMatKhau.CheckedChanged -= chkHienMatKhau_CheckedChanged;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;

            llblDangKy.Click -= llblDangKy_Click;
            llblDangKy.Click += llblDangKy_Click;

            txtMatKhau.UseSystemPasswordChar = true;

            this.AcceptButton = btnDangNhap;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text;
            string matKhau = txtMatKhau.Text;

            bool ketQua = taiKhoanBUS.DangNhap(
                tenDangNhap,
                matKhau,
                out TaiKhoanDTO? taiKhoan,
                out string thongBao
            );

            if (ketQua && taiKhoan != null)
            {
                Session.LuuTaiKhoan(taiKhoan);

                frmTrangChu frm = new frmTrangChu(taiKhoan.MaTaiKhoan);
                frm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    thongBao,
                    "Lỗi đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void llblDangKy_Click(object sender, EventArgs e)
        {
            frmDangKy frm = new frmDangKy();
            frm.Show();
            this.Hide();
        }
    }
}

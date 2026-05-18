#pragma warning disable
using System;
using System.Windows.Forms;

namespace QuanLyNhaTro.GUI
{
    public partial class frmTrangChu : Form
    {
        private ucHoaDon ucHoaDonManHinh;

        public frmTrangChu()
        {
            InitializeComponent();
            ucHoaDonManHinh = new ucHoaDon();
            DangKySuKien();
        }

        public frmTrangChu(int maTaiKhoan)
        {
            InitializeComponent();
            ucHoaDonManHinh = new ucHoaDon();
            DangKySuKien();
        }

        private void DangKySuKien()
        {
            this.Load -= frmTrangChu_Load;
            this.Load += frmTrangChu_Load;

            btnPhongTro.Click -= btnPhongTro_Click;
            btnPhongTro.Click += btnPhongTro_Click;

            btnKhachThue.Click -= btnKhachThue_Click;
            btnKhachThue.Click += btnKhachThue_Click;

            btnHopDong.Click -= btnHopDong_Click;
            btnHopDong.Click += btnHopDong_Click;

            btnDienNuoc.Click -= btnDienNuoc_Click;
            btnDienNuoc.Click += btnDienNuoc_Click;

            btnHoaDon.Click -= btnHoaDon_Click;
            btnHoaDon.Click += btnHoaDon_Click;

            btnThongKe.Click -= btnThongKe_Click;
            btnThongKe.Click += btnThongKe_Click;

            btnDangXuat.Click -= btnDangXuat_Click;
            btnDangXuat.Click += btnDangXuat_Click;
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            pnlNoiDung.Controls.Clear();
        }

        private void HienThiUserControl(UserControl uc)
        {
            pnlNoiDung.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(uc);
        }

        private void btnPhongTro_Click(object sender, EventArgs e)
        {
            HienThiUserControl(new ucPhongTro());
        }

        private void btnKhachThue_Click(object sender, EventArgs e)
        {
            HienThiUserControl(new ucKhachThue());
        }

        private void btnDienNuoc_Click(object sender, EventArgs e)
        {
            HienThiUserControl(new ucDienNuoc());
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            HienThiUserControl(ucHoaDonManHinh);
        }

        private void btnHopDong_Click(object sender, EventArgs e)
        {
            ucHopDong uc = new ucHopDong();
            uc.Dock = DockStyle.Fill;

            uc.YeuCauKetThucHopDong += (maHopDong) =>
            {
                ucKetThucHopDong ucKetThuc = new ucKetThucHopDong();
                ucKetThuc.Dock = DockStyle.Fill;

                ucKetThuc.QuayLaiHopDong += () =>
                {
                    btnHopDong_Click(this, EventArgs.Empty);
                };

                ucKetThuc.ChuyenTienSangHoaDon -= UcKetThucHopDong_ChuyenTienSangHoaDon;
                ucKetThuc.ChuyenTienSangHoaDon += UcKetThucHopDong_ChuyenTienSangHoaDon;

                ucKetThuc.HienThiThongTinKetThuc(maHopDong);

                HienThiUserControl(ucKetThuc);
            };

            HienThiUserControl(uc);
        }

        private void UcKetThucHopDong_ChuyenTienSangHoaDon(
            string maPhongTro,
            decimal tienHoanCoc,
            decimal tienBoiThuongThem,
            string ghiChu)
        {
            HienThiUserControl(ucHoaDonManHinh);

            ucHoaDonManHinh.BeginInvoke(new Action(() =>
            {
                ucHoaDonManHinh.NhanTienKetThucHopDong(
                    maPhongTro,
                    tienHoanCoc,
                    tienBoiThuongThem,
                    ghiChu
                );
            }));
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            HienThiUserControl(new ucThongKeBaoCao());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.DangXuat();

            frmDangNhap frm = new frmDangNhap();
            frm.Show();

            this.Hide();
        }
    }
}
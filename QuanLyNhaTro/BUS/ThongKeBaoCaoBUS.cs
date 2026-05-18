using QuanLyNhaTro.DAL;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyNhaTro.BUS
{
    public class ThongKeBaoCaoBUS
    {
        private ThongKeBaoCaoDAL thongKeDAL = new ThongKeBaoCaoDAL();

        public DataTable LayThongKePhongTro()
        {
            return thongKeDAL.LayThongKePhongTro();
        }

        public DataTable LayThongKeKhachThue()
        {
            return thongKeDAL.LayThongKeKhachThue();
        }

        public DataTable LayThongKeHopDong()
        {
            return thongKeDAL.LayThongKeHopDong();
        }

        public List<int> LayDanhSachNamDoanhThu()
        {
            DataTable dt = thongKeDAL.LayDanhSachNamDoanhThu();

            List<int> danhSachNam = new List<int>();

            foreach (DataRow row in dt.Rows)
            {
                if (int.TryParse(row["Nam"].ToString(), out int nam))
                {
                    if (!danhSachNam.Contains(nam))
                        danhSachNam.Add(nam);
                }
            }

            if (danhSachNam.Count == 0)
                danhSachNam.Add(DateTime.Now.Year);

            return danhSachNam;
        }

        public DataTable LayDoanhThuTheoThang(int nam)
        {
            return thongKeDAL.LayDoanhThuTheoThang(nam);
        }
    }
}
using QLQAN.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace QLQAN.BUS
{
    public class ThongKeBUS
    {
        public static DataTable LayTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            return ThongKeDAL.LayTongQuanThongKe(tuNgay, denNgay);
        }

        public static DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return ThongKeDAL.LayDoanhThuTheoNgay(tuNgay, denNgay);
        }

        public static DataTable LayThongKeMonAn(DateTime tuNgay, DateTime denNgay)
        {
            return ThongKeDAL.LayThongKeMonAn(tuNgay, denNgay);
        }
    }
}

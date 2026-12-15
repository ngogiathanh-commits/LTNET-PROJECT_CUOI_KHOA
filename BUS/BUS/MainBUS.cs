using QLQAN.DAL;

namespace QLQAN.BUS
{
    public class MainBUS
    {
        public static string LayThongTinBan()
        {
            int coKhach = MainDAL.DemBanCoKhach();
            int tongBan = MainDAL.DemTongSoBan();
            return coKhach + " / " + tongBan + " bàn";
        }

        public static int LaySoHoaDonHomNay()
        {
            return MainDAL.DemHoaDonHomNay();
        }

        public static decimal LayDoanhThuHomNay()
        {
            return MainDAL.TinhDoanhThuHomNay();
        }
    }
}
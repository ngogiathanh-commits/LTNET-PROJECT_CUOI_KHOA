using System.Data;
using QLQAN.DAL;
using QLQAN.DTO;

namespace QLQAN.BUS
{
    public class BanBUS
    {
        public static DataTable LayDanhSach() => BanDAL.LayDanhSachBan();

        public static bool CapNhat(Ban ban, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(ban.MaBan))
            {
                thongBao = "Vui lòng chọn một bàn trong danh sách!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(ban.TenBan))
            {
                thongBao = "Tên bàn không được để trống!";
                return false;
            }

            if (BanDAL.SuaBan(ban))
            {
                thongBao = "Cập nhật thông tin bàn thành công!";
                return true;
            }
            thongBao = "Cập nhật thất bại!";
            return false;
        }
    }
}
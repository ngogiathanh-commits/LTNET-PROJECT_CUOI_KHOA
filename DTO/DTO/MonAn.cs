using System;
using System.Collections.Generic;
using System.Text;

namespace QLQAN.DTO
{
    public class MonAn
    {
        public string MaMonAn { get; set; } = "";
        public string TenMonAn { get; set; } = "";
        public string MaLoai { get; set; } = "";
        public decimal DonGia { get; set; }
        public int SoLuongTon { get; set; }
        public string TrangThai { get; set; } = "";
    }
}

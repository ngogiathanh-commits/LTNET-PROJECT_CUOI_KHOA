using System;
using System.Collections.Generic;
using System.Text;

namespace QLQAN.DTO
{
    public class LoaiMon
    {
        public string MaLoai { get; set; } = "";
        public string TenLoai { get; set; } = "";

        public LoaiMon() { }

        public LoaiMon(string maLoai, string tenLoai)
        {
            MaLoai = maLoai;
            TenLoai = tenLoai;
        }
    }
}

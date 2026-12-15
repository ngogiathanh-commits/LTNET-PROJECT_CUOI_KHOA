using System;
using System.Collections.Generic;
using System.Text;

namespace QLQAN.DTO
{
    public class Ban
    {
        public string MaBan { get; set; } = "";
        public string TenBan { get; set; } = "";
        public string TrangThai { get; set; } = "Trống";

        public Ban() { }

        public Ban(string maBan, string tenBan, string trangThai)
        {
            MaBan = maBan;
            TenBan = tenBan;
            TrangThai = trangThai;
        }
    }
}

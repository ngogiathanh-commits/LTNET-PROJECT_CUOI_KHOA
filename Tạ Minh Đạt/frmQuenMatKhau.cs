using QLQAN.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLQAN.GUI
{
    public partial class frmQuenMatKhau : Form
    {
        public frmQuenMatKhau()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string thongBao;
            bool ketQua = NhanVienBUS.QuenMatKhau(
                txtMaNV.Text.Trim(),
                txtSDT.Text.Trim(),
                txtMatKhauMoi.Text.Trim(),
                txtXacNhanMK.Text.Trim(),
                out thongBao
            );

            if (ketQua)
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}


using System;
using System.Windows.Forms;
using Quan_Ly_Quan_An_Nhanh.DAL;
using QuanLyQuanAnNhanh;

namespace QuanLyQuanAnNhanh
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            using var btnKiemTra = new Button
            {
                Name = "btnKiemTra",
                Text = "Kiem tra ket noi",
                Location = new Point(30, 30),
                Size = new Size(160, 40)
            };
            btnKiemTra.Click += btnKiemTra_Click;

            Text = "Quan Ly Quan An Nhanh";
            ClientSize = new Size(220, 100);
            Controls.Add(btnKiemTra);
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            if (DataProvider.TestConnection())
            {
                MessageBox.Show(
                    "Ket noi SQL Server thanh cong!",
                    "Thong bao"
                );
            }
            else
            {
                MessageBox.Show(
                    "Ket noi that bai. Hay kiem tra lai Server!",
                    "Loi"
                );
            }
        }
    }
}

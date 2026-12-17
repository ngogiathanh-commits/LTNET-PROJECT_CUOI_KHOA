namespace QLQAN.GUI
{
    partial class frmQuenMatKhau
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtMaNV = new TextBox();
            txtSDT = new TextBox();
            txtMatKhauMoi = new TextBox();
            txtXacNhanMK = new TextBox();
            lblMaNV = new Label();
            lblSDT = new Label();
            lblMatKhauMoi = new Label();
            lblXacNhanMK = new Label();
            btnXacNhan = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Window;
            label1.Font = new Font("Arial Narrow", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(114, 9);
            label1.Name = "label1";
            label1.Size = new Size(563, 69);
            label1.TabIndex = 1;
            label1.Text = "QUÁN ĂN NHANH TDD";
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(379, 129);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(235, 27);
            txtMaNV.TabIndex = 2;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(379, 184);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(235, 27);
            txtSDT.TabIndex = 3;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Location = new Point(379, 245);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(235, 27);
            txtMatKhauMoi.TabIndex = 4;
            txtMatKhauMoi.UseSystemPasswordChar = true;
            txtMatKhauMoi.TextChanged += textBox3_TextChanged;
            // 
            // txtXacNhanMK
            // 
            txtXacNhanMK.Location = new Point(379, 305);
            txtXacNhanMK.Name = "txtXacNhanMK";
            txtXacNhanMK.Size = new Size(235, 27);
            txtXacNhanMK.TabIndex = 5;
            txtXacNhanMK.UseSystemPasswordChar = true;
            // 
            // lblMaNV
            // 
            lblMaNV.AutoSize = true;
            lblMaNV.BackColor = SystemColors.Window;
            lblMaNV.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMaNV.Location = new Point(161, 125);
            lblMaNV.Name = "lblMaNV";
            lblMaNV.Size = new Size(129, 28);
            lblMaNV.TabIndex = 6;
            lblMaNV.Text = "Mã nhân viên";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.BackColor = SystemColors.Window;
            lblSDT.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSDT.Location = new Point(162, 180);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(128, 28);
            lblSDT.TabIndex = 7;
            lblSDT.Text = "Số điện thoại";
            // 
            // lblMatKhauMoi
            // 
            lblMatKhauMoi.AutoSize = true;
            lblMatKhauMoi.BackColor = SystemColors.Window;
            lblMatKhauMoi.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMatKhauMoi.Location = new Point(162, 241);
            lblMatKhauMoi.Name = "lblMatKhauMoi";
            lblMatKhauMoi.Size = new Size(133, 28);
            lblMatKhauMoi.TabIndex = 8;
            lblMatKhauMoi.Text = "Mật khẩu mới";
            // 
            // lblXacNhanMK
            // 
            lblXacNhanMK.AutoSize = true;
            lblXacNhanMK.BackColor = SystemColors.Window;
            lblXacNhanMK.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblXacNhanMK.Location = new Point(162, 301);
            lblXacNhanMK.Name = "lblXacNhanMK";
            lblXacNhanMK.Size = new Size(177, 28);
            lblXacNhanMK.TabIndex = 9;
            lblXacNhanMK.Text = "Xác nhận mật khẩu";
            // 
            // btnXacNhan
            // 
            btnXacNhan.Location = new Point(245, 365);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(94, 29);
            btnXacNhan.TabIndex = 10;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(379, 365);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 11;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // frmQuenMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHuy);
            Controls.Add(btnXacNhan);
            Controls.Add(lblXacNhanMK);
            Controls.Add(lblMatKhauMoi);
            Controls.Add(lblSDT);
            Controls.Add(lblMaNV);
            Controls.Add(txtXacNhanMK);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(txtSDT);
            Controls.Add(txtMaNV);
            Controls.Add(label1);
            Name = "frmQuenMatKhau";
            Text = "frmQuenMatKhau";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMaNV;
        private TextBox txtSDT;
        private TextBox txtMatKhauMoi;
        private TextBox txtXacNhanMK;
        private Label lblMaNV;
        private Label lblSDT;
        private Label lblMatKhauMoi;
        private Label lblXacNhanMK;
        private Button btnXacNhan;
        private Button btnHuy;
    }
}
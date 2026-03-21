namespace QuanLyBanHang.Reports
{
    partial class frmThongKeSanPham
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
            panel1 = new Panel();
            reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            lblHangSanXuat = new Label();
            cboHangSanXuat = new ComboBox();
            cboLoaiSanPham = new ComboBox();
            label1 = new Label();
            btnLocKetQua = new Button();
            panel2 = new Panel();
            btnHienThiTatCa = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(reportViewer);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1167, 490);
            panel1.TabIndex = 2;
            // 
            // reportViewer
            // 
            reportViewer.Dock = DockStyle.Fill;
            reportViewer.Location = new Point(0, 0);
            reportViewer.Name = "reportViewer";
            reportViewer.ServerReport.BearerToken = null;
            reportViewer.Size = new Size(1167, 490);
            reportViewer.TabIndex = 1;
            // 
            // lblHangSanXuat
            // 
            lblHangSanXuat.AutoSize = true;
            lblHangSanXuat.Font = new Font("Times New Roman", 12F);
            lblHangSanXuat.Location = new Point(437, 31);
            lblHangSanXuat.Name = "lblHangSanXuat";
            lblHangSanXuat.Size = new Size(119, 22);
            lblHangSanXuat.TabIndex = 3;
            lblHangSanXuat.Text = "Hãng sản xuất";
            // 
            // cboHangSanXuat
            // 
            cboHangSanXuat.Font = new Font("Times New Roman", 12F);
            cboHangSanXuat.FormattingEnabled = true;
            cboHangSanXuat.Location = new Point(562, 25);
            cboHangSanXuat.Name = "cboHangSanXuat";
            cboHangSanXuat.Size = new Size(151, 30);
            cboHangSanXuat.TabIndex = 4;
            // 
            // cboLoaiSanPham
            // 
            cboLoaiSanPham.Font = new Font("Times New Roman", 12F);
            cboLoaiSanPham.FormattingEnabled = true;
            cboLoaiSanPham.Location = new Point(215, 25);
            cboLoaiSanPham.Name = "cboLoaiSanPham";
            cboLoaiSanPham.Size = new Size(151, 30);
            cboLoaiSanPham.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F);
            label1.Location = new Point(79, 25);
            label1.Name = "label1";
            label1.Size = new Size(130, 22);
            label1.TabIndex = 5;
            label1.Text = "Loại sản phẩm:";
            // 
            // btnLocKetQua
            // 
            btnLocKetQua.Font = new Font("Times New Roman", 12F);
            btnLocKetQua.Location = new Point(733, 26);
            btnLocKetQua.Name = "btnLocKetQua";
            btnLocKetQua.Size = new Size(134, 29);
            btnLocKetQua.TabIndex = 7;
            btnLocKetQua.Text = "Lọc kết quả";
            btnLocKetQua.UseVisualStyleBackColor = true;
            btnLocKetQua.Click += btnLocKetQua_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnHienThiTatCa);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnLocKetQua);
            panel2.Controls.Add(cboLoaiSanPham);
            panel2.Controls.Add(cboHangSanXuat);
            panel2.Controls.Add(lblHangSanXuat);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1167, 83);
            panel2.TabIndex = 8;
            // 
            // btnHienThiTatCa
            // 
            btnHienThiTatCa.Font = new Font("Times New Roman", 12F);
            btnHienThiTatCa.Location = new Point(888, 26);
            btnHienThiTatCa.Name = "btnHienThiTatCa";
            btnHienThiTatCa.Size = new Size(134, 29);
            btnHienThiTatCa.TabIndex = 8;
            btnHienThiTatCa.Text = "Hiện thị tất cả";
            btnHienThiTatCa.UseVisualStyleBackColor = true;
            btnHienThiTatCa.Click += btnHienThiTatCa_Click;
            // 
            // frmThongKeSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1167, 490);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "frmThongKeSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê sản phẩm";
            WindowState = FormWindowState.Maximized;
            Load += frmThongKeSanPham_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label lblHangSanXuat;
        private ComboBox cboHangSanXuat;
        private ComboBox cboLoaiSanPham;
        private Label label1;
        private Button btnLocKetQua;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
        private Panel panel2;
        private Button btnHienThiTatCa;
    }
}
namespace Covid19.GUI
{
    partial class frmBenhNhan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuBieuDo = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            lblTieuDe = new Label();
            groupBox1 = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtMaBN = new TextBox();
            txtTenBN = new TextBox();
            cboTinhTrang = new ComboBox();
            txtGhiChu = new TextBox();
            cboNguon = new ComboBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            dgvBenhNhan = new DataGridView();
            SuspendLayout();

            menuStrip1.Items.Add(mnuChucNang);
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuBieuDo, mnuThoat });

            menuStrip1.Name = "menuStrip1";

            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Text = "Chức năng";

            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Text = "Thống Kê";
            mnuThongKe.ShortcutKeys = Keys.Control | Keys.R;

            mnuBieuDo.Name = "mnuBieuDo";
            mnuBieuDo.Text = "Biểu đồ thống kê";
            mnuBieuDo.ShortcutKeys = Keys.Control | Keys.T;

            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";

            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Location = new Point(230, 35);
            lblTieuDe.Text = "Thông Tin Ca Bệnh COVID-19 tại Việt Nam";

            groupBox1.Name = "groupBox1";
            groupBox1.Location = new Point(8, 80);
            groupBox1.Size = new Size(315, 320);
            groupBox1.Text = "Thông tin bệnh nhân";
            groupBox1.Controls.AddRange(new Control[] { label1, label2, label3, label4, label5,
                txtMaBN, txtTenBN, cboTinhTrang, txtGhiChu, cboNguon });

            label1.Name = "label1";
            label1.AutoSize = true;
            label1.Location = new Point(12, 33);
            label1.Text = "Mã BN";

            label2.Name = "label2";
            label2.AutoSize = true;
            label2.Location = new Point(12, 71);
            label2.Text = "Tên BN";

            label3.Name = "label3";
            label3.AutoSize = true;
            label3.Location = new Point(12, 109);
            label3.Text = "Tình Trạng";

            label4.Name = "label4";
            label4.AutoSize = true;
            label4.Location = new Point(12, 147);
            label4.Text = "Ghi Chú";

            label5.Name = "label5";
            label5.AutoSize = true;
            label5.Location = new Point(12, 283);
            label5.Text = "Lây Nhiễm Từ";

            txtMaBN.Name = "txtMaBN";
            txtMaBN.Location = new Point(105, 30);
            txtMaBN.Size = new Size(195, 23);

            txtTenBN.Name = "txtTenBN";
            txtTenBN.Location = new Point(105, 68);
            txtTenBN.Size = new Size(195, 23);

            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.Location = new Point(105, 106);
            cboTinhTrang.Size = new Size(195, 23);

            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Location = new Point(105, 144);
            txtGhiChu.Multiline = true;
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(195, 120);

            cboNguon.Name = "cboNguon";
            cboNguon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNguon.Location = new Point(105, 280);
            cboNguon.Size = new Size(195, 23);

            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Location = new Point(90, 410);
            btnCapNhat.Size = new Size(80, 28);
            btnCapNhat.Text = "Cập Nhật";

            btnThoat.Name = "btnThoat";
            btnThoat.Location = new Point(180, 410);
            btnThoat.Size = new Size(80, 28);
            btnThoat.Text = "Thoát";

            dgvBenhNhan.Name = "dgvBenhNhan";
            dgvBenhNhan.Location = new Point(332, 90);
            dgvBenhNhan.Size = new Size(560, 350);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 453);
            Controls.AddRange(new Control[] { lblTieuDe, groupBox1, btnCapNhat, btnThoat, dgvBenhNhan, menuStrip1 });
            MainMenuStrip = menuStrip1;
            Name = "frmBenhNhan";
            Text = "Quản lý thông tin bệnh nhân";
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuBieuDo;
        private ToolStripMenuItem mnuThoat;
        private Label lblTieuDe;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtMaBN;
        private TextBox txtTenBN;
        private ComboBox cboTinhTrang;
        private TextBox txtGhiChu;
        private ComboBox cboNguon;
        private Button btnCapNhat;
        private Button btnThoat;
        private DataGridView dgvBenhNhan;
    }
}
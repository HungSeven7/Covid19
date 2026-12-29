using Covid19.BLL;

namespace Covid19.GUI;

public partial class frmBenhNhan : Form
{
    private readonly BenhNhanBLL benhNhanBLL = new();
    private readonly TinhTrangBLL tinhTrangBLL = new();

    public frmBenhNhan()
    {
        InitializeComponent();
        Load += frmBenhNhan_Load;
        dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;
        btnCapNhat.Click += btnCapNhat_Click;
        btnThoat.Click += (s, e) => Close();
        mnuThoat.Click += (s, e) => Close();
        mnuThongKe.Click += (s, e) => new frmThongKe().ShowDialog();
        mnuBieuDo.Click += (s, e) => new frmBieuDo().ShowDialog();
    }

    private void frmBenhNhan_Load(object? sender, EventArgs e)
    {
        TaoCot();
        TaiDuLieu();
    }

    private void TaoCot()
    {
        dgvBenhNhan.AutoGenerateColumns = false;
        dgvBenhNhan.ReadOnly = true;
        dgvBenhNhan.AllowUserToAddRows = false;
        dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBenhNhan.Columns.Clear();
        ThemCot("MaBN", "Mã BN");
        ThemCot("TenBN", "Tên BN");
        ThemCot("TenTT", "Tình Trạng");
        ThemCot("F", "F");
    }

    private void ThemCot(string thuocTinh, string tieuDe) =>
        dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn
        { DataPropertyName = thuocTinh, HeaderText = tieuDe });

    private void TaiDuLieu()
    {
        var ds = benhNhanBLL.LayDanhSach();

        cboTinhTrang.DisplayMember = "TenTT";
        cboTinhTrang.ValueMember = "MaTT";
        cboTinhTrang.DataSource = tinhTrangBLL.LayTatCa();

        var nguon = ds.Select(b => b.MaBN).ToList();
        nguon.Insert(0, "");
        cboNguon.DataSource = nguon;

        dgvBenhNhan.DataSource = ds;
        dgvBenhNhan.ClearSelection();

        txtMaBN.Clear();
        txtTenBN.Clear();
        txtGhiChu.Clear();
        cboTinhTrang.SelectedIndex = 0;
        cboNguon.SelectedIndex = 0;
    }

    private void dgvBenhNhan_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvBenhNhan.Rows[e.RowIndex].DataBoundItem is not BenhNhanView bn) return;

        txtMaBN.Text = bn.MaBN;
        txtTenBN.Text = bn.TenBN;
        cboTinhTrang.SelectedValue = bn.MaTT;
        txtGhiChu.Text = bn.GhiChu ?? "";
        cboNguon.SelectedItem = bn.BNTXG ?? "";
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        var kq = benhNhanBLL.Luu(txtMaBN.Text, txtTenBN.Text,
            (int)cboTinhTrang.SelectedValue!, txtGhiChu.Text, cboNguon.SelectedItem as string);

        MessageBox.Show(kq.ThongBao, "Thông báo");
        if (kq.ThanhCong) TaiDuLieu();
    }
}
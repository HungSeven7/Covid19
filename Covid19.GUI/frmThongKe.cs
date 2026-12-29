using Covid19.BLL;
using Microsoft.Reporting.WinForms;

namespace Covid19.GUI;

public class frmThongKe : Form
{
    private readonly ComboBox cbo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Left = 230, Top = 25, Width = 200 };
    private readonly ReportViewer viewer = new() { Dock = DockStyle.Fill };

    public frmThongKe()
    {
        Text = "Thống kê";
        Size = new Size(720, 600);
        StartPosition = FormStartPosition.CenterParent;

        var group = new GroupBox { Text = "Thống kê theo tình trạng", Dock = DockStyle.Top, Height = 100 };
        var lbl = new Label { Text = "Tình Trạng", Left = 140, Top = 28, AutoSize = true };
        var btn = new Button { Text = "Tìm kiếm", Left = 290, Top = 62, Width = 90, Height = 28 };
        group.Controls.AddRange(new Control[] { lbl, cbo, btn });
        Controls.Add(viewer);
        Controls.Add(group);

        Load += (s, e) =>
        {
            cbo.DisplayMember = "TenTT";
            cbo.ValueMember = "MaTT";
            cbo.DataSource = new TinhTrangBLL().LayTatCa();
        };
        btn.Click += (s, e) => XemBaoCao();
    }

    private void XemBaoCao()
    {
        var ds = new BenhNhanBLL().LayTheoTinhTrang((int)cbo.SelectedValue!);
        var report = viewer.LocalReport;
        report.ReportPath = Path.Combine(AppContext.BaseDirectory, "Reports", "rptThongKe.rdlc");
        report.DataSources.Clear();
        report.DataSources.Add(new ReportDataSource("dsBenhNhan", ds));
        report.SetParameters(new ReportParameter("TinhTrang", cbo.Text));
        viewer.RefreshReport();
    }
}
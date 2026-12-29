using Covid19.BLL;
using ScottPlot;
using ScottPlot.WinForms;

namespace Covid19.GUI;

public class frmBieuDo : Form
{
    private readonly FormsPlot cot = new() { Dock = DockStyle.Fill };
    private readonly FormsPlot tron = new() { Dock = DockStyle.Fill };
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };

    public frmBieuDo()
    {
        Text = "Biểu đồ thống kê";
        Size = new System.Drawing.Size(750, 550);
        StartPosition = FormStartPosition.CenterParent;

        var tab1 = new TabPage("Theo tình trạng");
        var tab2 = new TabPage("Theo F");
        tab1.Controls.Add(cot);
        tab2.Controls.Add(tron);
        tabs.TabPages.Add(tab1);
        tabs.TabPages.Add(tab2);

        var btn = new Button { Text = "Lưu ảnh", Dock = DockStyle.Bottom, Height = 35 };
        btn.Click += (s, e) => LuuAnh();
        Controls.Add(tabs);
        Controls.Add(btn);

        VeCot();
        VeTron();
    }

    private void VeCot()
    {
        var data = new BenhNhanBLL().DemTheoTinhTrang();
        cot.Plot.Add.Bars(data.Values.Select(v => (double)v).ToArray());
        double[] viTri = Enumerable.Range(0, data.Count).Select(i => (double)i).ToArray();
        cot.Plot.Axes.Bottom.SetTicks(viTri, data.Keys.ToArray());
        cot.Plot.Title("Số bệnh nhân theo tình trạng");
        cot.Plot.XLabel("Tình trạng");
        cot.Plot.YLabel("Số bệnh nhân");
        cot.Plot.Axes.Margins(bottom: 0);
        cot.Refresh();
    }

    private void VeTron()
    {
        var data = new BenhNhanBLL().DemTheoF();
        var mau = new ScottPlot.Palettes.Category10();
        var phan = data.Select((x, i) => new PieSlice
        {
            Value = x.Value,
            Label = $"{x.Key}: {x.Value}",
            LegendText = x.Key,
            FillColor = mau.GetColor(i)
        }).ToList();

        var pie = tron.Plot.Add.Pie(phan);
        pie.SliceLabelDistance = 0.6;
        tron.Plot.Title("Tỉ lệ bệnh nhân theo F");
        tron.Plot.ShowLegend();
        tron.Plot.Axes.Frameless();
        tron.Plot.HideGrid();
        tron.Refresh();
    }

    private void LuuAnh()
    {
        using var dlg = new SaveFileDialog { Filter = "PNG (*.png)|*.png", FileName = "BieuDo.png" };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var bieuDo = tabs.SelectedIndex == 0 ? cot : tron;
        bieuDo.Plot.SavePng(dlg.FileName, 800, 500);
        MessageBox.Show("Lưu ảnh thành công!");
    }
}
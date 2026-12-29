using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL;

public record BenhNhanView(string MaBN, string TenBN, int MaTT, string TenTT,
                           string F, string? GhiChu, string? BNTXG);

public class BenhNhanBLL
{
    private readonly BenhNhanDAL dal = new();

    public List<BenhNhanView> LayDanhSach()
    {
        var ds = dal.LayTatCa();
        var tra = ds.ToDictionary(b => b.MaBN, StringComparer.OrdinalIgnoreCase);
        return ds.Select(b => new BenhNhanView(b.MaBN, b.TenBN, b.MaTT,
            b.TinhTrang!.TenTT, TinhF(b, tra), b.GhiChu, b.BNTXG)).ToList();
    }

    private static string TinhF(BenhNhan bn, Dictionary<string, BenhNhan> tra)
    {
        int f = 0;
        var daXet = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { bn.MaBN };
        while (!string.IsNullOrEmpty(bn.BNTXG))
        {
            if (!tra.TryGetValue(bn.BNTXG, out var nguon) || !daXet.Add(nguon.MaBN))
                return "";
            bn = nguon;
            f++;
        }
        return "F" + f;
    }

    public (bool ThanhCong, string ThongBao) Luu(string ma, string ten, int maTT, string ghiChu, string? nguon)
    {
        ma = ma.Trim();
        ten = ten.Trim();
        if (ma == "" || ten == "")
            return (false, "Vui lòng nhập đầy đủ thông tin bệnh nhân!");
        if (ma.Length != 6)
            return (false, "Mã bệnh nhân phải có 6 kí tự!");

        var bn = new BenhNhan
        {
            MaBN = ma,
            TenBN = ten,
            MaTT = maTT,
            GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim(),
            BNTXG = string.IsNullOrEmpty(nguon) ? null : nguon
        };

        if (dal.TonTai(ma)) dal.CapNhat(bn);
        else dal.Them(bn);

        return (true, "Cập nhật dữ liệu thành công!");
    }

    public List<BenhNhanView> LayTheoTinhTrang(int maTT) =>
        LayDanhSach().Where(b => b.MaTT == maTT).ToList();

    public Dictionary<string, int> DemTheoTinhTrang()
    {
        var ds = LayDanhSach();
        return new TinhTrangBLL().LayTatCa()
            .ToDictionary(t => t.TenTT, t => ds.Count(b => b.MaTT == t.MaTT));
    }

    public Dictionary<string, int> DemTheoF() =>
        LayDanhSach().Where(b => b.F != "")
            .GroupBy(b => b.F)
            .OrderBy(g => int.Parse(g.Key[1..]))
            .ToDictionary(g => g.Key, g => g.Count());
}
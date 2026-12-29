using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL;

public class BenhNhanDAL
{
    public List<BenhNhan> LayTatCa()
    {
        using var db = new Covid19Context();
        return db.BenhNhans.Include(b => b.TinhTrang).OrderBy(b => b.MaBN).ToList();
    }

    public bool TonTai(string ma)
    {
        using var db = new Covid19Context();
        return db.BenhNhans.Any(b => b.MaBN == ma);
    }

    public void Them(BenhNhan bn)
    {
        using var db = new Covid19Context();
        db.BenhNhans.Add(bn);
        db.SaveChanges();
    }

    public void CapNhat(BenhNhan bn)
    {
        using var db = new Covid19Context();
        db.BenhNhans.Update(bn);
        db.SaveChanges();
    }
}
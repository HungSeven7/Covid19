using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL;

public class TinhTrangBLL
{
    public List<TinhTrang> LayTatCa() => new TinhTrangDAL().LayTatCa();
}
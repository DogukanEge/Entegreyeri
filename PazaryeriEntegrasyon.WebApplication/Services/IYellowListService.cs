using PazaryeriEntegrasyon.WebApplication.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    /// <summary>
    /// Trendyolda gerçekleşecek fiyat değişikliklerini korgune yansıtmamak için tutulan tablonun servisleri.
    /// </summary>
    public interface IYellowListService
    {
        Task<List<YellowList>> GetAllYellowListAsync();
        List<YellowList> GetAllYellowList();
        YellowList GetYellowList(int id);
        void InsertYellowList(YellowList yellowList);
        void InsertYellowLists(List<YellowList> yellowLists);
        void DeleteYellowList(YellowList yellowList);
        void DeleteYellowLists(List<YellowList> yellowLists);
    }
}

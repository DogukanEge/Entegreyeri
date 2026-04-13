using HBClient.Model;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class YellowListService : IYellowListService
    {
        #region Fields
        private IRepository<YellowList> _yellowListRepository;
        #endregion

        #region Constructor
        public YellowListService(IRepository<YellowList> yellowListRepository)
        {
            _yellowListRepository = yellowListRepository;
        }
        #endregion

        #region Methods
        public void DeleteYellowList(YellowList yellowList)
        {
            _yellowListRepository.Delete(yellowList);
        }

        public void DeleteYellowLists(List<YellowList> yellowLists)
        {
            _yellowListRepository.Delete(yellowLists);
        }

        public async Task<List<YellowList>> GetAllYellowListAsync()
        {
            return await _yellowListRepository.Table.ToListAsync();
        }
        public List<YellowList> GetAllYellowList()
        {
            return _yellowListRepository.Table.ToList();
        }

        public YellowList GetYellowList(int id)
        {
            return _yellowListRepository.GetById(id);
        }

        public void InsertYellowList(YellowList yellowList)
        {
            _yellowListRepository.Insert(yellowList);
        }

        public void InsertYellowLists(List<YellowList> yellowLists)
        {
            _yellowListRepository.Insert(yellowLists);
        }
        #endregion
    }
}

using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class RunTimeInfoService : IRunTimeInfoService
    {
        private readonly IRepository<RunTimeInfo> _runTimeInfoRepository;


        public RunTimeInfoService(IRepository<RunTimeInfo> runTimeInfoRepository)
        {
            _runTimeInfoRepository = runTimeInfoRepository;
        }

        public void Delete(IQueryable<RunTimeInfo> runTimeInfos)
        {
            _runTimeInfoRepository.Delete(runTimeInfos);
        }

        public RunTimeInfo GetLastRunTimeInfo(Marketplace marketplace, OperationType operationType)
        {
            return _runTimeInfoRepository.Table.Where(o => o.CheckedSystem == (int)marketplace && o.Operation == (int)operationType).LastOrDefault();
        }

        public IQueryable<RunTimeInfo> GetRuntimeInfo()
        {
            return _runTimeInfoRepository.Table;
        }

        public ICollection<RunTimeInfo> GetRuntimeInfoForMarketPlace(Marketplace marketplace)
        {
            return _runTimeInfoRepository.Table.Where(o => o.CheckedSystem == (int)marketplace).ToList();
        }

        public void Insert(RunTimeInfo runTimeInfo)
        {
            _runTimeInfoRepository.Insert(runTimeInfo);
        }
    }
}

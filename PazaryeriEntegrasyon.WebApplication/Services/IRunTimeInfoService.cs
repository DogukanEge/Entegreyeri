using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IRunTimeInfoService
    {
        /// <summary>
        /// Yeni bir RunTimeInfo oluşturur.
        /// </summary>
        /// <param name="runTimeInfo"></param>
        void Insert(RunTimeInfo runTimeInfo);

        /// <summary>
        /// Pazaryeri için RunTimeInfo değerlerini döndürür.
        /// </summary>
        /// <returns></returns>
        ICollection<RunTimeInfo> GetRuntimeInfoForMarketPlace(Marketplace marketplace);

        void Delete(IQueryable<RunTimeInfo> runTimeInfos);

        /// <summary>
        /// Tüm tabloyu IQueryable olarak döndürür.
        /// </summary>
        /// <returns></returns>
        IQueryable<RunTimeInfo> GetRuntimeInfo();


        /// <summary>
        /// Parametrelere bağlı son runtimeinfo değerini döndürür.
        /// </summary>
        /// <param name="marketplace">Marketplace</param>
        /// <param name="operationType">OperationType</param>
        /// <returns></returns>
        RunTimeInfo GetLastRunTimeInfo(Marketplace marketplace, OperationType operationType);
    }
}

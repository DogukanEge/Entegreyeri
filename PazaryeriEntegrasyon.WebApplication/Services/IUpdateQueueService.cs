using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IUpdateQueueService
    {
        void Insert(UpdateQueue updateQueue);

        void Remove(List<int> productVariatnId, Marketplace marketplace);

        void Insert(List<UpdateQueue> updateQueues);

        bool ExistsInQueue(Marketplace marketplace, int productVariantId);

        List<UpdateQueue> GetDistinctQueueForMarketplace(Marketplace marketplace);
    }
}

using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class UpdateQueueService : IUpdateQueueService
    {
        private readonly IRepository<UpdateQueue> _updateQueueService;


        public UpdateQueueService(IRepository<UpdateQueue> trendyolUpdateQueueRepository)
        {
            _updateQueueService = trendyolUpdateQueueRepository;
        }

        public bool ExistsInQueue(Marketplace marketplace, int productVariantId)
        {
            return _updateQueueService.TableNoTracking.Where(o => o.Marketplace == (int)marketplace && o.ProductVariantId == productVariantId).Count() != 0;
        }

        public List<UpdateQueue> GetQueue()
        {
            return _updateQueueService.Table.Include(p => p.ProductVariant).ToList();
        }

        public List<UpdateQueue> GetDistinctQueueForMarketplace(Marketplace marketplace)
        {
            return  _updateQueueService.TableNoTracking.Include(p => p.ProductVariant).ThenInclude(o => o.ProductVariantBarcodeMapping)
                .Where(o => o.Marketplace == (int)marketplace)
                .Select(u => new  UpdateQueue{ProductVariantId = u.ProductVariantId, Marketplace = u.Marketplace, ProductId = u.ProductId, ProductVariant = u.ProductVariant })
                .Distinct()
                .ToList();
        }

        public void Insert(UpdateQueue trendyolUpdate)
        {
            //ekledik
            _updateQueueService.Insert(trendyolUpdate);   
        }

        public void Insert(List<UpdateQueue> updateQueues)
        {
            _updateQueueService.Insert(updateQueues);
        }

        public void Remove(List<int> productVariatnId, Marketplace marketplace)
        {
            var queuedList = _updateQueueService.Table.Where(o => productVariatnId.Contains(o.ProductVariantId) && o.Marketplace == (int)marketplace).ToList();

            _updateQueueService.Delete(queuedList);
        }
    }
}

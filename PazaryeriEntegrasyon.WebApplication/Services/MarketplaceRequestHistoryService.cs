using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class MarketplaceRequestHistoryService : IMarketplaceRequestHistoryService
    {
        private const int MaxPendingRequestBatchSize = 100;
        private readonly IRepository<MarketplaceRequestResult> _marketplaceRequestResultRepository;
        private readonly IRepository<MarketplaceRequestItem> _marketplaceRequestItemRepository;

        public MarketplaceRequestHistoryService(IRepository<MarketplaceRequestResult> marketplaceRequestResultRepository,
                                                IRepository<MarketplaceRequestItem> marketplaceRequestItemRepository)
        {
            _marketplaceRequestResultRepository = marketplaceRequestResultRepository;
            _marketplaceRequestItemRepository = marketplaceRequestItemRepository;
        }

        public List<MarketplaceRequestResult> GetInProgressNewProductRequest(Marketplace marketplace)
        {
            var requestIds = _marketplaceRequestItemRepository.TableNoTracking
                .Where(i => i.MarketplaceRequestResult.MarketPlace == (int)marketplace)
                .Where(i => i.MarketplaceRequestResult.Status == RequestStatus.IN_PROGRESS)
                .Where(i => i.ProcessedAction == (int)ProcessedAction.CREATE_PRODUCT)
                .OrderBy(i => i.MarketplaceRequestResultId)
                .Select(i => i.MarketplaceRequestResultId)
                .Distinct()
                .Take(MaxPendingRequestBatchSize)
                .ToList();

            if (requestIds.Count == 0)
                return new List<MarketplaceRequestResult>();

            var requests = _marketplaceRequestResultRepository.TableNoTracking
                .Where(o => requestIds.Contains(o.Id))
                .OrderBy(o => o.Id)
                .ToList();

            var items = _marketplaceRequestItemRepository.TableNoTracking
                .Where(i => requestIds.Contains(i.MarketplaceRequestResultId))
                .ToList();

            var itemsByRequestId = items
                .GroupBy(i => i.MarketplaceRequestResultId)
                .ToDictionary(g => g.Key, g => (ICollection<MarketplaceRequestItem>)g.ToList());

            foreach (var request in requests)
            {
                request.MarketplaceRequestItems = itemsByRequestId.ContainsKey(request.Id)
                    ? itemsByRequestId[request.Id]
                    : new List<MarketplaceRequestItem>();
            }

            return requests;
        }

        public IQueryable<ProductVariant> GetInProgressPublishedProductVariantsForMarketplace(Marketplace marketplace)
        {
            return _marketplaceRequestItemRepository.Table.Where(o => o.MarketplaceRequestResult.Status == RequestStatus.IN_PROGRESS)
                                                          .Where(o => o.MarketplaceRequestResult.MarketPlace == (int)marketplace)
                                                          .Select(o => o.ProductVariant).Distinct();
        }

        public List<MarketplaceRequestResult> GetInProgressUpdateProductRequests(Marketplace marketplace)
        {
            var requestIds = _marketplaceRequestItemRepository.TableNoTracking
                .Where(i => i.MarketplaceRequestResult.MarketPlace == (int)marketplace)
                .Where(i => i.MarketplaceRequestResult.Status == RequestStatus.IN_PROGRESS)
                .Where(i => i.ProcessedAction == (int)ProcessedAction.UPDATE_PRICE_QUANTITY)
                .OrderBy(i => i.MarketplaceRequestResultId)
                .Select(i => i.MarketplaceRequestResultId)
                .Distinct()
                .Take(MaxPendingRequestBatchSize)
                .ToList();

            if (requestIds.Count == 0)
                return new List<MarketplaceRequestResult>();

            var requests = _marketplaceRequestResultRepository.TableNoTracking
                .Where(o => requestIds.Contains(o.Id))
                .OrderBy(o => o.Id)
                .ToList();

            var items = _marketplaceRequestItemRepository.TableNoTracking
                .Where(i => requestIds.Contains(i.MarketplaceRequestResultId))
                .ToList();

            var itemsByRequestId = items
                .GroupBy(i => i.MarketplaceRequestResultId)
                .ToDictionary(g => g.Key, g => (ICollection<MarketplaceRequestItem>)g.ToList());

            foreach (var request in requests)
            {
                request.MarketplaceRequestItems = itemsByRequestId.ContainsKey(request.Id)
                    ? itemsByRequestId[request.Id]
                    : new List<MarketplaceRequestItem>();
            }

            return requests;
        }

        public IQueryable<MarketplaceRequestResult> GetMarketplaceRequestHistory(Marketplace marketplace)
        {
            return _marketplaceRequestResultRepository.Table.Where(o => o.MarketPlace == (int)marketplace).Include(o => o.MarketplaceRequestItems).ThenInclude(q => q.ProductVariant).ThenInclude(z => z.ParentProduct);
        }

        public IQueryable<MarketplaceRequestResult> GetMarketplaceRequestResults()
        {
            return _marketplaceRequestResultRepository.Table.Include(o => o.MarketplaceRequestItems).ThenInclude(q => q.ProductVariant).ThenInclude(z => z.ParentProduct);
        }

        public void InsertNewAction(MarketplaceRequestResult marketplaceRequestResult)
        {
            _marketplaceRequestResultRepository.Insert(marketplaceRequestResult);
        }

        public void RemoveRequests(IQueryable<MarketplaceRequestResult> requestResults)
        {
            _marketplaceRequestResultRepository.Delete(requestResults);
        }

        public void Update(List<MarketplaceRequestResult> marketplaceRequestResults)
        {
            _marketplaceRequestResultRepository.Update(marketplaceRequestResults);
        }

        public void Update(MarketplaceRequestResult marketplaceRequestResult)
        {
            _marketplaceRequestResultRepository.Update(marketplaceRequestResult);
        }
    }
}

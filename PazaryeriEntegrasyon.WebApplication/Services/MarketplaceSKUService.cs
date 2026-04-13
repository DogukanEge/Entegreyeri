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
    public class MarketplaceSKUService : IMarketplaceSKUService
    {
        private readonly IRepository<MarketplaceSKUMapping> _marketplaceSKURepository;
        private readonly IRepository<Product> _productRepository;

        public MarketplaceSKUService(IRepository<MarketplaceSKUMapping> marketplaceSKURepository,
                                     IRepository<Product> productRepository)
        {
            _marketplaceSKURepository = marketplaceSKURepository;
            _productRepository = productRepository;
        }

        public MarketplaceSKUMapping GetMarketplaceSKU(Marketplace marketplace, int productId)
        {
            return _marketplaceSKURepository.TableNoTracking.Where(o => o.Marketplace == (int)marketplace && o.ProductId == productId).SingleOrDefault();
        }

        public Product GetProductFromSKU(string marketplaceSKU, Marketplace marketplace)
        {
            if (string.IsNullOrWhiteSpace(marketplaceSKU))
                throw new ArgumentNullException();

            var productId = _marketplaceSKURepository.TableNoTracking.Where(o => o.Marketplace == (int)marketplace && o.SKU == marketplaceSKU).Select(o => o.ProductId).SingleOrDefault();

            return _productRepository.TableNoTracking.Where(o => o.Id == productId).Include(o => o.ProductVariants).FirstOrDefault();
        }

        public void Insert(MarketplaceSKUMapping marketplaceSKUMapping)
        {
            if (marketplaceSKUMapping == null)
                throw new ArgumentNullException();

            _marketplaceSKURepository.Insert(marketplaceSKUMapping);
        }
    }
}

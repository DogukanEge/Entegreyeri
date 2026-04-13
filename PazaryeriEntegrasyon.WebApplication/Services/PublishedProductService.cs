using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Exceptions;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class PublishedProductService : IPublishedProductService
    {
        #region Fields
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<PublishedProduct> _publishedProductRepository;
        private readonly IRepository<ProductVariant> _productVariantRepository;
        private readonly IRepository<PassiveProduct> _passiveProductRepository;
        #endregion

        #region Private
        private string Generate13DigitBarcode()
        {
            var prefix = "EY-";
            Random random = new Random();
            const string chars = "0123456789ERTYUOPASDFGHJKLZCVBNM";
            var generated10Digit =  new string(Enumerable.Repeat(chars, 10)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            return prefix + generated10Digit;
        }
        #endregion

        #region Ctor
        public PublishedProductService(IRepository<Product> productRepository,
                                       IRepository<PublishedProduct> publishedProductRepository,
                                       IRepository<ProductVariant> productVariantRepository,
                                       IRepository<PassiveProduct> passiveProductRepository)
        {
            _productRepository = productRepository;
            _publishedProductRepository = publishedProductRepository;
            _productVariantRepository = productVariantRepository;
            _passiveProductRepository = passiveProductRepository;
        }
        #endregion

        #region Methods
        public IQueryable<ProductVariant> GetNonPublishedVariantForMarketplaceksAsIQueryable(Marketplace marketplace)
        {
            return _productVariantRepository.Table
                .Where(
                        o => !_publishedProductRepository.TableNoTracking.Where(p => p.Marketplace == (int)marketplace)
                        .Select(p => p.ProductVariantId).Contains(o.Id)
                    )
                .Where(
                        o => !(_passiveProductRepository.TableNoTracking.Where(p => p.Marketplace == marketplace && p.PassiveType == PassiveEntityType.PRODUCT)
                        .Select(p => p.EntityId)).Contains(o.ParentProductId)
                        &&
                        !(_passiveProductRepository.TableNoTracking.Where(c => c.Marketplace == marketplace && c.PassiveType == PassiveEntityType.CATEGORY)
                        .Select(c => c.EntityId)).Contains(o.ParentProduct.CategoryId)
                        &&
                        !(_passiveProductRepository.TableNoTracking.Where(b => b.Marketplace == marketplace && b.PassiveType == PassiveEntityType.BRAND)
                        .Select(b => b.EntityId)).Contains(o.ParentProduct.KorgunBrandId)
                    );
        }



        public PublishedProduct GetPublishedProductForVariantIdAndMarketplace(int productVariantId, Marketplace marketplace)
        {
            return _publishedProductRepository.Table.Where(o => o.Marketplace == (int)marketplace && o.ProductVariantId == productVariantId).FirstOrDefault();
        }

        public void UpdatePublishedProductStatus(PublishedProduct publishedProduct, PublishedProductStatus newStatus)
        {
            if (publishedProduct == null)
                throw new ArgumentNullException();

            publishedProduct.Status = (int)newStatus;

            _publishedProductRepository.Update(publishedProduct);
        }

        public IQueryable<PublishedProduct> GetPublishedProductForMarketplaceAndStatus(Marketplace marketplace, PublishedProductStatus status)
        {
            return _publishedProductRepository.Table.Where(o => o.Marketplace == (int)marketplace && o.Status == (int)status);
        }

        public IQueryable<PublishedProduct> GetPublishedProductForMarketplaceAndStatusNoTracking(Marketplace marketplace, PublishedProductStatus status)
        {
            return _publishedProductRepository.TableNoTracking.Where(o => o.Marketplace == (int)marketplace && o.Status == (int)status);
        }

        public List<Product> GetNonPublishedProductsForMarketplace(Marketplace marketplace)
        {

            //publish edilmemiş varyantları çektik
            var nonPublishedVariants = _productVariantRepository.TableNoTracking.Where(o => !_publishedProductRepository.TableNoTracking.Where(p => p.Marketplace == (int)marketplace).Select(p => p.ProductVariantId).Contains(o.Id))
                                        .Include(o => o.ParentProduct)
                                        .ThenInclude(o => o.ProductBasedCategoryMappings)
                                        .Include(o => o.ProductPictures)
                                        .Include(o => o.ProductVariantBarcodeMapping)
                                        .ToList();

            List<Product> products = new List<Product>();

            for (int i = nonPublishedVariants.Count - 1; i >= 0;)
            {
                var sameProductVariants = nonPublishedVariants.Where(o => o.ParentProduct == nonPublishedVariants[i].ParentProduct).ToList();

                //ürüne ait varyantları ürüne atadık
                sameProductVariants.First().ParentProduct.ProductVariants = sameProductVariants;

                //varyantları sildik
                nonPublishedVariants.RemoveAll(f => sameProductVariants.Select(o => o.Id).Contains(f.Id));

                i = i - sameProductVariants.Count;

                products.Add(sameProductVariants.First().ParentProduct);
            }

            return products;
        }

        public void InsertPublishedProduct(PublishedProduct publishedProduct)
        {
            _publishedProductRepository.Insert(publishedProduct);
        }

        public void InsertPublishedProducts(IList<PublishedProduct> publishedProducts)
        {
            _publishedProductRepository.Insert(publishedProducts);
        }

        public void RemovePublishedProduct(int productVariantId, Marketplace marketplace)
        {
            var entity = _publishedProductRepository.Table.Where(o => o.ProductVariantId == productVariantId && o.Marketplace == (int)marketplace);

            _publishedProductRepository.Delete(entity);
        }

        public List<Product> GetPagedPublishedProductsForMarketplace(Marketplace marketplace, string search, int page, int pageSize, out int totalCount)
        {
            pageSize = pageSize < 0 ? 1 : pageSize;
            page = page < 0 ? 1 : page;

            var products = _publishedProductRepository.TableNoTracking.Where(o => o.Marketplace == (int)marketplace).Select(o => o.Product).Include(o => o.Category).Include(o => o.KorgunBrand).Distinct().OrderBy(o => o.Id);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                products = products.Where(o => o.SKU == search || o.Name.Contains(search)).OrderBy(x => 1);
            }



            //ilk önce productIdleri paged ederek çekiyoruz
            var productsList = products.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            //bu productId lere ait varyantları çekerim
            foreach (var product in productsList)
            {
                product.ProductVariants = _publishedProductRepository.TableNoTracking.Where(o => o.ProductId == product.Id && o.Marketplace == (int)marketplace).Select(o => o.ProductVariant).Include(o => o.ProductVariantBarcodeMapping).Include(o => o.ProductPictures).ToList();
            }



            totalCount = _publishedProductRepository.TableNoTracking.Where(o => o.Marketplace == (int)marketplace).Select(o => o.Product).Distinct().Count();
            return productsList;
        }


        public bool IsProductVariantPublished(Marketplace marketplace, int variantId)
        {
            return _publishedProductRepository.TableNoTracking.Where(o => o.Marketplace == (int)marketplace && o.ProductVariantId == variantId).Count() != 0;
        }


        public List<PublishedProduct> GetPublishedProductsForMarketplace(Marketplace marketplace)
        {
            return _publishedProductRepository.Table.Where(o => o.Marketplace == (int)marketplace).ToList();
        }


        public List<PublishedProduct> GetPublishedProductForMarketplaceAndCategory(Marketplace marketplace, int categoryId)
        {
            return _publishedProductRepository.Table
                .Where(o => o.Marketplace == (int)marketplace && o.Product.CategoryId == categoryId)
                .Include(o => o.Product)
                .ToList();
        }

        public IQueryable<Product> GetNonPublishedProductsForMarketplaceQueryable(Marketplace marketplace)
        {
            var publishedProductIdsQuery = _publishedProductRepository.TableNoTracking
                                            .Where(o => o.Marketplace == (int)marketplace)
                                            .Select(o => o.ProductId)
                                            .Distinct();

            return _productRepository.TableNoTracking
                    .Where(o => !publishedProductIdsQuery.Contains(o.Id));
        }

        public IQueryable<PublishedProduct> GetAll()
        {
            return _publishedProductRepository.TableNoTracking;
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Util;
using System.Data.SqlClient;
using PazaryeriEntegrasyon.WebApplication.DTO;
using Korgun.Model;
using System.IO;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class ProductService : IProductService
    {
        #region Fields
        private readonly IRepository<Product> _productRepository;
        private readonly IKorgunService _korgunService;
        private readonly IRepository<ProductVariantPicture> _pictureRepository;
        private readonly IRepository<ProductVariant> _productVariantRepository;
        private readonly IRepository<MarketplaceGeneralMapping> _marketplaceGeneralMappingRepository;
        private readonly IConfigurationService<KorgunConfiguration> _korgunConfigService;
        private readonly IColumnMappingService _columnMappingService;
        #endregion

        #region Ctor
        public ProductService(IRepository<Product> productRepository,
                             IKorgunService korgunService,
                             IRepository<ProductVariantPicture> pictureRepository,
                             IRepository<ProductVariant> productVariantRepository,
                             IRepository<MarketplaceGeneralMapping> marketplaceGeneralMappingRepository,
                             IColumnMappingService columnMappingService,
                             IConfigurationService<KorgunConfiguration> korgunConfigService)
        {
            _korgunService = korgunService;
            _productRepository = productRepository;
            _pictureRepository = pictureRepository;
            _productVariantRepository = productVariantRepository;
            _marketplaceGeneralMappingRepository = marketplaceGeneralMappingRepository;
            _columnMappingService = columnMappingService;
            _korgunConfigService = korgunConfigService;
        }
        #endregion

        #region Helper Methods
        ProductVariantPicture MapKorgunPictureToPicture(KorgunProductPicture korgunProductPicture, ColumnMapping columnMappings, string webServiceUrl, string basePictureFolder, bool cdnActive, string cdnCompanyName)
        {
            var picture = new ProductVariantPicture();
            var productVariant = _productVariantRepository.TableNoTracking.Where(o => o.ParentProduct.SKU == korgunProductPicture.skod);

            if (columnMappings.PictureMapColumn == PictureMapColumn.XKOD)
            {
                productVariant = productVariant.Where(o => o.XKod == korgunProductPicture.xkod.ToString());
            }
            else if (columnMappings.PictureMapColumn == PictureMapColumn.YKOD)
            {
                productVariant = productVariant.Where(o => o.YKod == korgunProductPicture.xkod.ToString());
            }
            else if (columnMappings.PictureMapColumn == PictureMapColumn.XKODveYKOD)
            {
                productVariant = productVariant.Where(o => o.YKod == korgunProductPicture.ykod.ToString() && o.XKod == korgunProductPicture.xkod.ToString());
            }
            else
                throw new Exception("Unknown picture map value");

            var variantForPicture = productVariant.FirstOrDefault();

            if (variantForPicture == null)
                return null;


            string pictureName = Path.GetFileName(korgunProductPicture.PictureURL);

            if (cdnActive)
            {
                string baseUrl = ApplicationDefaults.EntegreYeriCDNURL + "/";
                baseUrl = baseUrl + ApplicationDefaults.EntegreYeriCDNPictureFolderName + "/";
                baseUrl = baseUrl + cdnCompanyName + "/";
                picture.URL = string.Concat(baseUrl, pictureName);
            }
            else
            {
                string wsUrl = webServiceUrl.Substring(0, webServiceUrl.LastIndexOf('/') + 1);
                wsUrl = wsUrl + basePictureFolder + "/";
                picture.URL = string.Concat(wsUrl, pictureName);
            }

            picture.ProductVariantId = variantForPicture.Id;
            return picture;
        }
        #endregion

        #region Methods
        public void ResetPictures()
        {
            var productsWithPictures = _korgunService.GetProducts();

            var pictures = new List<ProductVariantPicture>();


            var allProducts = _productVariantRepository.TableNoTracking.ToList();

            foreach (var variant in productsWithPictures.SelectMany(o => o.ProductVariants).ToList())
            {
                var productVariantEntity = allProducts.Where(o => o.Barcode == variant.Barcode).FirstOrDefault();

                if (productVariantEntity == null)
                    continue;

                var pictureOrder = 1;
                variant.ProductPictures.ToList().ForEach(item =>
                {
                    pictures.Add(new ProductVariantPicture()
                    {
                        ProductVariantId = productVariantEntity.Id,
                        URL = item.URL,
                        DisplayOrder = pictureOrder
                    });
                    pictureOrder++;
                });
            }

            var lastIdBeforeUpdate = _pictureRepository.Table.Max(o => o.Id);
            if (pictures.Count() > 0)
            {
                _pictureRepository.Insert(pictures);
                _pictureRepository.Delete(_pictureRepository.Table.Where(o => o.Id <= lastIdBeforeUpdate));
            }
        }

        public void InitKorgunProducts()
        {

            var products = _korgunService.GetProducts();
            _productRepository.Insert(products);
        }


        public void InsertProduct(Product product)
        {
            _productRepository.Insert(product);
        }

        public void InsertProduct(IEnumerable<Product> products)
        {
            _productRepository.Insert(products);
        }

        public IQueryable<Product> GetAllProductsAsIQueryable()
        {
            return _productRepository.Table;
        }

        public List<ProductVariantPicture> GetProductVariantPicturesByVariantId(int variantId)
        {
            return _pictureRepository.Table.Where(o => o.ProductVariantId == variantId).ToList();
        }

        public void UpdateProduct(Product product)
        {
            _productRepository.Update(product);
        }

        public ProductVariant GetProductVariantByBardoce(string barcode)
        {
            return _productVariantRepository.Table.Where(o => o.Barcode == barcode).FirstOrDefault();
        }

        public void InsertProductVariant(ProductVariant productVariant)
        {
            _productVariantRepository.Insert(productVariant);
        }

        public Product GetProductById(int id)
        {
            return _productRepository.GetById(id);
        }


        public ProductVariant GetProductVariantById(int id)
        {
            return _productVariantRepository.Table.Where(o => o.Id == id).Include(o => o.ParentProduct).FirstOrDefault();
        }


        public void UpdateProductVariant(List<ProductVariant> variants)
        {
            _productVariantRepository.Update(variants);
        }

        public Product GetProducyByIdNonTracking(int id)
        {
            return _productRepository.TableNoTracking.Where(o => o.Id == id).FirstOrDefault();
        }

        public IQueryable<Product> GetAllProductsAsIQueryableNoTracking()
        {
            return _productRepository.TableNoTracking;
        }


        public IQueryable<ProductVariant> GetAllProductVariants()
        {
            return _productVariantRepository.Table;
        }

        public IQueryable<Product> GetProductBySku(string SKU)
        {
            return _productRepository.Table.Where(o => o.SKU == SKU);
        }

        public void UpdateProducts(List<Product> products)
        {
            _productRepository.Update(products);
        }

        public ProductVariantPicture GetPictureById(int id)
        {
            return _pictureRepository.Table.Where(o => o.Id == id).FirstOrDefault();
        }

        public void UpdatePicture(ProductVariantPicture productVariantPicture)
        {
            _pictureRepository.Update(productVariantPicture);
        }

        public void RemovePicture(ProductVariantPicture productVariantPicture)
        {
            _pictureRepository.Delete(productVariantPicture);
        }

        public IQueryable<ProductVariant> GetAllProductVariantsNoTracking()
        {
            return _productVariantRepository.TableNoTracking;
        }

        public IQueryable<Product> GetProductBySkuWithoutDiatrics(string SKU)
        {
            return _productRepository.Table.Where(o => StringHelper.RemoveDiacritics(o.SKU).ToLower() == StringHelper.RemoveDiacritics(SKU).ToLower());
        }

        public void UpdatePictureURLs(string baseUrlForPictures, string oldValue)
        {
            string command = "UPDATE ProductPicture SET URL = REPLACE(URL, @oldValue, @newValue)";
            var parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@oldValue", oldValue));
            parameters.Add(new SqlParameter("@newValue", baseUrlForPictures));
            _pictureRepository.RawSQL(command, parameters);
        }

        public IQueryable<ProductXCodeDTO> GetNotMappedDistinctXCodeDTOs(int categoryId, Marketplace marketplace)
        {
            return _productVariantRepository.TableNoTracking
                    .Where(o => o.ParentProduct.CategoryId == categoryId)
                    .Where(o => !_marketplaceGeneralMappingRepository.TableNoTracking.Where(p => p.CategoryId == categoryId && p.Marketplace == marketplace && p.XKod != null).Select(p => p.XKod).Contains(o.XKod))
                    .Select(o => new ProductXCodeDTO()
                    {
                        XKod = o.XKod,
                        XTanim = o.XTanim
                    })
                    .OrderBy(o => o.XTanim)
                    .Distinct();
        }

        public IQueryable<ProductYCodeDTO> GetNotMappedDistinctYCodeDTOs(int categoryId, Marketplace marketplace)
        {
            return _productVariantRepository.TableNoTracking
                .Where(o => o.ParentProduct.CategoryId == categoryId)
                .Where(o => !_marketplaceGeneralMappingRepository.TableNoTracking.Where(p => p.CategoryId == categoryId && p.Marketplace == marketplace && p.YKod != null).Select(p => p.YKod).Contains(o.YKod))
                .Select(o => new ProductYCodeDTO()
                {
                    YKod = o.YKod,
                    YTanim = o.YTanim
                })
                .OrderBy(o => o.YTanim)
                .Distinct();
        }

        public bool BarcodeExists(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                throw new ArgumentNullException();

            return _productVariantRepository.TableNoTracking.Any(o => o.Barcode == barcode);
        }

        public ProductVariant GetProductByVariantId(int id)
        {
            return _productVariantRepository.Table.Where(c => c.Id == id).FirstOrDefault();
        }
        #endregion
    }
}

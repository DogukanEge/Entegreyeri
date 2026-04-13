using Korgun.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ParameterModels;
using PazaryeriEntegrasyon.WebApplication.Util;
using PazaryeriEntegrasyon.WebApplication.Util.Mapper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Korgun
{
    public class KorgunIntegrationService : IKorgunIntegrationService
    {
        private readonly IOrderService _orderService;
        private readonly IKorgunService _korgunService;
        private readonly IProductService _productService;
        private readonly IUpdateQueueService _updateQueueService;
        private readonly IRunTimeInfoService _runTimeInfoService;
        private readonly IConfigurationService<TrendyolConfiguration> _trendyolConfigurationService;
        private readonly IConfigurationService<HepsiburadaConfiguration> _hepsiburadaConfigurationService;
        private readonly IConfigurationService<KorgunConfiguration> _korgunconfigurationService;
        private readonly ISQLErorrLogging _sqlErrorLogging;
        private readonly IActiveMarketplaceService _activeMarketplaceService;
        private readonly IPublishedProductService _publishedProductService;

        public KorgunIntegrationService(IOrderService orderService,
                                        IKorgunService korgunService,
                                        IProductService productService,
                                        IUpdateQueueService updateQueueService,
                                        IRunTimeInfoService runTimeInfoService,
                                        IConfigurationService<TrendyolConfiguration> trendyolConfigurationService,
                                        IConfigurationService<HepsiburadaConfiguration> hepsiburadaConfigurationService,
                                        IConfigurationService<KorgunConfiguration> korgunconfigurationService,
                                        ISQLErorrLogging sqlErrorLogging,
                                        IActiveMarketplaceService activeMarketplaceService,
                                        IPublishedProductService publishedProductService)
        {
            _orderService = orderService;
            _korgunService = korgunService;
            _productService = productService;
            _updateQueueService = updateQueueService;
            _runTimeInfoService = runTimeInfoService;
            _trendyolConfigurationService = trendyolConfigurationService;
            _hepsiburadaConfigurationService = hepsiburadaConfigurationService;
            _sqlErrorLogging = sqlErrorLogging;
            _activeMarketplaceService = activeMarketplaceService;
            _publishedProductService = publishedProductService;
            _korgunconfigurationService = korgunconfigurationService;
        }

        //güncelleme almış varyantları dışarı aktarır
        public RunTimeInfo FetchAndProcessProductUpdates(out RunTimeInfo processUpdatesForUpdateQueue)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            var korgunProducts = new List<Product>();

            try
            {
                korgunProducts = _korgunService.GetProductsWithoutPictures();

            }
            catch (KorgunClientException ex)
            {
                processUpdatesForUpdateQueue = new RunTimeInfo()
                {
                    AdminComment = "Ürünler çekilemediğinden güncellemeler işlenemedi",
                    FinishedWithoutExceptions = false,
                    CheckedSystem = (int)Platform.KORGUN,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.Elapsed,
                    Operation = (int)OperationType.PROCESS_UPDATED_PRODUCTS_FOR_QUEUE
                };

                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.KORGUN,
                    Operation = (int)OperationType.CHECK_PRODUCTS_FOR_UPDATES,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    FinishedWithoutExceptions = false,
                    AdminComment = "Ürünler sisteme alınamadı"
                });
            }

            var priceOrStockUpdatedProducts = new List<Models.Product>();

            //tüm ürünler çekiliyor
            var existingProducts = _productService.GetAllProductsAsIQueryable().Include(v => v.ProductVariants).ThenInclude(o => o.GeneratedProductVariants).ToList();

            List<Product> updatedProducts = new List<Product>();

            //güncellemeleri kontrol et
            foreach (var product in existingProducts)
            {
                var correspondingProductInKorgun = korgunProducts.Where(o => o.SKU == product.SKU).FirstOrDefault();

                //ürün silinmiş mi?
                if (correspondingProductInKorgun == null)
                    continue;


                bool hasChanges = false;
                List<ProductVariant> priceOrStockUpdatedVariants = new List<ProductVariant>();
                //her varyant için fiyat 1 ve fiyat 2 yi kontrol et
                foreach (var variant in product.ProductVariants)
                {
                    if (correspondingProductInKorgun != null)
                    {
                        var correspondingVariantInKorgun = correspondingProductInKorgun.ProductVariants.Where(o => o.Barcode == variant.Barcode).FirstOrDefault();

                        //varyant silinmiş??
                        if (correspondingVariantInKorgun == null)
                        {
                            continue;
                        }

                        //fiyat 1 kontrol
                        if (correspondingVariantInKorgun.Price != variant.Price)
                        {
                            variant.Price = correspondingVariantInKorgun.Price;
                            hasChanges = true;

                            if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                priceOrStockUpdatedVariants.Add(variant);
                        }

                        //fiyat 2 kontrol
                        if (correspondingVariantInKorgun.Price2 != variant.Price2)
                        {
                            variant.Price2 = correspondingVariantInKorgun.Price2;
                            hasChanges = true;

                            if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                priceOrStockUpdatedVariants.Add(variant);
                        }

                        var korgunconfigration = _korgunconfigurationService.GetConfigration();
                        //stok kontrolü
                        if (correspondingVariantInKorgun.StockQuantity != variant.StockQuantity - korgunconfigration.VirtualStockCount)
                        {
                            //sanal stok kontrolü
                            if (korgunconfigration.EnableVirtualStock)
                            {
                                //sanal stok kırılım noktası kontrolü
                                if (correspondingVariantInKorgun.StockQuantity > korgunconfigration.VirtualStockBreakdownCount)
                                {
                                    variant.StockQuantity = correspondingVariantInKorgun.StockQuantity + korgunconfigration.VirtualStockCount;
                                    hasChanges = true;

                                    if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                        priceOrStockUpdatedVariants.Add(variant);
                                }
                                else
                                {
                                    variant.StockQuantity = correspondingVariantInKorgun.StockQuantity;
                                    hasChanges = true;

                                    if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                        priceOrStockUpdatedVariants.Add(variant);


                                }

                            }
                            else
                            {
                                variant.StockQuantity = correspondingVariantInKorgun.StockQuantity;
                                hasChanges = true;

                                if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                    priceOrStockUpdatedVariants.Add(variant);

                            }

                            //türetilmiş ürünlerin stok kontrolleri
                            foreach (var generatedProduct in variant.GeneratedProductVariants)
                            {
                                var quantityForGenerated = DerivedProductHelper.CalculateStockQuantityForGeneratedProduct(correspondingVariantInKorgun.StockQuantity, (int)generatedProduct.GeneratedPieceCount);
                                generatedProduct.StockQuantity = quantityForGenerated;
                            }

                        }

                        if (correspondingVariantInKorgun.OzKod1 != variant.OzKod1)
                        {
                            variant.OzKod1 = correspondingVariantInKorgun.OzKod1;
                            hasChanges = true;
                        }

                        if (correspondingVariantInKorgun.OzKod2 != variant.OzKod2)
                        {
                            variant.OzKod2 = correspondingVariantInKorgun.OzKod2;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod3 != variant.OzKod3)
                        {
                            variant.OzKod3 = correspondingVariantInKorgun.OzKod3;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod4 != variant.OzKod4)
                        {
                            variant.OzKod4 = correspondingVariantInKorgun.OzKod4;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod5 != variant.OzKod5)
                        {
                            variant.OzKod5 = correspondingVariantInKorgun.OzKod5;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod6 != variant.OzKod6)
                        {
                            variant.OzKod6 = correspondingVariantInKorgun.OzKod6;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod7 != variant.OzKod7)
                        {
                            variant.OzKod7 = correspondingVariantInKorgun.OzKod7;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod8 != variant.OzKod8)
                        {
                            variant.OzKod8 = correspondingVariantInKorgun.OzKod8;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod9 != variant.OzKod9)
                        {
                            variant.OzKod9 = correspondingVariantInKorgun.OzKod9;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod10 != variant.OzKod10)
                        {
                            variant.OzKod10 = correspondingVariantInKorgun.OzKod10;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod11 != variant.OzKod11)
                        {
                            variant.OzKod11 = correspondingVariantInKorgun.OzKod11;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod12 != variant.OzKod12)
                        {
                            variant.OzKod12 = correspondingVariantInKorgun.OzKod12;
                            hasChanges = true;
                        }                       

                        if (correspondingVariantInKorgun.OzKod13 != variant.OzKod13)
                        {
                            variant.OzKod13 = correspondingVariantInKorgun.OzKod13;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod14 != variant.OzKod14)
                        {
                            variant.OzKod14 = correspondingVariantInKorgun.OzKod14;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod15 != variant.OzKod15)
                        {
                            variant.OzKod15 = correspondingVariantInKorgun.OzKod15;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod16 != variant.OzKod16)
                        {
                            variant.OzKod16 = correspondingVariantInKorgun.OzKod16;
                            hasChanges = true;
                        }                        
                        
                        if (correspondingVariantInKorgun.OzKod17 != variant.OzKod17)
                        {
                            variant.OzKod17 = correspondingVariantInKorgun.OzKod17;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod18 != variant.OzKod18)
                        {
                            variant.OzKod18 = correspondingVariantInKorgun.OzKod18;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod19 != variant.OzKod19)
                        {
                            variant.OzKod19 = correspondingVariantInKorgun.OzKod19;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod20 != variant.OzKod20)
                        {
                            variant.OzKod20 = correspondingVariantInKorgun.OzKod20;
                            hasChanges = true;
                        }
                    }

                    if (hasChanges)
                        updatedProducts.Add(product);
                }

                //güncelleme almış varyant var
                if (priceOrStockUpdatedVariants.Count > 0)
                {
                    var updatedProduct = _productService.GetProducyByIdNonTracking(priceOrStockUpdatedVariants.First().ParentProductId);
                    updatedProduct.ProductVariants = priceOrStockUpdatedVariants;
                    priceOrStockUpdatedProducts.Add(updatedProduct);
                }
            }


            _productService.UpdateProducts(updatedProducts);

            sw.Stop();

            processUpdatesForUpdateQueue = AddUpdatedProductsQueue(priceOrStockUpdatedProducts);

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.KORGUN,
                Operation = (int)OperationType.CHECK_PRODUCTS_FOR_UPDATES,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                FinishedWithoutExceptions = true,
                AdminComment = "Ürün güncellemeleri sisteme aktarıldı"
            });
        }




        public RunTimeInfo ProcessProductUpdates(out RunTimeInfo processUpdatesForUpdateQueue)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            var korgunProducts = new List<Product>();

            try
            {
                korgunProducts = _korgunService.GetProductsWithoutPictures();

            }
            catch (KorgunClientException ex)
            {
                processUpdatesForUpdateQueue = new RunTimeInfo()
                {
                    AdminComment = "Ürünler çekilemediğinden güncellemeler işlenemedi",
                    FinishedWithoutExceptions = false,
                    CheckedSystem = (int)Platform.KORGUN,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.Elapsed,
                    Operation = (int)OperationType.PROCESS_UPDATED_PRODUCTS_FOR_QUEUE
                };

                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.KORGUN,
                    Operation = (int)OperationType.CHECK_PRODUCTS_FOR_UPDATES,
                    RunTimeDate = DateTime.Now,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    FinishedWithoutExceptions = false,
                    AdminComment = "Ürünler sisteme alınamadı"
                });
            }

            var priceOrStockUpdatedProducts = new List<Models.Product>();

            //tüm ürünler çekiliyor
            var existingProducts = _productService.GetAllProductsAsIQueryable().Include(v => v.ProductVariants).ThenInclude(o => o.GeneratedProductVariants).ToList();

            List<Product> updatedProducts = new List<Product>();

            //güncellemeleri kontrol et
            foreach (var product in existingProducts)
            {
                var correspondingProductInKorgun = korgunProducts.Where(o => o.SKU == product.SKU).FirstOrDefault();

                //ürün silinmiş mi?
                if (correspondingProductInKorgun == null)
                    continue;


                bool hasChanges = false;
                List<ProductVariant> priceOrStockUpdatedVariants = new List<ProductVariant>();
                //her varyant için fiyat 1 ve fiyat 2 yi kontrol et
                foreach (var variant in product.ProductVariants)
                {
                    if (correspondingProductInKorgun != null)
                    {
                        var correspondingVariantInKorgun = correspondingProductInKorgun.ProductVariants.Where(o => o.Barcode == variant.Barcode).FirstOrDefault();

                        //varyant silinmiş??
                        if (correspondingVariantInKorgun == null)
                        {
                            continue;
                        }

                        //fiyat 1 kontrol
                        if (correspondingVariantInKorgun.Price != variant.Price)
                        {
                            variant.Price = correspondingVariantInKorgun.Price;
                            hasChanges = true;

                            if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                priceOrStockUpdatedVariants.Add(variant);
                        }

                        //fiyat 2 kontrol
                        if (correspondingVariantInKorgun.Price2 != variant.Price2)
                        {
                            variant.Price2 = correspondingVariantInKorgun.Price2;
                            hasChanges = true;

                            if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                priceOrStockUpdatedVariants.Add(variant);
                        }

                        var korgunconfigration = _korgunconfigurationService.GetConfigration();
                        //stok kontrolü
                        if (correspondingVariantInKorgun.StockQuantity != variant.StockQuantity - korgunconfigration.VirtualStockCount)
                        {
                            //sanal stok kontrolü
                            if (korgunconfigration.EnableVirtualStock)
                            {
                                //sanal stok kırılım noktası kontrolü
                                if (correspondingVariantInKorgun.StockQuantity > korgunconfigration.VirtualStockBreakdownCount)
                                {
                                    variant.StockQuantity = correspondingVariantInKorgun.StockQuantity + korgunconfigration.VirtualStockCount;
                                    hasChanges = true;

                                    if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                        priceOrStockUpdatedVariants.Add(variant);
                                }
                                else
                                {
                                    variant.StockQuantity = correspondingVariantInKorgun.StockQuantity;
                                    hasChanges = true;

                                    if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                        priceOrStockUpdatedVariants.Add(variant);
                                }
                            }
                            else
                            {
                                variant.StockQuantity = correspondingVariantInKorgun.StockQuantity;
                                hasChanges = true;

                                if (priceOrStockUpdatedVariants.Count(o => o.Barcode == variant.Barcode) == 0)
                                    priceOrStockUpdatedVariants.Add(variant);


                            }

                            //türetilmiş ürünlerin stok kontrolleri
                            foreach (var generatedProduct in variant.GeneratedProductVariants)
                            {
                                var quantityForGenerated = DerivedProductHelper.CalculateStockQuantityForGeneratedProduct(correspondingVariantInKorgun.StockQuantity, (int)generatedProduct.GeneratedPieceCount);
                                generatedProduct.StockQuantity = quantityForGenerated;
                            }

                        }


                        if (correspondingVariantInKorgun.OzKod1 != variant.OzKod1)
                        {
                            variant.OzKod1 = correspondingVariantInKorgun.OzKod1;
                            hasChanges = true;
                        }

                        if (correspondingVariantInKorgun.OzKod2 != variant.OzKod2)
                        {
                            variant.OzKod2 = correspondingVariantInKorgun.OzKod2;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod3 != variant.OzKod3)
                        {
                            variant.OzKod3 = correspondingVariantInKorgun.OzKod3;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod4 != variant.OzKod4)
                        {
                            variant.OzKod4 = correspondingVariantInKorgun.OzKod4;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod5 != variant.OzKod5)
                        {
                            variant.OzKod5 = correspondingVariantInKorgun.OzKod5;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod6 != variant.OzKod6)
                        {
                            variant.OzKod6 = correspondingVariantInKorgun.OzKod6;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod7 != variant.OzKod7)
                        {
                            variant.OzKod7 = correspondingVariantInKorgun.OzKod7;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod8 != variant.OzKod8)
                        {
                            variant.OzKod8 = correspondingVariantInKorgun.OzKod8;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod9 != variant.OzKod9)
                        {
                            variant.OzKod9 = correspondingVariantInKorgun.OzKod9;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod10 != variant.OzKod10)
                        {
                            variant.OzKod10 = correspondingVariantInKorgun.OzKod10;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod11 != variant.OzKod11)
                        {
                            variant.OzKod11 = correspondingVariantInKorgun.OzKod11;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod12 != variant.OzKod12)
                        {
                            variant.OzKod12 = correspondingVariantInKorgun.OzKod12;
                            hasChanges = true;
                        }

                        if (correspondingVariantInKorgun.OzKod13 != variant.OzKod13)
                        {
                            variant.OzKod13 = correspondingVariantInKorgun.OzKod13;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod14 != variant.OzKod14)
                        {
                            variant.OzKod14 = correspondingVariantInKorgun.OzKod14;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod15 != variant.OzKod15)
                        {
                            variant.OzKod15 = correspondingVariantInKorgun.OzKod15;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod16 != variant.OzKod16)
                        {
                            variant.OzKod16 = correspondingVariantInKorgun.OzKod16;
                            hasChanges = true;
                        }

                        if (correspondingVariantInKorgun.OzKod17 != variant.OzKod17)
                        {
                            variant.OzKod17 = correspondingVariantInKorgun.OzKod17;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod18 != variant.OzKod18)
                        {
                            variant.OzKod18 = correspondingVariantInKorgun.OzKod18;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod19 != variant.OzKod19)
                        {
                            variant.OzKod19 = correspondingVariantInKorgun.OzKod19;
                            hasChanges = true;
                        }


                        if (correspondingVariantInKorgun.OzKod20 != variant.OzKod20)
                        {
                            variant.OzKod20 = correspondingVariantInKorgun.OzKod20;
                            hasChanges = true;
                        }
                    }

                    if (hasChanges)
                        updatedProducts.Add(product);
                }

                //güncelleme almış varyant var
                if (priceOrStockUpdatedVariants.Count > 0)
                {
                    var updatedProduct = _productService.GetProducyByIdNonTracking(priceOrStockUpdatedVariants.First().ParentProductId);
                    updatedProduct.ProductVariants = priceOrStockUpdatedVariants;
                    priceOrStockUpdatedProducts.Add(updatedProduct);
                }
            }


            _productService.UpdateProducts(updatedProducts);

            sw.Stop();

            processUpdatesForUpdateQueue = AddUpdatedProductsQueue(priceOrStockUpdatedProducts);

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.KORGUN,
                Operation = (int)OperationType.CHECK_PRODUCTS_FOR_UPDATES,
                RunTimeDate = DateTime.Now,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                FinishedWithoutExceptions = true,
                AdminComment = "Ürün güncellemeleri sisteme aktarıldı"
            });
        }


        private RunTimeInfo AddUpdatedProductsQueue(List<Models.Product> priceOrStockUpdatedProducts)
        {
            var sw = new Stopwatch();
            sw.Start();

            if (priceOrStockUpdatedProducts == null)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.ALL_MARKETPLACES,
                    Operation = (int)OperationType.PROCESS_UPDATED_PRODUCTS_FOR_QUEUE,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    RunTimeDate = DateTime.Now,
                    AdminComment = "Güncellenen ürün kuyruğu null",
                    FinishedWithoutExceptions = true
                });
            }

            if(priceOrStockUpdatedProducts.Count == 0)
            {
                sw.Stop();
                return (new RunTimeInfo()
                {
                    CheckedSystem = (int)Platform.ALL_MARKETPLACES,
                    Operation = (int)OperationType.PROCESS_UPDATED_PRODUCTS_FOR_QUEUE,
                    RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                    RunTimeDate = DateTime.Now,
                    AdminComment = "Güncellenen ürün sayısı 0",
                    FinishedWithoutExceptions = true
                });
            }

            var trendyolActive = _activeMarketplaceService.TrendyolActive();
            var hepsiburadaActive = _activeMarketplaceService.HepsiburadaActive();
            List<UpdateQueue> updateQueueItems = new List<UpdateQueue>();
            foreach(var updatedProduct in priceOrStockUpdatedProducts.SelectMany(o => o.ProductVariants))
            {
                if (trendyolActive)
                {
                    if (_publishedProductService.IsProductVariantPublished(Marketplace.Trendyol, updatedProduct.Id))
                    {
                        updateQueueItems.Add(new UpdateQueue()
                        {
                            ProductId = updatedProduct.ParentProductId,
                                ProductVariantId = updatedProduct.Id,
                                Marketplace = (int)Marketplace.Trendyol
                        });
                    }
                }


                if (hepsiburadaActive)
                {
                    var product = _publishedProductService.GetPublishedProductForVariantIdAndMarketplace(updatedProduct.Id, Marketplace.Hepsiburada);
                    if(product != null)
                    {
                        if (product.Status == (int)PublishedProductStatus.ON_SALE)
                        {
                            updateQueueItems.Add(new UpdateQueue()
                            {
                                ProductId = updatedProduct.ParentProductId,
                                ProductVariantId = updatedProduct.Id,
                                Marketplace = (int)Marketplace.Hepsiburada
                            });
                        }
                    }
                }
            }

            _updateQueueService.Insert(updateQueueItems);
            sw.Stop();

            return (new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.ALL_MARKETPLACES,
                Operation = (int)OperationType.PROCESS_UPDATED_PRODUCTS_FOR_QUEUE,
                RunTime = sw.ElapsedMilliseconds.ToTimeSpan(),
                RunTimeDate = DateTime.Now,
                FinishedWithoutExceptions = true,
                AdminComment = "Ürün güncellemeleri pazaryerleri için sıraya alındı"
            });
        }

        public RunTimeInfo ProcessOrders()
        {
            var sw = new Stopwatch();
            sw.Start();

            var trendyolConfig = _trendyolConfigurationService.GetConfigration();

            var unprocessedTrendyolOrders = _orderService.GetOrdersForMarketplace(Marketplace.Trendyol).Where(o => o.ProcessedInKorgun == false && o.OrderDate> Convert.ToDateTime("2023-02-17 08:00:00.2780000"))
                                            .Include(o => o.OrderItems).Include(o => o.Customer).ThenInclude(o => o.Addresses)
                                            .Include(o => o.OrderItems).ThenInclude(p => p.ProductVariant).ThenInclude(o => o.ParentProduct).ToList();

            Dictionary<Exception, string> errorMessages = new Dictionary<Exception, string>();

            foreach (var newOrder in unprocessedTrendyolOrders)
            {
                string musteriKod = "";

                if (!string.IsNullOrWhiteSpace(newOrder.Customer.KorgunCustomerCode))
                {
                    musteriKod = newOrder.Customer.KorgunCustomerCode;
                }
                else
                {
                    try
                    {
                        musteriKod = _korgunService.CreateNewKorgunCustomer(newOrder.Customer);
                    }
                    catch (Exception ex)
                    {
                        _sqlErrorLogging.LogKorgunException(new KorgunException()
                        {
                            Action = "MUSTERI_OLUSTUR",
                            Date = DateTime.Now,
                            ErrorStackTrace = ex.StackTrace,
                            ErrorMessage = ex.Message
                        });
                        errorMessages.Add(ex, $"{newOrder.OrderNumber} numaralı siparişte müşteri kartı oluştururken hata oluştu.");

                        continue;
                    }
                }

                KorgunSatisParams satisFisParams = new KorgunSatisParams()
                {
                    KasaKod = trendyolConfig.KasaName,
                    PerKod = trendyolConfig.PersonelKod,
                    SatKod = trendyolConfig.SaticiKod,
                    MusteriKod = musteriKod
                };

                string kartNumara = "";
                try
                {
                    kartNumara = _korgunService.CreateSiparisKart(newOrder, satisFisParams);
                }
                catch (Exception ex)
                {
                    _sqlErrorLogging.LogKorgunException(new KorgunException()
                    {
                        Action = "SIPARIS_KART_OLUSTUR",
                        Date = DateTime.Now,
                        ErrorStackTrace = ex.StackTrace,
                        ErrorMessage = ex.Message
                    });
                    errorMessages.Add(ex, $"{newOrder.OrderNumber} numaralı siparişte sipariş kartı oluştururken hata oluştu.");

                    continue;
                }

                KorgunSiparisKartOdeParams korgunSiparisKartOdeParams = new KorgunSiparisKartOdeParams()
                {
                    OdemeTipi = trendyolConfig.OdemeTipi,
                    SatNo = kartNumara
                };

                try
                {
                    _korgunService.SiparisKartOde(newOrder, korgunSiparisKartOdeParams);
                }
                catch (Exception ex)
                {
                    _sqlErrorLogging.LogKorgunException(new KorgunException()
                    {
                        Action = "SIPARIS_KART_ODE",
                        Date = DateTime.Now,
                        ErrorStackTrace = ex.StackTrace,
                        ErrorMessage = ex.Message
                    });

                    errorMessages.Add(ex, $"{newOrder.OrderNumber} numaralı sipariş kartı ödenirken hata oluştu.");

                    continue;
                }

                try
                {
                    _korgunService.SiparisKartUrunEkle(newOrder, kartNumara);

                }
                catch (Exception ex)
                {
                    _sqlErrorLogging.LogKorgunException(new KorgunException()
                    {
                        Action = "KART_URUN_EKLE",
                        Date = DateTime.Now,
                        ErrorStackTrace = ex.StackTrace,
                        ErrorMessage = ex.Message
                    });

                    errorMessages.Add(ex, $"{newOrder.OrderNumber} numaralı siparişte sipariş kartına ürün eklenirken hata oluştu.");

                    continue;
                }

                newOrder.ProcessedInKorgun = true;
                newOrder.KorgunProcessedDate = DateTime.Now;

                _orderService.UpdateOrder(newOrder);
            }


            var hepsiburadaConfig = _hepsiburadaConfigurationService.GetConfigration();

            var unprocessedHepsiburadaOrders = _orderService.GetOrdersForMarketplace(Marketplace.Hepsiburada).Where(o => o.ProcessedInKorgun == false)
                                                .Include(o => o.OrderItems).Include(o => o.Customer).ThenInclude(o => o.Addresses)
                                                .Include(o => o.OrderItems).ThenInclude(p => p.ProductVariant).ThenInclude(o => o.ParentProduct).ToList();



            foreach (var newOrder in unprocessedHepsiburadaOrders)
            {
                string musteriKod = "";

                if (!string.IsNullOrWhiteSpace(newOrder.Customer.KorgunCustomerCode))
                {
                    musteriKod = newOrder.Customer.KorgunCustomerCode;
                }
                else
                {
                    try
                    {
                        musteriKod = _korgunService.CreateNewKorgunCustomer(newOrder.Customer);
                    }
                    catch (Exception ex)
                    {
                        _sqlErrorLogging.LogKorgunException(new KorgunException()
                        {
                            Action = "MUSTERI_OLUSTUR",
                            Date = DateTime.Now,
                            ErrorStackTrace = ex.StackTrace,
                            ErrorMessage = ex.Message
                        });
                        errorMessages.Add(ex, $"{newOrder.OrderNumber} numaralı siparişte müşteri kartı oluştururken hata oluştu.");

                        continue;
                    }
                }

                KorgunSatisParams satisFisParams = new KorgunSatisParams()
                {
                    KasaKod = hepsiburadaConfig.KasaName,
                    PerKod = hepsiburadaConfig.PersonelKod,
                    SatKod = hepsiburadaConfig.SaticiKod,
                    MusteriKod = musteriKod
                };

                string kartNumara = "";
                try
                {
                    kartNumara = _korgunService.CreateSiparisKart(newOrder, satisFisParams);
                }
                catch (Exception ex)
                {
                    _sqlErrorLogging.LogKorgunException(new KorgunException()
                    {
                        Action = "SIPARIS_KART_OLUSTUR",
                        Date = DateTime.Now,
                        ErrorStackTrace = ex.StackTrace,
                        ErrorMessage = ex.Message
                    });
                    errorMessages.Add(ex, $"{newOrder.OrderNumber} numaralı siparişte sipariş kartı oluştururken hata oluştu.");

                    continue;
                }

                KorgunSiparisKartOdeParams korgunSiparisKartOdeParams = new KorgunSiparisKartOdeParams()
                {
                    OdemeTipi = hepsiburadaConfig.OdemeTipi,
                    SatNo = kartNumara
                };

                try
                {
                    _korgunService.SiparisKartOde(newOrder, korgunSiparisKartOdeParams);
                }
                catch (Exception ex)
                {
                    _sqlErrorLogging.LogKorgunException(new KorgunException()
                    {
                        Action = "SIPARIS_KART_ODE",
                        Date = DateTime.Now,
                        ErrorStackTrace = ex.StackTrace,
                        ErrorMessage = ex.Message
                    });

                    errorMessages.Add(ex, $"{newOrder.OrderNumber} numaralı sipariş kartı ödenirken hata oluştu.");

                    continue;
                }

                try
                {
                    _korgunService.SiparisKartUrunEkle(newOrder, kartNumara);

                }
                catch (Exception ex)
                {
                    _sqlErrorLogging.LogKorgunException(new KorgunException()
                    {
                        Action = "KART_URUN_EKLE",
                        Date = DateTime.Now,
                        ErrorStackTrace = ex.StackTrace,
                        ErrorMessage = ex.Message
                    });

                    errorMessages.Add(ex, $"{newOrder.OrderNumber} numaralı siparişte sipariş kartına ürün eklenirken hata oluştu.");

                    continue;
                }

                newOrder.ProcessedInKorgun = true;
                newOrder.KorgunProcessedDate = DateTime.Now;

                _orderService.UpdateOrder(newOrder);

            }

            var adminComment = "";
            bool finishedWithoutExceptions;
            if (errorMessages.Count() > 0)
            {
                foreach (var errorMessage in errorMessages)
                {
                    adminComment += $" - Hata: {errorMessage.Key.Message}\n Sistem Mesajı: {errorMessage.Value}";
                }
                finishedWithoutExceptions = false;
            }
            else
            {
                if (unprocessedHepsiburadaOrders.Count == 0 && unprocessedTrendyolOrders.Count == 0)
                    adminComment = "İşlenmemiş sipariş sayısı 0";
                else
                    adminComment = "Siparişler başarıyla korgüne aktarıldı";
                finishedWithoutExceptions = true;
            }

            return new RunTimeInfo()
            {
                CheckedSystem = (int)Platform.KORGUN,
                RunTime = sw.Elapsed,
                Operation = (int)OperationType.PROCESS_NEW_ORDERS,
                RunTimeDate = DateTime.Now,
                FinishedWithoutExceptions = finishedWithoutExceptions,
                AdminComment = adminComment
            };
        }
    }
}

using Moq;
using NUnit.Framework;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using System;
using System.Collections.Generic;
using System.Text;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Exceptions;

namespace Pazaryeri.Test
{
    public class PriceCalculationServiceTests
    {
        private  IProductPriceCalculationService _productPriceCalculationService;
        private  IProductPriceCalculationService _productPriceCalculationServiceWithBeautifyPrices;
        private  Mock<IConfigurationService<TrendyolConfiguration>> _trendyolConfigMock;
        private  Mock<IPriceAdjustmentService> _priceAdjustmentMock;
        private  Mock<ICategoryService> _categoryMock;
        private  Mock<IConfigurationService<HepsiburadaConfiguration>> _hepsiburadaConfigurationService;
        private  Mock<IConfigurationService<KorgunConfiguration>> _korgunConfigurationService;
        private  Mock<IConfigurationService<KorgunConfiguration>> _korgunConfigurationServiceWithBeautifyPrices;

        [SetUp]
        public void Setup()
        {
            _trendyolConfigMock = new Mock<IConfigurationService<TrendyolConfiguration>>();
            _hepsiburadaConfigurationService = new Mock<IConfigurationService<HepsiburadaConfiguration>>();
            _korgunConfigurationService = new Mock<IConfigurationService<KorgunConfiguration>>();
            _korgunConfigurationServiceWithBeautifyPrices = new Mock<IConfigurationService<KorgunConfiguration>>();
            _categoryMock = new Mock<ICategoryService>();
            _priceAdjustmentMock = new Mock<IPriceAdjustmentService>();



            _priceAdjustmentMock.Setup(p => p.GetPriceAdjustmentForCategoryId(1, Marketplace.Hepsiburada)).Returns(new CategoryPriceAdjustment() { AdjustPercentage = 50 });
            _priceAdjustmentMock.Setup(p => p.GetPriceAdjustmentForCategoryId(2, Marketplace.Hepsiburada)).Returns((CategoryPriceAdjustment)null);

            _priceAdjustmentMock.Setup(p => p.GetPriceAdjustmentForCategoryId(1, Marketplace.Trendyol)).Returns(new CategoryPriceAdjustment() { AdjustPercentage = 25 });
            _priceAdjustmentMock.Setup(p => p.GetPriceAdjustmentForCategoryId(2, Marketplace.Trendyol)).Returns((CategoryPriceAdjustment)null);

            _categoryMock.Setup(c => c.GetCategoryByProductId(1)).Returns(new Category() { Id = 1 });
            _categoryMock.Setup(c => c.GetCategoryByProductId(2)).Returns(new Category() { Id = 2 });


            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(1, Marketplace.Hepsiburada)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Hepsiburada, AdjustmentPercentage = 20 });
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(2, Marketplace.Hepsiburada)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Hepsiburada, AdjustmentPercentage = 20, SalePrice = 100.05, ListPrice = 200.05 });
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(3, Marketplace.Hepsiburada)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Hepsiburada, AdjustmentPercentage = 20, ListPrice = 200.05});
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(4, Marketplace.Hepsiburada)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Hepsiburada, AdjustmentPercentage = 20, SalePrice = 100.05});
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(5, Marketplace.Hepsiburada)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Hepsiburada, SalePrice = 100.05});
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(7, Marketplace.Hepsiburada)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Hepsiburada, SalePrice = 100.05, ListPrice = 200.05});

            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(1, Marketplace.Trendyol)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Trendyol, AdjustmentPercentage = 20 });
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(2, Marketplace.Trendyol)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Trendyol, AdjustmentPercentage = 20, SalePrice = 100.05, ListPrice = 200.05 });
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(3, Marketplace.Trendyol)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Trendyol, AdjustmentPercentage = 20, ListPrice = 200.05});
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(4, Marketplace.Trendyol)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Trendyol, AdjustmentPercentage = 20, SalePrice = 100.05});
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(5, Marketplace.Trendyol)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Trendyol, SalePrice = 100.05});
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(7, Marketplace.Trendyol)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Trendyol, SalePrice = 100.05, ListPrice = 200.05});

            _korgunConfigurationService.Setup(t => t.GetConfigration())
                .Returns(new KorgunConfiguration()
                {
                    BeautifyPrices = true
                });

            _korgunConfigurationServiceWithBeautifyPrices.Setup(t => t.GetConfigration())
                .Returns(new KorgunConfiguration()
                {
                    BeautifyPrices = false
                });

            _productPriceCalculationService = new ProductPriceCalculationService(_trendyolConfigMock.Object, _priceAdjustmentMock.Object, _categoryMock.Object, _hepsiburadaConfigurationService.Object, _korgunConfigurationService.Object);
            _productPriceCalculationServiceWithBeautifyPrices = new ProductPriceCalculationService(_trendyolConfigMock.Object, _priceAdjustmentMock.Object, _categoryMock.Object, _hepsiburadaConfigurationService.Object, _korgunConfigurationServiceWithBeautifyPrices.Object); 
        }

        [TestCase(1, Marketplace.Hepsiburada, 119.99, 239.99)]
        [TestCase(2, Marketplace.Hepsiburada, 119.99, 239.99)]
        [TestCase(3, Marketplace.Hepsiburada, 119.99, 239.99)]
        [TestCase(4, Marketplace.Hepsiburada, 119.99, 239.99)]
        [TestCase(5, Marketplace.Hepsiburada, 99.99, 99.99)]
        [TestCase(7, Marketplace.Hepsiburada, 99.99, 199.99)]
        [TestCase(1, Marketplace.Trendyol, 119.99, 239.99)]
        [TestCase(2, Marketplace.Trendyol, 119.99, 239.99)]
        [TestCase(3, Marketplace.Trendyol, 119.99, 239.99)]
        [TestCase(4, Marketplace.Trendyol, 119.99, 239.99)]
        [TestCase(5, Marketplace.Trendyol, 99.99, 99.99)]
        [TestCase(7, Marketplace.Trendyol, 99.99, 199.99)]
        public void Expected_prices_when_product_price_exists(int id, Marketplace marketplace, double expectedSalePrice, double expectedListPrice)
        {
            ProductVariant productVariant = new ProductVariant()
            {
                Id = id,
                Price = 200,
                Price2 = 100,
                ParentProductId = 1
            };

            var result = _productPriceCalculationService.CalculatePriceForMarketplace(productVariant, marketplace);

            Assert.Multiple(() =>
            {
                Assert.That(result.ListPrice, Is.EqualTo(expectedListPrice), "Liste Fiyatı");
                Assert.That(result.SalePrice, Is.EqualTo(expectedSalePrice), "Satış Fiyatı");
            });
        }

        [TestCase(1, Marketplace.Hepsiburada, 120, 240)]
        [TestCase(2, Marketplace.Hepsiburada, 120, 240)]
        [TestCase(3, Marketplace.Hepsiburada, 120, 240)]
        [TestCase(4, Marketplace.Hepsiburada, 120, 240)]
        [TestCase(5, Marketplace.Hepsiburada, 100, 100)]
        [TestCase(7, Marketplace.Hepsiburada, 100, 200)]
        [TestCase(1, Marketplace.Trendyol, 120, 240)]
        [TestCase(2, Marketplace.Trendyol, 120, 240)]
        [TestCase(3, Marketplace.Trendyol, 120, 240)]
        [TestCase(4, Marketplace.Trendyol, 120, 240)]
        [TestCase(5, Marketplace.Trendyol, 100, 100)]
        [TestCase(7, Marketplace.Trendyol, 100, 200)]
        public void ExpectedNonBeautifiedPrices(int id, Marketplace marketplace, int expectedSalePrice, int expectedListPrice)
        {
            ProductVariant productVariant = new ProductVariant()
            {
                Id = id,
                Price = 200,
                Price2 = 100,
                ParentProductId = 1
            };

            var result = _productPriceCalculationServiceWithBeautifyPrices.CalculatePriceForMarketplace(productVariant, marketplace);

            Assert.Multiple(() =>
            {
                Assert.That(result.ListPrice, Is.EqualTo(expectedListPrice), "Liste Fiyatı");
                Assert.That(result.SalePrice, Is.EqualTo(expectedSalePrice), "Satış Fiyatı");
            });
        }

        [TestCase(1, Marketplace.Hepsiburada, 200, 300)]
        [TestCase(4, Marketplace.Trendyol, 200, 300)]
        public void Should_throw_exception_when_saleprice_is_greater_than_list_price(int id, Marketplace marketplace, double price1, double price2)
        {
            ProductVariant productVariant = new ProductVariant()
            {
                Id = id,
                Price = price1,
                Price2 = price2,
                ParentProductId = 1
            };
            Assert.Throws<ProductException>(() => _productPriceCalculationService.CalculatePriceForMarketplace(productVariant, marketplace));
        }


        [TestCase(100, Marketplace.Hepsiburada)]
        [TestCase(100, Marketplace.Trendyol)]
        public void Price_mapping_should_throw_exception_when_only_listprice_exists(int variantId, Marketplace marketplace)
        {
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(100, Marketplace.Hepsiburada)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Hepsiburada, ListPrice = 200.05 });
            _priceAdjustmentMock.Setup(p => p.GetMarketplaceProductPriceForMarketplace(100, Marketplace.Trendyol)).Returns(new MarketplaceProductPrice() { Marketplace = (int)Marketplace.Trendyol, ListPrice = 200.05 });

            ProductVariant productVariant = new ProductVariant()
            {
                Id = variantId,
                Price = 200,
                Price2 = 100,
                ParentProductId = 1
            };
            Assert.Throws<ProductException>(() => _productPriceCalculationService.CalculatePriceForMarketplace(productVariant, marketplace));
        }

        
        [Test]
        public void Zero_price_shouldnt_throw_error()
        {
            var product = new ProductVariant()
            {
                Price = 0.0,
                ParentProductId = 1
            };

            var result = _productPriceCalculationService.CalculatePriceForMarketplace(product, Marketplace.Trendyol);


            Assert.Multiple(() =>
            {
                Assert.That(result.ListPrice, Is.EqualTo(0), "Liste Fiyatı");
                Assert.That(result.SalePrice, Is.EqualTo(0), "Satış Fiyatı");
            });


        }


        [TestCase(100, null, Marketplace.Hepsiburada, 149.99, 149.99)]
        [TestCase(200 , 100, Marketplace.Hepsiburada, 149.99 , 299.99)]
        [TestCase(181,100, Marketplace.Hepsiburada, 149.99 , 271.99)]
        [TestCase(100, null, Marketplace.Trendyol, 124.99, 124.99)]
        [TestCase(109.99, 70.84, Marketplace.Trendyol, 88.99, 136.99 )]
        public void Expected_prices_when_both_general_and_category_adjustment_exists(double price1 , double price2, Marketplace marketplace, double salePrice, double listPrice)
        {
            _trendyolConfigMock.Setup(t => t.GetConfigration())
                .Returns(new TrendyolConfiguration() { PriceAdjustmentPercentage = 10 });

            _hepsiburadaConfigurationService.Setup(h => h.GetConfigration())
                .Returns(new HepsiburadaConfiguration() { PriceAdjustmentPercentage = 20 });

            var product = new ProductVariant()
            {
                ParentProductId = 1,
                Price = price1,
                Price2 = price2
            };

            var result = _productPriceCalculationService.CalculatePriceForMarketplace(product, marketplace);


            Assert.Multiple(() =>
            {
                Assert.That(result.ListPrice, Is.EqualTo(listPrice), "Liste Fiyatı");
                Assert.That(result.SalePrice, Is.EqualTo(salePrice), "Satış Fiyatı");
            });

        }

        [TestCase(100, null, Marketplace.Hepsiburada, 119.99, 119.99)]
        [TestCase(200, 100, Marketplace.Hepsiburada, 119.99, 239.99)]
        [TestCase(100, null, Marketplace.Trendyol, 109.99, 109.99)]
        [TestCase(200, 100, Marketplace.Trendyol, 109.99, 219.99)]
        public void Expected_prices_when_only_general_adjustment_exists(double price1, double price2, Marketplace marketplace, double salePrice, double listPrice)
        {
            _trendyolConfigMock.Setup(t => t.GetConfigration())
                .Returns(new TrendyolConfiguration() { PriceAdjustmentPercentage = 10 });

            _hepsiburadaConfigurationService.Setup(h => h.GetConfigration())
                .Returns(new HepsiburadaConfiguration() { PriceAdjustmentPercentage = 20 });

            var product = new ProductVariant()
            {
                ParentProductId = 2,
                Price = price1,
                Price2 = price2
            };

            var result = _productPriceCalculationService.CalculatePriceForMarketplace(product, marketplace);


            Assert.Multiple(() =>
            {
                Assert.That(result.ListPrice, Is.EqualTo(listPrice), "Liste Fiyatı");
                Assert.That(result.SalePrice, Is.EqualTo(salePrice), "Satış Fiyatı");
            });
        }


        [TestCase(100, null, Marketplace.Hepsiburada, 149.99, 149.99)]
        [TestCase(200, 100, Marketplace.Hepsiburada, 149.99, 299.99)]
        [TestCase(181, 100, Marketplace.Hepsiburada, 149.99, 271.99)]
        [TestCase(100, null, Marketplace.Trendyol, 124.99, 124.99)]
        [TestCase(109.99, 70.84, Marketplace.Trendyol, 88.99, 136.99)]
        public void Expected_prices_when_only_category_adjustment_exists(double price1, double price2, Marketplace marketplace, double salePrice, double listPrice)
        {
            _trendyolConfigMock.Setup(t => t.GetConfigration())
                .Returns(new TrendyolConfiguration() { PriceAdjustmentPercentage = null });

            _hepsiburadaConfigurationService.Setup(h => h.GetConfigration())
                .Returns(new HepsiburadaConfiguration() { PriceAdjustmentPercentage = null });

            var product = new ProductVariant()
            {
                ParentProductId = 1,
                Price = price1,
                Price2 = price2
            };

            var result = _productPriceCalculationService.CalculatePriceForMarketplace(product, marketplace);


            Assert.Multiple(() =>
            {
                Assert.That(result.ListPrice, Is.EqualTo(listPrice), "Liste Fiyatı");
                Assert.That(result.SalePrice, Is.EqualTo(salePrice), "Satış Fiyatı");
            });
        }


        [TestCase(100, null, Marketplace.Hepsiburada, 99.99, 99.99)]
        [TestCase(200, 100, Marketplace.Hepsiburada, 99.99, 199.99)]
        [TestCase(181, 100, Marketplace.Hepsiburada, 99.99, 180.99)]
        [TestCase(100, null, Marketplace.Trendyol, 99.99, 99.99)]
        [TestCase(109.99, 70.84, Marketplace.Trendyol, 70.99, 109.99)]
        public void Expected_prices_when_no_adjustment_exists(double price1, double price2, Marketplace marketplace, double salePrice, double listPrice)
        {
            _trendyolConfigMock.Setup(t => t.GetConfigration())
                .Returns(new TrendyolConfiguration() { PriceAdjustmentPercentage = null });

            _hepsiburadaConfigurationService.Setup(h => h.GetConfigration())
                .Returns(new HepsiburadaConfiguration() { PriceAdjustmentPercentage = null });

            var product = new ProductVariant()
            {
                ParentProductId = 2,
                Price = price1,
                Price2 = price2
            };

            var result = _productPriceCalculationService.CalculatePriceForMarketplace(product, marketplace);

            Assert.Multiple(() =>
            {
                Assert.That(result.ListPrice, Is.EqualTo(listPrice), "Liste Fiyatı");
                Assert.That(result.SalePrice, Is.EqualTo(salePrice), "Satış Fiyatı");
            });
        }

    }
}

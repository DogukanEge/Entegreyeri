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
    public class PassiveProductService : IPassiveProductService
    {
        private readonly IRepository<PassiveProduct> _passiveProductRepository;
        private readonly IRepository<Product> _productRepository;

        public PassiveProductService(IRepository<PassiveProduct> passiveProductRepository,
                                     IRepository<Product> productRepository)
        {
            _passiveProductRepository = passiveProductRepository;
            _productRepository = productRepository;
        }

        public void Delete(PassiveProduct passiveProduct)
        {
            if (passiveProduct == null)
                throw new ArgumentNullException(nameof(passiveProduct));

            _passiveProductRepository.Delete(passiveProduct);
        }

        public IQueryable<PassiveProduct> GetAllAsIQueryable()
        {
            return _passiveProductRepository.TableNoTracking;
        }

        public PassiveProduct GetPassiveProduct(int entityId, PassiveEntityType type, Marketplace marketplace)
        {
            return _passiveProductRepository.TableNoTracking
                    .Where(o => o.EntityId == entityId && o.PassiveType == type && o.Marketplace == marketplace)
                    .SingleOrDefault();
        }

        public PassiveProduct GetPassiveProductById(int id)
        {
            if (id == 0)
                return null;

            return _passiveProductRepository.GetById(id);
        }

        public void Insert(PassiveProduct passiveProduct)
        {
            if (passiveProduct == null)
                throw new ArgumentNullException(nameof(passiveProduct));

            _passiveProductRepository.Insert(passiveProduct);
        }

        public bool IsPassive(int entityId, PassiveEntityType type, Marketplace marketplace)
        {
            if (entityId == 0)
                return false;

            return _passiveProductRepository.TableNoTracking.Where(o => o.EntityId == entityId && o.PassiveType == type && o.Marketplace == marketplace).Any();
        }

        public bool IsPassive(Category category, Marketplace marketplace)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            return _passiveProductRepository.TableNoTracking.Where(o => o.EntityId == category.Id && o.Marketplace == marketplace && o.PassiveType == PassiveEntityType.CATEGORY).Any();
        }

        public bool IsPassive(Brand brand, Marketplace marketplace)
        {
            if (brand == null)
                throw new ArgumentNullException(nameof(brand));

            return _passiveProductRepository.TableNoTracking.Where(o => o.EntityId == brand.Id && o.Marketplace == marketplace && o.PassiveType == PassiveEntityType.BRAND).Any();
        }

        public bool IsPassive(Product product, Marketplace marketplace)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            return _passiveProductRepository.TableNoTracking.Where(o => o.EntityId == product.Id && o.Marketplace == marketplace && o.PassiveType == PassiveEntityType.PRODUCT).Any();
        }

        public bool IsProductPassive(int productId, Marketplace marketplace)
        {
            var product = _productRepository.TableNoTracking.Where(o => o.Id == productId).Include(o => o.Category).Include(o => o.KorgunBrand).SingleOrDefault();
            var productPassive = IsPassive(product, marketplace);

            if (productPassive)
                return true;

            var productsCategoryIsPassive = IsPassive(product.Category, marketplace);

            if (productsCategoryIsPassive)
                return true;

            return IsPassive(product.KorgunBrand, marketplace);
        }
    }
}

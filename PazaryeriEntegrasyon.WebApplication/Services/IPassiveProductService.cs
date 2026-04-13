using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IPassiveProductService
    {
        void Insert(PassiveProduct passiveProduct);

        void Delete(PassiveProduct passiveProduct);

        PassiveProduct GetPassiveProductById(int id);

        PassiveProduct GetPassiveProduct(int entityId, PassiveEntityType type, Marketplace marketplace);

        bool IsProductPassive(int productId, Marketplace marketplace);

        bool IsPassive(int entityId, PassiveEntityType type, Marketplace marketplace);

        bool IsPassive(Category category, Marketplace marketplace);

        bool IsPassive(Brand brand, Marketplace marketplace);

        bool IsPassive(Product product, Marketplace marketplace);

        IQueryable<PassiveProduct> GetAllAsIQueryable();
    }
}

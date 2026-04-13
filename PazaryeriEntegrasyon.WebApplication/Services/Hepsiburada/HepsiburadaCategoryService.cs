using HBClient.Api;
using HBClient.Model;
using PazaryeriEntegrasyon.WebApplication.Cache;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public class HepsiburadaCategoryService : IHepsiburadaCategoryService
    {
        #region Fields
        private readonly CatalogController _catalogController;
        private readonly IConfigurationService<HepsiburadaConfiguration> _configService;
        private readonly IMemoryCacheManager _memoryCacheManager;
        #endregion

        #region Ctor

        public HepsiburadaCategoryService(CatalogController catalogController,
                                          IConfigurationService<HepsiburadaConfiguration> configService,
                                          IMemoryCacheManager memoryCacheManager)
        {
            _catalogController = catalogController;
            _configService = configService;
            _memoryCacheManager = memoryCacheManager;
        }
        #endregion

        #region Methods

        private Authenticate GetAuthToken()
        {
            var authToken = _memoryCacheManager.Get<Authenticate>("HBToken");

            if (authToken != null)
                return authToken;

            var config = _configService.GetConfigration();

            if (config == null)
                throw new ArgumentNullException();

            var authReq = new AuthRequest()
            {
                AuthenticationType = "INTEGRATOR",
                Password = config.APIPassword,
                Username = config.APIUsername
            };

            var auth = _catalogController.GetAuthTokenWithPOST(authReq);

            _memoryCacheManager.Set(auth, "HBToken", 2);

            return auth;
        }

        public List<CategoryDTO> GetAllCategories()
        {
            int pageSize = 2000;
            int pageNumber = 0;

            var response = _catalogController.GetAllCategoriesWithGET( pageNumber, pageSize);

            List<CategoryDTO> categories = new List<CategoryDTO>();

            while(response.Number != response.TotalPages)
            {
                foreach (var category in response.Categories)
                    categories.Add(category);

                pageNumber += 1;
                response = _catalogController.GetAllCategoriesWithGET( pageNumber, pageSize);
            }

            return categories;
        }

        public CategoryAttributes GetCategoryAttributes(long categoryId)
        {
            return _catalogController.GetCategoryAttributesWithGET( categoryId);
        }

        public CategoryAttributeValues GetAttributeValues(long categoryId, string attributeId)
        {
            var pageNumber = 0;
            var attrValues = _catalogController.GetAttributeValuesWithGET( categoryId, attributeId, pageNumber, 1000);
            var last = attrValues.Last;
            while (!last)
            {
                pageNumber++;
                var attributeValues = _catalogController.GetAttributeValuesWithGET( categoryId, attributeId, pageNumber, 1000);
                last = attributeValues.Last;
                foreach(var attr in attributeValues.AttributeValues)
                {
                    attrValues.AttributeValues.Add(attr);
                }
            }

            return attrValues;
        }
        #endregion
    }
}

using PazaryeriEntegrasyon.WebApplication.Util;
using System;
using System.Collections.Generic;
using TrendyolClient.Api;
using TrendyolClient.Model;

namespace PazaryeriEntegrasyon.WebApplication.Services.Trendyol
{
    public class TrendyolBrandService : ITrendyolBrandService
    {
        private readonly IBrandControllerApi _brandControllerApi;
        private readonly TrendyolHelper _trendyolHelper;

        public TrendyolBrandService(IBrandControllerApi brandControllerApi,
                                    TrendyolHelper trendyolHelper)
        {
            _brandControllerApi = brandControllerApi;
            _trendyolHelper = trendyolHelper;

            _trendyolHelper.SetUserAgent(_brandControllerApi);
        }


        public List<Brand> GetBrandsByName(string name)
        {
            return _brandControllerApi.GetBrandsByUsingGET(name);
        }

        public List<Brand> GetPagedBrands(int? page = 1, int? pageSize = 1)
        {
            return _brandControllerApi.GetPagedBrands(page, pageSize).Brands;
        }
    }
}

using Newtonsoft.Json;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.External.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.External
{
    public static class EYCDNRequest
    {
        public static async Task<HttpResponseMessage> CreateCompanyOnCDN(CompanyInfo companyInfo)
        {
            var client = new HttpClient();
            var jsonData = JsonConvert.SerializeObject(companyInfo);
            return await client.PostAsync($"{ApplicationDefaults.EntegreYeriCDNURL}/Company/Create", new StringContent(jsonData, Encoding.UTF8, "application/json"));
        }
    }
}

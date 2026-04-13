using System;
using System.Collections.Generic;
using Korgun;
using Korgun.Model;
using System.Linq;
using System.Diagnostics;
using HBClient.Api;
using HBClient.Model;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Text;

namespace Sample
{
    class Program
    {
        static void Main(string[] args)
        {

            for (int i = 0; i < 100; i++)
            {
                var prefix = "EY-";
                Random random = new Random();
                const string chars = "0123456789ERTYUOPASDFGHJKLZCVBNM";
                var generated10Digit = new string(Enumerable.Repeat(chars, 10)
                    .Select(s => s[random.Next(s.Length)]).ToArray());

                Console.WriteLine(prefix + generated10Digit);

            }


            //var products = new List<HBClient.Model.Product>();

            //var x = new CatalogController();







            //var req = new AuthRequest()
            //{
            //    AuthenticationType = "INTEGRATOR",
            //    Username = "printertoner_dev",
            //    Password = "Hb12345!"
            //};

            //var authToken = x.GetAuthTokenWithPOST(req);

            //var f = x.ImportProductWithPOST(authToken, products);


            //KorgunEntegrasyon korgunEntegrasyon = new KorgunEntegrasyon();
            //var products = korgunEntegrasyon.GetProducts();
            //var xqwe = korgunEntegrasyon.GetProductStoks();

            //var apiInstance = new TrendyolClient.Api.BrandControllerApi();
            //var categoryInstance = new TrendyolClient.Api.ProductCategoryControllerApi();
            //var x = apiInstance.GetBrandsByUsingGET("samsung");

            //CategoryTreeDTO categoryTrees = categoryInstance.GetCategoryTreeUsingGET();

            //List<NodeDTO> flatCategoryNodes = categoryTrees.Categories.Map(p => true, (NodeDTO n) => { return n.SubCategories; }).ToList();

            //List<NodeDTO> leafCategoryNodes = flatCategoryNodes.Where(c => c.SubCategories.Count == 0).ToList();

            //List<CategoryDTO> categoryAttributes = new List<CategoryDTO>();

            //foreach (var leafNode in leafCategoryNodes)
            //{
            //    categoryAttributes.Add(categoryInstance.GetCategoryAttributesUsingGET(leafNode.Id));
            //}


            //List<Korgun.Model.UreticiTip> ureticiTips = korgunEntegrasyon.GetUreticiTip();
            //List<Korgun.Model.UreticiMarka> ureticiMarkas = korgunEntegrasyon.GetUreticiMarka();
            //Korgun.Model.GetKorgunProductRequest getKorgunProductParams = new Korgun.Model.GetKorgunProductRequest();
            //List<StokTip> stokTips = korgunEntegrasyon.GetStokTip();
            //List<StokGrup> stokGrups = korgunEntegrasyon.GetStokGrup();
            //List<Beden> bedens = korgunEntegrasyon.GetAllBeden();

            //List<Korgun.Model.GrupKod> grupKods = korgunEntegrasyon.GetAllGrupKod();
            //List<Korgun.Model.KorgunProduct> korgunProducts = korgunEntegrasyon.GetProducts(getKorgunProductParams);


            //foreach(UreticiMarka ureticiMarka in ureticiMarkas)
            //{
            //    Console.WriteLine($"{ureticiMarka.Kod}'a ait UreticiKodu == ureticiMarka.Kod total= {korgunProducts.Where(o => o.UreticiKodu == ureticiMarka.Kod).Count()}");
            //}

            //foreach (UreticiMarka ureticiMarka in ureticiMarkas)
            //{
            //    Console.WriteLine($"{ureticiMarka.Kod} ' a ait UreticiKodu == ureticiMarka.Marka total= {korgunProducts.Where(o => o.UreticiKodu == ureticiMarka.Marka).Count()}");
            //}

            //foreach (UreticiMarka ureticiMarka in ureticiMarkas)
            //{
            //    Console.WriteLine($"{ureticiMarka.Tanim}' o.UreticiKoduTnm == ureticiMarka.Tanim a ait total= {korgunProducts.Where(o => o.UreticiKoduTnm == ureticiMarka.Tanim).Count()}");
            //}

            //foreach (UreticiTip ureticiTip in ureticiTips)
            //{
            //    Console.WriteLine($"{ureticiTip.Kod}' a ait o.UreticiKodu == ureticiTip.Kod). total= {korgunProducts.Where(o => o.UreticiKodu == ureticiTip.Kod).Count()}");
            //}

            //foreach (UreticiTip ureticiTip in ureticiTips)
            //{
            //    Console.WriteLine($"{ureticiTip.Kod}' a ait  o.UreticiKodu == ureticiTip.Kod total= {korgunProducts.Where(o => o.UreticiKodu == ureticiTip.Kod).Count()}");
            //}

            //foreach (UreticiTip ureticiTip in ureticiTips)
            //{
            //    Console.WriteLine($"{ureticiTip.Tanim} ' a ait o.UreticiKoduTnm == ureticiTip.Tanim total= {korgunProducts.Where(o => o.UreticiKoduTnm == ureticiTip.Tanim).Count()}");
            //}



            //Console.ReadKey();
        }
    }
}

using Korgun.Model;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ParameterModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Korgun
{
    public interface IKorgunService
    {
        Customer GetCustomerByTc(string tcIdentityNumber);

        /// <summary>
        /// Yeni bir müşteri açmak için kullanılır.
        /// </summary>
        /// <param name="customer"></param>
        /// <returns>Oluşan müşteri kodu.</returns>
        string CreateNewKorgunCustomer(Customer customer);

        string CreateSiparisKart(Order order, KorgunSatisParams korgunParams);

        string SiparisKartOde(Order order, KorgunSiparisKartOdeParams siparisKartOdeParams);


        string SiparisKartUrunEkle(Order order, string satNo);


        /// <summary>
        /// Barkoda göre ürün çekmek için kullanılır.
        /// Varyantlı olarak ürün hiçbir zaman dönmez
        /// </summary>
        /// <param name="barcode"></param>
        /// <returns></returns>
        Product GetProductByBarcode(string barcode, bool fetchWithPictures);


        List<ProductVariantPicture> GetVariantPicture(ProductVariant variant, string skod);

        List<KorgunProductPicture> GetAllPictures();

        ICollection<Product> GetProducts();

        /// <summary>
        /// Stok Kodu verilen ürünleri varyantlı olarak döndürür.
        /// </summary>
        /// <param name="stokKodu">SKOD, UKod, UrunKodu</param>
        /// <returns></returns>
        ICollection<Product> GetProductsBySKod(string stokKodu, bool fetchWithPictures);

        /// <summary>
        /// Kategori özel koddan çekiliyor ise ürünleride beraberinde döndürür.
        /// </summary>
        /// <param name="categoryColumn">Kategorinin alınacağı sütun</param>
        /// <param name="korgunProducts">Kategori özelkoddan alınıyor ise ürünlerde döner</param>
        /// <returns></returns>
        List<Category> GetKorgunCategories(CategoryColumn categoryColumn, out List<Product> korgunProducts, bool fetchProducts = true);

        List<Product> GetProductsWithoutPictures();

        List<Brand> GetKorgunBrands(BrandColumn brandColumn);

        void ResetPictures();

    }
}

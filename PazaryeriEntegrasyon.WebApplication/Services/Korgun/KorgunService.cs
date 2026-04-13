using Korgun;
using Korgun.Common.Exceptions;
using Korgun.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory.ValueGeneration.Internal;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Factory;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ParameterModels;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using PazaryeriEntegrasyon.WebApplication.Util;
using PazaryeriEntegrasyon.WebApplication.Util.Mapper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Korgun
{
    public class KorgunService : IKorgunService
    {
        #region Fields
        private readonly IKorgunEntegrasyon _korgunEntegrasyon;
        private readonly IRepository<ProductVariantPicture> _pictureRepository;
        private readonly IColumnMappingService _columnMappingService;
        private readonly IConfigurationService<KorgunConfiguration> _korgunConfigurationService;
        private readonly IRepository<Brand> _brandRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly KorgunEntegrasyonFactory _korgunEntegrasyonFactory;
        private readonly KorgunConfiguration KorgunConfiguration;
        private readonly IRepository<ProductVariant> _productVariantRepository;
        #endregion

        #region Ctor
        public KorgunService(IColumnMappingService columnMappingService,
                             IConfigurationService<KorgunConfiguration> korgunConfigurationService,
                             IRepository<Brand> brandRepository,
                             IRepository<Category> categoryRepository,
                             KorgunEntegrasyonFactory korgunEntegrasyonFactory,
                             IRepository<ProductVariantPicture> pictureRepository,
                             IRepository<ProductVariant> productVariantRepository)
        {

            _columnMappingService = columnMappingService;
            _korgunConfigurationService = korgunConfigurationService;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
            _korgunEntegrasyonFactory = korgunEntegrasyonFactory;

            _korgunEntegrasyon = _korgunEntegrasyonFactory.Create();
            KorgunConfiguration = _korgunConfigurationService.GetConfigration();
            _pictureRepository = pictureRepository;
            _productVariantRepository = productVariantRepository;
        }
        #endregion

        #region Private Methods

        public string SanitizeString(string str)
        {
            str = StringHelper.RemoveDiacritics(str);
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_' || c == ' ' || c == '\\' || c == '*')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private Product MapKorgunProductToProduct(KorgunProduct korgunProduct, List<KorgunProduct> korgunProductVariants, string basePictureFolder, string webServiceUrl, ColumnMapping columnMappings,
                                                 List<Brand> existingBrands, List<Category> existingCategories, bool fetchPictures)
        {
            //Marka kontrolü ev eşleştirilmesi
            Data.Constants.BrandColumn brandColumn = columnMappings.BrandColumn;
            string brandValue = string.Empty;
            int brandId;
            switch (brandColumn)
            {
                case Data.Constants.BrandColumn.UMarkaTnm:
                    brandValue = korgunProduct.UMarkaTnm;
                    break;
                case Data.Constants.BrandColumn.UreticiKoduTnm:
                    brandValue = korgunProduct.UreticiKoduTnm;
                    break;
                default:
                    break;
            }

            //bilinmeyen marka ise hata oluştur
            if (existingBrands.Where(o => o.Name == brandValue).Count() == 0)
                throw new Exception($"{korgunProduct.UrunKodu} urun kodlu urunde bilinmeyen marka degeri");

            //markanın id değerinin çekilmesi
            brandId = existingBrands.Where(o => o.Name == brandValue).Select(o => o.Id).FirstOrDefault();

            //Kategori kontrolü ve eşleştirilmesi
            Data.Constants.CategoryColumn categoryColumn = columnMappings.CategoryColumn;
            string categoryValue = string.Empty;
            int categoryId;

            switch (categoryColumn)
            {
                case Data.Constants.CategoryColumn.GrupKodTnm:
                    categoryValue = korgunProduct.GRUPKODTnm;
                    break;

                case Data.Constants.CategoryColumn.StokTipTnm:
                    categoryValue = korgunProduct.StokTipTnm;
                    break;

                case CategoryColumn.OzelKod1:
                    categoryValue = korgunProduct.OzKod1;
                    break;

                case CategoryColumn.OzelKod2:
                    categoryValue = korgunProduct.OzKod2;
                    break;

                case CategoryColumn.OzelKod3:
                    categoryValue = korgunProduct.OzKod3;
                    break;

                case CategoryColumn.OzelKod4:
                    categoryValue = korgunProduct.OzKod4;
                    break;

                case CategoryColumn.OzelKod5:
                    categoryValue = korgunProduct.OzKod5;
                    break;

                case CategoryColumn.OzelKod6:
                    categoryValue = korgunProduct.OzKod6;
                    break;

                case CategoryColumn.OzelKod7:
                    categoryValue = korgunProduct.OzKod7;
                    break;

                case CategoryColumn.OzelKod8:
                    categoryValue = korgunProduct.OzKod8;
                    break;

                case CategoryColumn.OzelKod9:
                    categoryValue = korgunProduct.OzKod9;
                    break;

                case CategoryColumn.OzelKod10:
                    categoryValue = korgunProduct.OzKod10;
                    break;

                case CategoryColumn.OzelKod11:
                    categoryValue = korgunProduct.OzKod11;
                    break;

                case CategoryColumn.OzelKod12:
                    categoryValue = korgunProduct.OzKod12;
                    break;

                case CategoryColumn.OzelKod13:
                    categoryValue = korgunProduct.OzKod13;
                    break;

                case CategoryColumn.OzelKod14:
                    categoryValue = korgunProduct.OzKod14;
                    break;

                case CategoryColumn.OzelKod15:
                    categoryValue = korgunProduct.OzKod15;
                    break;

                case CategoryColumn.OzelKod16:
                    categoryValue = korgunProduct.OzKod16;
                    break;


                case CategoryColumn.OzelKod17:
                    categoryValue = korgunProduct.OzKod17;
                    break;


                case CategoryColumn.OzelKod18:
                    categoryValue = korgunProduct.OzKod18;
                    break;


                case CategoryColumn.OzelKod19:
                    categoryValue = korgunProduct.OzKod19;
                    break;


                case CategoryColumn.OzelKod20:
                    categoryValue = korgunProduct.OzKod20;
                    break;

                default:
                    break;
            }

            if (existingCategories.Where(o => o.Name == categoryValue).Count() == 0)
                throw new Exception($"{korgunProduct.UrunKodu} urun kodlu urunde bilinmeyen kategori degeri");

            categoryId = existingCategories.Where(o => o.Name == categoryValue).Select(o => o.Id).FirstOrDefault();

            List<KorgunProductPicture> productPictures = new List<KorgunProductPicture>();

            if (fetchPictures)
            {
                try
                {
                    productPictures = _korgunEntegrasyon.GetStokResim(korgunProduct.UrunKodu).Where(o => !string.IsNullOrEmpty(o.PictureURL)).ToList();
                }
                catch (KorgunClientException)
                {
                    System.Threading.Thread.Sleep(1000 * 2);
                    productPictures = _korgunEntegrasyon.GetStokResim(korgunProduct.UrunKodu).Where(o => !string.IsNullOrEmpty(o.PictureURL)).ToList();
                }
            }
            var productName = "";

            if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.Name)
            {
                productName = korgunProduct.UrunTanim;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod1)
            {
                productName = korgunProduct.OzKod1;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod2)
            {
                productName = korgunProduct.OzKod2;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod3)
            {
                productName = korgunProduct.OzKod3;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod4)
            {
                productName = korgunProduct.OzKod4;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod5)
            {
                productName = korgunProduct.OzKod5;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod6)
            {
                productName = korgunProduct.OzKod6;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod7)
            {
                productName = korgunProduct.OzKod7;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod8)
            {
                productName = korgunProduct.OzKod8;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod9)
            {
                productName = korgunProduct.OzKod9;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod10)
            {
                productName = korgunProduct.OzKod10;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod11)
            {
                productName = korgunProduct.OzKod11;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod12)
            {
                productName = korgunProduct.OzKod12;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod13)
            {
                productName = korgunProduct.OzKod13;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod14)
            {
                productName = korgunProduct.OzKod14;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod15)
            {
                productName = korgunProduct.OzKod15;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod16)
            {
                productName = korgunProduct.OzKod16;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod17)
            {
                productName = korgunProduct.OzKod17;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod18)
            {
                productName = korgunProduct.OzKod18;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod19)
            {
                productName = korgunProduct.OzKod19;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.OzelKod20)
            {
                productName = korgunProduct.OzKod20;
            }
            else if (KorgunConfiguration.ProductNameColumn == ProductNameColumn.Not)
            {
                productName = korgunProduct.Notu;
            }
            else
                throw new Exception("Unknown product name column");

            if (string.IsNullOrWhiteSpace(productName))
                throw new Exception("Product name is null or empty");

            var currencyType = "";

            //ürüne ait para birimi gelmiyor ve default para birimi seçiliyse
            if (KorgunConfiguration.DefaultCurrencyTpe != null && string.IsNullOrWhiteSpace(korgunProduct.ParaCinsi))
            {
                if (KorgunConfiguration.DefaultCurrencyTpe == DefaultCurrencyTpe.TL)
                {
                    currencyType = "TL";
                }
                else
                    throw new Exception("Unsupported default currency type");
            }
            else
            {
                currencyType = korgunProduct.ParaCinsi;
            }

            var product = new Product()
            {
                SKU = korgunProduct.UrunKodu.Trim(),
                VatRate = Convert.ToInt32(korgunProduct.KdvOran),
                Name = productName,
                CurrencyType = currencyType,
                KorgunBrandId = brandId,
                CategoryId = categoryId,
                Unit = korgunProduct.Birim,
            };

            var productVariants = new List<ProductVariant>();


            if (korgunProductVariants == null)
            {
                product.ProductVariants = new List<ProductVariant>();
                return product;
            }


            foreach (var variant in korgunProductVariants)
            {
                if (string.IsNullOrWhiteSpace(variant.Barcode))
                    continue;

                List<KorgunProductPicture> picturesForVariant = new List<KorgunProductPicture>();


                //ürün fotoğraf eşleştirme
                if (columnMappings.PictureMapColumn == PictureMapColumn.XKOD)
                {
                    picturesForVariant = productPictures.Where(o => o.xkod == variant.XKod).ToList();
                }
                else if (columnMappings.PictureMapColumn == PictureMapColumn.YKOD)
                {
                    picturesForVariant = productPictures.Where(o => o.ykod == variant.YKod).ToList();
                }
                else if (columnMappings.PictureMapColumn == PictureMapColumn.XKODveYKOD)
                {
                    picturesForVariant = productPictures.Where(o => o.xkod == variant.XKod && o.ykod == variant.YKod).ToList();
                }

                //renksiz ürün bütün resimleri varyanta ata
                if (picturesForVariant.Count() == 0 && variant.XKod == null)
                {
                    picturesForVariant = productPictures;
                }

                var xTanim = "";

                if (KorgunConfiguration.RenkKod == RenkOzelKod.Tanim)
                {
                    xTanim = variant.XTanim;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod1)
                {
                    xTanim = variant.XOzkod1;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod2)
                {
                    xTanim = variant.XOzkod2;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod3)
                {
                    xTanim = variant.XOzkod3;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod4)
                {
                    xTanim = variant.XOzkod4;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod5)
                {
                    xTanim = variant.XOzkod5;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod6)
                {
                    xTanim = variant.XOzkod6;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod7)
                {
                    xTanim = variant.XOzkod7;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod8)
                {
                    xTanim = variant.XOzkod8;
                }
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod9)
                {
                    xTanim = variant.XOzkod9;
                }                
                else if (KorgunConfiguration.RenkKod == RenkOzelKod.OzelKod10)
                {
                    xTanim = variant.XOzkod10;
                }
                ProductVariant productVariant = new ProductVariant()
                {
                    Barcode = variant.Barcode.Trim(),
                    Description = variant.Notu,
                    YKod = variant.YKod.ToString(),
                    YTanim = variant.YTanim,
                    XKod = variant.XKod.ToString(),
                    OzKod1 = variant.OzKod1,
                    OzKod2 = variant.OzKod2,
                    OzKod3 = variant.OzKod3,
                    OzKod4 = variant.OzKod4,
                    OzKod5 = variant.OzKod5,
                    OzKod6 = variant.OzKod6,
                    OzKod7 = variant.OzKod7,
                    OzKod8 = variant.OzKod8,
                    OzKod9 = variant.OzKod9,
                    OzKod10 = variant.OzKod10,
                    OzKod11 = variant.OzKod11,
                    OzKod12 = variant.OzKod12,
                    OzKod13 = variant.OzKod13,
                    OzKod14 = variant.OzKod14,
                    OzKod15 = variant.OzKod15,
                    OzKod16 = variant.OzKod16,
                    OzKod17 = variant.OzKod17,
                    OzKod18 = variant.OzKod18,
                    OzKod19 = variant.OzKod19,
                    OzKod20 = variant.OzKod20,
                    XTanim = xTanim,
                    StockQuantity = Convert.ToInt32(variant.Miktar),
                    Price = variant.Fiyat1,
                    Price2 = variant.Fiyat2,
                    Price3 = variant.Fiyat3,
                    ProductPictures = new List<ProductVariantPicture>(),
                    ProductType = (int)ProductType.Simple
                };

                var pictureOrder = 1;
                foreach (var picture in picturesForVariant)
                {
                    if (string.IsNullOrWhiteSpace(picture.PictureURL))
                        continue;

                    string pictureName = Path.GetFileName(picture.PictureURL);

                    if (_korgunConfigurationService.GetConfigration().CDNActive)
                    {
                        string baseUrl = ApplicationDefaults.EntegreYeriCDNURL + "/";
                        baseUrl = baseUrl + ApplicationDefaults.EntegreYeriCDNPictureFolderName + "/";
                        baseUrl = baseUrl + _korgunConfigurationService.GetConfigration().CDNCompanyName + "/";

                        productVariant.ProductPictures.Add(new ProductVariantPicture()
                        {
                            URL = string.Concat(baseUrl, pictureName),
                            DisplayOrder = pictureOrder
                        });
                    }
                    else
                    {
                        string wsUrl = webServiceUrl.Substring(0, webServiceUrl.LastIndexOf('/') + 1);
                        wsUrl = wsUrl + basePictureFolder + "/";


                        productVariant.ProductPictures.Add(new ProductVariantPicture()
                        {
                            URL = string.Concat(wsUrl, pictureName),
                            DisplayOrder = pictureOrder
                        });
                    }

                    pictureOrder++;
                }

                productVariants.Add(productVariant);
            }

            product.ProductVariants = productVariants;


            return product;
        }

        private Customer MapKorgunCustomerToCustomer(KorgunMusteri korgunMusteri)
        {
            Customer customer = new Customer()
            {
                EMail = korgunMusteri.EMail,
                FirstName = korgunMusteri.MName,
                LastName = korgunMusteri.MName,
                KorgunCustomerCode = korgunMusteri.MusteriKod,
                TCIdentityNumber = korgunMusteri.TCKimlikNo,
                PhoneNumber = korgunMusteri.Telefon1
            };
            return new Customer();
        }

        private IEnumerable<string> StringChunks(string address, int maxChunkSize)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                yield return "İSİMSİZ KULLANICI"; // boş veya null ise default isim döndür
                yield break;
            }

            if (maxChunkSize <= 0)
            {
                yield return "İSİMSİZ KULLANICI"; // chunk size geçersizse de default isim döndür
                yield break;
            }

            for (int i = 0; i < address.Length; i += maxChunkSize)
                yield return address.Substring(i, Math.Min(maxChunkSize, address.Length - i));
        }


        #endregion

        #region Customer Related
        public string CreateNewKorgunCustomer(Customer customer)
        {
            var invoiceAddress = customer.Addresses.Where(o => o.AddressType == (int)AddressType.InvoiceAddress).FirstOrDefault();

            if (invoiceAddress == null)
                invoiceAddress = customer.Addresses.Where(o => o.AddressType == (int)AddressType.Both).FirstOrDefault();

            if (invoiceAddress == null)
                invoiceAddress = customer.Addresses.Where(o => o.AddressType == (int)AddressType.InvoiceAddress).FirstOrDefault();

            var config = _korgunConfigurationService.GetConfigration();

            string fullAddress = SanitizeString((invoiceAddress.AddressLine1 + " " + invoiceAddress.AddressLine2));


            var dividedAddress = StringChunks(fullAddress, 60).ToList();


            string addressLine1 = dividedAddress[0];

            string fullName = StringChunks(customer.FullName, 50).ToList().First();

            string addressLine2 = "";

            if (dividedAddress.Count() > 1)
                addressLine2 = dividedAddress[1];


            var musteriKart = new KorgunMusteriKart()
            {
                Sehir = invoiceAddress.City,
                ilce = invoiceAddress.District,
                Adr1 = addressLine1,
                Adr2 = addressLine2,
                TCKimlikNo = customer.TCIdentityNumber,
                PKod = invoiceAddress.PostalCode,
                ceptel = customer.PhoneNumber,
                Location = config.Location,
                WorkAdr1 = addressLine1,
                WorkAdr2 = addressLine2,
                MName = fullName,
                Ulke = "Türkiye",
                eMail = customer.EMail,
                vdar = config.DefaultVergiDaire,
                VNo = config.DefaultVergiNo
            };

            string city = invoiceAddress.City;

            if (city.Length > 15)
                city = city.Substring(0, 15);

            string district = invoiceAddress.District;

            if (!string.IsNullOrEmpty(district))
            {
                if (district.Length > 15)
                    district = district.Substring(0, 15);
            }
            else
            {
                district = string.Empty; // Veya başka bir varsayılan değer atayabilirsiniz.
            }


            if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod1)
            {
                musteriKart.OzKod1 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod2)
            {
                musteriKart.OzKod2 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod3)
            {
                musteriKart.OzKod3 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod4)
            {
                musteriKart.OzKod4 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod5)
            {
                musteriKart.OzKod5 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod6)
            {
                musteriKart.OzKod6 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod7)
            {
                musteriKart.OzKod7 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod8)
            {
                musteriKart.OzKod8 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod9)
            {
                musteriKart.OzKod9 = city;
            }
            else if (config.MusteriIlKod == MusteriIlIlceOzelKod.OzelKod10)
            {
                musteriKart.OzKod10 = city;
            }


            if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod1)
            {
                musteriKart.OzKod1 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod2)
            {
                musteriKart.OzKod2 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod3)
            {
                musteriKart.OzKod3 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod4)
            {
                musteriKart.OzKod4 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod5)
            {
                musteriKart.OzKod5 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod6)
            {
                musteriKart.OzKod6 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod7)
            {
                musteriKart.OzKod7 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod8)
            {
                musteriKart.OzKod8 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod9)
            {
                musteriKart.OzKod9 = district;
            }
            else if (config.MusteriIlceKod == MusteriIlIlceOzelKod.OzelKod10)
            {
                musteriKart.OzKod10 = district;
            }

            return _korgunEntegrasyon.MusteriKartOlustur(musteriKart);
        }


        public Customer GetCustomerByTc(string tcIdentityNumber)
        {
            bool parseTc = Int64.TryParse(tcIdentityNumber.Trim(), out long tcKimlikNo);

            if (!parseTc)
                return null;

            var musteri = _korgunEntegrasyon.GetMusteriKart(tcKimlikNo, "");


            if (musteri != null)
                if (!string.IsNullOrWhiteSpace(musteri.MusteriKod))
                {
                    var customer = MapKorgunCustomerToCustomer(musteri);
                }

            return null;
        }
        #endregion

        #region ProductRelated
        public ICollection<Product> GetProducts()
        {

            GetKorgunProductRequest request = new GetKorgunProductRequest()
            {
                Option = "ALL",
                TarOption = "2",
                skod1 = "PL.24-745034610",
                skod2 = "PL.24-745034610",
            };

            List<KorgunProduct> korgunProducts = _korgunEntegrasyon.GetProducts(request);
            List<Product> products = new List<Product>();
            List<Exception> exceptions = new List<Exception>();
            string baseFolder = _korgunConfigurationService.GetConfigration().PictureBaseFolder;
            string wsUrl = _korgunConfigurationService.GetConfigration().WebServiceUrl;
            ColumnMapping columnMappings = _columnMappingService.GetMapping();
            List<Brand> existingBrands = _brandRepository.TableNoTracking.ToList();
            List<Category> existingCategories = _categoryRepository.TableNoTracking.ToList();
            for (int i = korgunProducts.Count - 1; i >= 0;)
            {
                //ürüne ait varyantların bulunması ve ardından listeden kaldırılması.
                //varyantları aldık
                List<KorgunProduct> productVariants = korgunProducts.Where(o => o.UrunKodu == korgunProducts[i].UrunKodu).ToList();

                try
                {
                    products.Add(MapKorgunProductToProduct(korgunProducts[i], productVariants, baseFolder, wsUrl, columnMappings, existingBrands, existingCategories, true));
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                }

                //varyantları ve ürünün kendisini listeden kaldırdık
                korgunProducts.RemoveAll(p => p.UrunKodu == korgunProducts[i].UrunKodu);

                i = i - productVariants.Count;
            }

            return products;
        }


        public List<Product> GetProductsWithoutPictures()
        {

            GetKorgunProductRequest request = new GetKorgunProductRequest()
            {
                Option = "ALL",
                TarOption = "2",
            };

            List<KorgunProduct> korgunProducts = _korgunEntegrasyon.GetProducts(request);
            List<Product> products = new List<Product>();
            List<Exception> exceptions = new List<Exception>();
            string baseFolder = _korgunConfigurationService.GetConfigration().PictureBaseFolder;
            string wsUrl = _korgunConfigurationService.GetConfigration().WebServiceUrl;
            ColumnMapping columnMappings = _columnMappingService.GetMapping();
            List<Brand> existingBrands = _brandRepository.TableNoTracking.ToList();
            List<Category> existingCategories = _categoryRepository.TableNoTracking.ToList();
            for (int i = korgunProducts.Count - 1; i >= 0;)
            {
                //ürüne ait varyantların bulunması ve ardından listeden kaldırılması.
                //varyantları aldık
                List<KorgunProduct> productVariants = korgunProducts.Where(o => o.UrunKodu == korgunProducts[i].UrunKodu).ToList();

                try
                {
                    products.Add(MapKorgunProductToProduct(korgunProducts[i], productVariants, baseFolder, wsUrl, columnMappings, existingBrands, existingCategories, false));
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                }

                //varyantları ve ürünün kendisini listeden kaldırdık
                korgunProducts.RemoveAll(p => p.UrunKodu == korgunProducts[i].UrunKodu);

                i = i - productVariants.Count;
            }

            return products;
        }



        public ICollection<Product> GetProductsBySKod(string stokKodu, bool fetchPictures)
        {
            string baseFolder = _korgunConfigurationService.GetConfigration().PictureBaseFolder;
            string wsUrl = _korgunConfigurationService.GetConfigration().WebServiceUrl;
            List<Product> products = new List<Product>();
            ColumnMapping columnMappings = _columnMappingService.GetMapping();
            List<Brand> existingBrands = _brandRepository.TableNoTracking.ToList();
            List<Category> existingCategories = _categoryRepository.TableNoTracking.ToList();

            GetKorgunProductRequest request = new GetKorgunProductRequest()
            {
                Option = "ALL",
                TarOption = "2",
                skod1 = stokKodu,
                skod2 = stokKodu
            };

            var korgunProducts = _korgunEntegrasyon.GetProducts(request);

            for (int i = korgunProducts.Count - 1; i >= 0;)
            {
                //ürüne ait varyantların bulunması ve ardından listeden kaldırılması.
                //varyantları aldık
                List<KorgunProduct> productVariants = korgunProducts.Where(o => o.UrunKodu == korgunProducts[i].UrunKodu).ToList();

                try
                {
                    products.Add(MapKorgunProductToProduct(korgunProducts[i], productVariants, baseFolder, wsUrl, columnMappings, existingBrands, existingCategories, fetchPictures));
                }
                catch (Exception ex)
                {
                    //log
                }

                //varyantları ve ürünün kendisini listeden kaldırdık
                korgunProducts.RemoveAll(p => p.UrunKodu == korgunProducts[i].UrunKodu);

                i = i - productVariants.Count;
            }

            return products;
        }


        public Product GetProductByBarcode(string barcode, bool fetchWithPictures)
        {
            string baseFolder = _korgunConfigurationService.GetConfigration().PictureBaseFolder;
            string wsUrl = _korgunConfigurationService.GetConfigration().WebServiceUrl;
            Product products = new Product();
            ColumnMapping columnMappings = _columnMappingService.GetMapping();
            List<Brand> existingBrands = _brandRepository.TableNoTracking.ToList();
            List<Category> existingCategories = _categoryRepository.TableNoTracking.ToList();

            GetKorgunProductRequest request = new GetKorgunProductRequest()
            {
                Option = "ALL",
                TarOption = "2",
                Barcode = barcode
            };
            var korgunProducts = _korgunEntegrasyon.GetProducts(request);


            try
            {
                if (korgunProducts.Count > 0)
                {
                    return MapKorgunProductToProduct(korgunProducts.First(), null, baseFolder, wsUrl, columnMappings, existingBrands, existingCategories, fetchWithPictures);

                }
                else
                    return new Product();
            }
            catch (Exception ex)
            {
                return new Product();
            }


        }


        public List<ProductVariantPicture> GetVariantPicture(ProductVariant variant, string skod)
        {
            ColumnMapping columnMappings = _columnMappingService.GetMapping();
            List<KorgunProductPicture> picturesForVariant = new List<KorgunProductPicture>();
            List<KorgunProductPicture> productPictures = _korgunEntegrasyon.GetStokResim(skod);
            string baseFolder = _korgunConfigurationService.GetConfigration().PictureBaseFolder;
            string webServiceURL = _korgunConfigurationService.GetConfigration().WebServiceUrl;

            List<ProductVariantPicture> productVariantPictures = new List<ProductVariantPicture>();

            //ürün fotoğraf eşleştirme
            if (columnMappings.PictureMapColumn == PictureMapColumn.XKOD)
            {
                picturesForVariant = productPictures.Where(o => o.xkod.ToString() == variant.XKod).ToList();
            }
            else if (columnMappings.PictureMapColumn == PictureMapColumn.YKOD)
            {
                picturesForVariant = productPictures.Where(o => o.ykod.ToString() == variant.YKod).ToList();
            }
            else if (columnMappings.PictureMapColumn == PictureMapColumn.XKODveYKOD)
            {
                picturesForVariant = productPictures.Where(o => o.xkod.ToString() == variant.XKod && o.ykod.ToString() == variant.YKod).ToList();
            }

            //xkod ve ykoda göre tanımlama yapılmamış
            //bütün resimler bütün varyantlar için ekle
            if (picturesForVariant.Count() == 0)
            {
                picturesForVariant = productPictures;
            }

            foreach (var picture in picturesForVariant)
            {
                if (_korgunConfigurationService.GetConfigration().CDNActive)
                {
                    string baseUrl = ApplicationDefaults.EntegreYeriCDNURL + "/";
                    baseUrl = baseUrl + ApplicationDefaults.EntegreYeriCDNPictureFolderName + "/";
                    baseUrl = baseUrl + _korgunConfigurationService.GetConfigration().CDNCompanyName + "/";
                    string pictureName = Path.GetFileName(picture.PictureURL);

                    productVariantPictures.Add(new ProductVariantPicture()
                    {
                        URL = string.Concat(baseUrl, pictureName)
                    });
                }
                else
                {
                    string wsUrl = webServiceURL.Substring(0, webServiceURL.LastIndexOf('/') + 1);
                    wsUrl = wsUrl + baseFolder + "/";
                    string pictureName = Path.GetFileName(picture.PictureURL);


                    productVariantPictures.Add(new ProductVariantPicture()
                    {
                        URL = string.Concat(wsUrl, pictureName)
                    });
                }

            }

            return productVariantPictures;

        }
        #endregion

        #region Category
        public List<Category> GetKorgunCategories(CategoryColumn categoryColumn, out List<Product> products, bool fetchProducts = true)
        {
            List<Category> categories = new List<Category>();

            var korgunProducts = new List<KorgunProduct>(); ;
            products = null;

            GetKorgunProductRequest searchParams = new GetKorgunProductRequest()
            {
                Option = "ALL",
                TarOption = "1"
            };


            if (categoryColumn == CategoryColumn.GrupKodTnm)
            {
                var korgunCategories = _korgunEntegrasyon.GetStokGrup();
                foreach (var korgunCategory in korgunCategories)
                {
                    categories.Add(KorgunMapper.MapStokGrupToCategory(korgunCategory));
                }
            }

            else if (categoryColumn == CategoryColumn.StokTipTnm)
            {
                var korgunCategories = _korgunEntegrasyon.GetStokTip();
                foreach (var korgunCategory in korgunCategories)
                {
                    categories.Add(KorgunMapper.MapStokTipToCategory(korgunCategory));
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod1)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod1).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod2)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod2).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod3)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod3).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod4)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod4).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod5)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod5).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod6)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod6).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod7)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod7).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod8)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod8).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod9)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod9).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod10)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod10).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod11)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod11).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod12)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod12).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod13)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod13).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod14)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod14).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod15)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod15).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod16)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);

                foreach (var product in korgunProducts.Select(o => o.OzKod16).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod17)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod17).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod18)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod18).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod19)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod19).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }

            else if (categoryColumn == CategoryColumn.OzelKod20)
            {
                korgunProducts = _korgunEntegrasyon.GetProducts(searchParams);
                foreach (var product in korgunProducts.Select(o => o.OzKod20).Distinct())
                {
                    categories.Add(new Category()
                    {
                        KorgunKod = product,
                        Name = product,
                    });
                }
            }
            else
                throw new Exception("Bilinmeyen CategoryColumn değeri");


            categories.RemoveAll(o => string.IsNullOrWhiteSpace(o.Name));



            if (fetchProducts)
            {
                if (korgunProducts != null && korgunProducts.Count() > 0)
                {
                    products = new List<Product>();
                    List<Exception> exceptions = new List<Exception>();
                    string baseFolder = _korgunConfigurationService.GetConfigration().PictureBaseFolder;
                    string wsUrl = _korgunConfigurationService.GetConfigration().WebServiceUrl;
                    ColumnMapping columnMappings = _columnMappingService.GetMapping();
                    List<Brand> existingBrands = _brandRepository.TableNoTracking.ToList();
                    List<Category> existingCategories = _categoryRepository.TableNoTracking.ToList();

                    for (int i = korgunProducts.Count - 1; i >= 0;)
                    {
                        //ürüne ait varyantların bulunması ve ardından listeden kaldırılması.
                        //varyantları aldık
                        List<KorgunProduct> productVariants = korgunProducts.Where(o => o.UrunKodu == korgunProducts[i].UrunKodu).ToList();

                        try
                        {
                            products.Add(MapKorgunProductToProduct(korgunProducts[i], productVariants, baseFolder, wsUrl, columnMappings, existingBrands, existingCategories, false));
                        }
                        catch (Exception ex)
                        {
                            exceptions.Add(ex);
                        }

                        //varyantları ve ürünün kendisini listeden kaldırdık
                        korgunProducts.RemoveAll(p => p.UrunKodu == korgunProducts[i].UrunKodu);

                        i = i - productVariants.Count;
                    }

                }
            }


            return categories;
        }
        #endregion

        #region Brands

        public List<Brand> GetKorgunBrands(BrandColumn brandColumn)
        {
            List<Brand> korgunBrands = new List<Brand>();

            if (brandColumn == BrandColumn.UMarkaTnm)
            {
                List<UreticiMarka> ureticiMarkas = _korgunEntegrasyon.GetUreticiMarka();
                foreach (var ureticiMarka in ureticiMarkas)
                {
                    var brand = (KorgunMapper.MapUreticiMarkaToBrand(ureticiMarka));
                    if (!string.IsNullOrWhiteSpace(brand.Name))
                        korgunBrands.Add(brand);
                }
            }

            else if (brandColumn == BrandColumn.UreticiKoduTnm)
            {
                List<UreticiTip> ureticiTips = _korgunEntegrasyon.GetUreticiTip();

                foreach (var ureticiTip in ureticiTips)
                {
                    var brand = KorgunMapper.MapUreticiTipToBrand(ureticiTip);
                    if (!string.IsNullOrWhiteSpace(brand.Name))
                        korgunBrands.Add(brand);

                }
            }

            else
                throw new Exception("Bilinmeyen marka sütun değeri");


            return korgunBrands;
        }

        #endregion

        #region BasketRelated

        public string CreateSiparisKart(Order order, KorgunSatisParams korgunParams)
        {
            var config = _korgunConfigurationService.GetConfigration();

            string marketplacename = null;

            if(order.Marketplace == 10)
            {
                marketplacename = "Trendyol";
            }

            if (order.Marketplace == 20)
            {
                marketplacename = "Hepsiburada";
            }

            KorgunSatisFis satisFis = new KorgunSatisFis()
            {
                Kasa = korgunParams.KasaKod,
                MusKod = korgunParams.MusteriKod,
                PERKOD = korgunParams.PerKod,
                SatKod = korgunParams.SatKod,
                Location = config.Location,
                ParaCinsi = "TL",
                BelgeNo = order.OrderNumber,
                SatTip = 0,
                OzKod1 = marketplacename,
                OzKod2 = order.CargoCompany,
                OzKod3= order.CargoTrackingCode,
                OzKod4= order.PackageNumber,
                OzKod5=order.OrderNumber
                
            };

            return _korgunEntegrasyon.KorgunSatisOlustur(satisFis);
        }

        public string SiparisKartOde(Order order, KorgunSiparisKartOdeParams siparisKartOdeParams)
        {
            KorgunSatisFisOde korgunSatisFisOde = new KorgunSatisFisOde()
            {
                Tutar = order.TotalPrice.ToString().Replace(',', '.'),
                SatNo = siparisKartOdeParams.SatNo,
                OdeTar = order.OrderDate.ToString("dd/MM/yyyy HH:mm:ss").Replace('.', '/'),
                ParaCinsi = "TL",
                OdTip = siparisKartOdeParams.OdemeTipi,
                HCKod = "",
                Odinx = ""
            };

            return _korgunEntegrasyon.KorgunSatisOdeme(korgunSatisFisOde);
        }


        public string SiparisKartUrunEkle(Order order, string satNo)
        {

            List<KorgunSatisFisHar> korgunSatisFisHars = new List<KorgunSatisFisHar>();

            foreach (var item in order.OrderItems)
            {
                if (item.ProductVariant.ProductType == (int)ProductType.Derived)
                {
                    var adet = item.Quantity * item.ProductVariant.GeneratedPieceCount;
                    korgunSatisFisHars.Add(new KorgunSatisFisHar()
                    {
                        SatNo = satNo,
                        SKOD = item.ProductVariant.ParentProduct.SKU,
                        BedKod = item.ProductVariant.YKod,
                        RKOD = item.ProductVariant.XKod,
                        Miktar = adet.ToString(),
                        Birim = item.ProductVariant.ParentProduct.Unit,
                        ParaCinsi = "TL",
                        Fiyat = item.ItemPrice.ToString().Replace(',', '.'),
                        iskontoTut = item.ItemDiscount.ToString().Replace(',', '.'),
                        KDVORAN = item.ProductVariant.ParentProduct.VatRate.ToString()
                    });
                }

                else if (item.ProductVariant.ProductType == (int)ProductType.Simple)
                {
                    korgunSatisFisHars.Add(new KorgunSatisFisHar()
                    {
                        SatNo = satNo,
                        SKOD = item.ProductVariant.ParentProduct.SKU,
                        BedKod = item.ProductVariant.YKod,
                        RKOD = item.ProductVariant.XKod,
                        Miktar = item.Quantity.ToString(),
                        Birim = item.ProductVariant.ParentProduct.Unit,
                        ParaCinsi = "TL",
                        Fiyat = item.ItemPrice.ToString().Replace(',', '.'),
                        iskontoTut = item.ItemDiscount.ToString().Replace(',', '.'),
                        KDVORAN = item.ProductVariant.ParentProduct.VatRate.ToString()
                    });
                }
                else
                    throw new Exception("Unknown product type");
            }

            foreach (var fis in korgunSatisFisHars)
            {
                _korgunEntegrasyon.KorgunSatisBilgiDoldur(fis);
            }

            return null;
        }
        #endregion

        #region Pictures
        public void ResetPictures()
        {
            var entities = _pictureRepository.Table;
            _pictureRepository.Delete(entities);

            var pictures = _korgunEntegrasyon.GetStokResim();

            var pictureEntities = new List<ProductVariantPicture>();
            ColumnMapping columnMappings = _columnMappingService.GetMapping();

            var productVariants = _productVariantRepository.Table.Include(p => p.ParentProduct).Include(o => o.ProductPictures).ToList();

            string basePictureFolder = _korgunConfigurationService.GetConfigration().PictureBaseFolder;
            string webServiceUrl = _korgunConfigurationService.GetConfigration().WebServiceUrl;

            var cdnStatus = _korgunConfigurationService.GetConfigration().CDNActive;
            var cdnCompanyName = _korgunConfigurationService.GetConfigration().CDNCompanyName;
            foreach (var variant in productVariants)
            {
                List<KorgunProductPicture> picturesForVariant = new List<KorgunProductPicture>();


                //ürün fotoğraf eşleştirme
                if (columnMappings.PictureMapColumn == PictureMapColumn.XKOD)
                {
                    picturesForVariant = pictures.Where(o => o.xkod.ToString() == variant.XKod && o.skod == variant.ParentProduct.SKU).ToList();
                }
                else if (columnMappings.PictureMapColumn == PictureMapColumn.YKOD)
                {
                    picturesForVariant = pictures.Where(o => o.ykod.ToString() == variant.YKod && o.skod == variant.ParentProduct.SKU).ToList();
                }
                else if (columnMappings.PictureMapColumn == PictureMapColumn.XKODveYKOD)
                {
                    picturesForVariant = pictures.Where(o => o.xkod.ToString() == variant.XKod && o.ykod.ToString() == variant.YKod && o.skod == variant.ParentProduct.SKU).ToList();
                }

                //renksiz ürün bütün resimleri varyanta ata
                if (picturesForVariant.Count() == 0 && variant.XKod == null)
                {
                    picturesForVariant = pictures.Where(o => o.skod == variant.ParentProduct.SKU).ToList();
                }

                foreach (var picture in picturesForVariant)
                {
                    string pictureName = Path.GetFileName(picture.PictureURL);

                    if (cdnStatus)
                    {
                        string baseUrl = ApplicationDefaults.EntegreYeriCDNURL + "/";
                        baseUrl = baseUrl + ApplicationDefaults.EntegreYeriCDNPictureFolderName + "/";
                        baseUrl = baseUrl + cdnCompanyName + "/";

                        variant.ProductPictures.Add(new ProductVariantPicture()
                        {
                            URL = string.Concat(baseUrl, pictureName)
                        });
                    }
                    else
                    {

                        string wsUrl = webServiceUrl.Substring(0, webServiceUrl.LastIndexOf('/') + 1);
                        wsUrl = wsUrl + basePictureFolder + "/";

                        variant.ProductPictures.Add(new ProductVariantPicture()
                        {
                            URL = string.Concat(wsUrl, pictureName)
                        });
                    }
                }

            }

            _productVariantRepository.Update(productVariants);
        }

        public List<KorgunProductPicture> GetAllPictures()
        {
            return _korgunEntegrasyon.GetStokResim();
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Data.Constants
{
    public enum PriceAdjustmentType
    {
        INCREASE = 10,
        DECREASE = 20
    }


    public enum RequestStatus
    {
        [Display(Name ="Beklemede")]
        IN_PROGRESS = 10,
        [Display(Name = "Tamamlandı")]
        COMPLETED = 50,
        [Display(Name = "Hata oluştu")]
        FAILED = 90,
        [Display(Name = "Bilinmiyor")]
        UNKNOWN = 100
    }

    public enum DefaultCurrencyTpe
    {
        [Display(Name = "Türk Lirası")]
        TL = 10
    }

    public enum ProductNameColumn
    {
        [Display(Name = "Ürün İsmi")]
        Name = 1,
        OzelKod1,
        OzelKod2,
        OzelKod3,
        OzelKod4,
        OzelKod5,
        OzelKod6,
        OzelKod7,
        OzelKod8,
        OzelKod9,
        OzelKod10,
        OzelKod11,
        OzelKod12,
        OzelKod13,
        OzelKod14,
        OzelKod15,
        OzelKod16,
        OzelKod17,
        OzelKod18,
        OzelKod19,
        OzelKod20,
        [Display(Name = "Ürün Notu")]
        Not
    }

    public enum KGWSVersion
    {
        [Display(Name = "15  altı")]
        V1 = 10,
        [Display(Name = "15 ve üstü")]
        V2 = 20
    }

    public enum ProductType
    {
        [Display(Name = "Orijinal")]
        Simple = 10,
        [Display(Name = "Türetilmiş")]
        Derived = 20
    }

    public enum TaskType
    {
        [Display(Name = "Marketplace History Temizle")]
        CLEAR_MARKETPLACE_HISTORY = 10,
        [Display(Name = "IntegrationInfo Temizle")]
        CLEAR_INTEGRATION_INFO = 30,
        [Display(Name = "TaskHistory Temizle")]
        CLEAR_TASK_HISTORY = 40,
        [Display(Name = "SQL Hata Logları Temizle")]
        CLEAR_ERROR_LOGS =50
    }

    public enum IntegrationType
    {
        /// <summary>
        /// Yeni ürün/kategori/markaları kontrol eder sisteme aktarır.
        /// </summary>
        [Display(Name = "Yeni Ürün")]
        IMPORT_NEW_PRODUCTS = 10,
        /// <summary>
        /// Pazaryerleri için entegrasonu temsil eder.
        /// </summary>
        [Display(Name = "Pazaryeri")]
        CORE_MARKETPLACE = 20
    }

    public enum Platform
    {
        [Display(Name = "Korgün")]
        KORGUN = 100,
        [Display(Name = "Trendyol")]
        TRENDYOL = 10,
        [Display(Name = "Hepsiburada")]
        HEPSIBURADA = 20,
        [Display(Name = "Tüm Pazaryerleri")]
        ALL_MARKETPLACES = 100
    }
    
    public enum AddressType
    {
        ShipmentAddress = 10,
        InvoiceAddress = 20,
        Both = 30
    }

    public enum OperationType
    {
        [Display(Name = "Yeni Siparişleri Kontrol Et")]
        CHECK_FOR_ORDERS = 10,
        [Display(Name = "Yeni Siparişleri İşle")]
        PROCESS_NEW_ORDERS = 20,
        [Display(Name = "Ürün Güncellemeleri Kontrol")]
        CHECK_PRODUCTS_FOR_UPDATES = 30,
        [Display(Name = "Yeni Ürünleri Kontrol")]
        CHECK_FOR_NEW_PRODUCTS = 50,
        [Display(Name = "İstek Kontrol")]
        CHECK_REQUEST_RESULT = 100,
        [Display(Name = "Yeni Kategori Kontrol")]
        CHECK_FOR_NEW_CATEGORIES = 70,
        [Display(Name = "Yeni Marka Kontrol")]
        CHECK_FOR_NEW_BRANDS = 80,
        [Display(Name = "Ürün Güncellemerlini İşle")]
        APPLY_PRODUCT_UPDATES = 90,
        [Display(Name = "Satışa Hazır Ürün Kontrolleri")]
        CHECK_READY_FOR_SALE_PRODUCTS = 100,
        [Display(Name = "Güncelleme Kuyruğu İşlemleri")]
        PROCESS_UPDATED_PRODUCTS_FOR_QUEUE = 110,
        [Display(Name = "Ürünleri Aktive Et")]
        ACTIVATE_PRODUCTS = 130
    }

    public enum ProcessedAction
    {
        [Display(Name = "Ürün Aktar")]
        CREATE_PRODUCT = 10,
        [Display(Name = "Fiyat/Stok Güncelle")]
        UPDATE_PRICE_QUANTITY = 20,
    }


    public enum PublishedProductStatus
    {
        WAITING_REVIEW = 10,
        ON_SALE = 20,
        HAS_ERROR = 100
    }


    public enum Marketplace
    {
        Trendyol = 10,
        Hepsiburada = 20
    }

    public enum PassiveEntityType
    {
        PRODUCT = 10,
        CATEGORY = 20,
        BRAND = 30
    }

    public enum ERP
    {
        Korgun = 10
    }


    public enum PriceColumn
    {
        Fiyat1 = 1,
        Fiyat2 = 2,
        Fiyat3 = 3,
        Fiyat4 = 4
    }

    public enum BrandColumn
    {
        UMarkaTnm = 1,
        UreticiKoduTnm
    }

    public enum PictureMapColumn
    {
        XKOD = 1 ,
        YKOD,
        XKODveYKOD
    }

    public enum CategoryColumn
    {
        StokTipTnm = 1,
        GrupKodTnm = 2,
        OzelKod1,
        OzelKod2,
        OzelKod3,
        OzelKod4,
        OzelKod5,
        OzelKod6,
        OzelKod7,
        OzelKod8,
        OzelKod9,
        OzelKod10,
        OzelKod11,
        OzelKod12,
        OzelKod13,
        OzelKod14,
        OzelKod15,
        OzelKod16,
        OzelKod17,
        OzelKod18,
        OzelKod19,
        OzelKod20
    }


    public enum MusteriIlIlceOzelKod
    {
        OzelKod1 = 1,
        OzelKod2,
        OzelKod3,
        OzelKod4,
        OzelKod5,
        OzelKod6,
        OzelKod7,
        OzelKod8,
        OzelKod9,
        OzelKod10
    }

    public enum RenkOzelKod
    {
        Tanim = 1,
        OzelKod1,
        OzelKod2,
        OzelKod3,
        OzelKod4,
        OzelKod5,
        OzelKod6,
        OzelKod7,
        OzelKod8,
        OzelKod9,
        OzelKod10
    }

    public enum KorgunOzelKod
    {
        OzelKod1 = 1,
        OzelKod2,
        OzelKod3,
        OzelKod4,
        OzelKod5,
        OzelKod6,
        OzelKod7,
        OzelKod8,
        OzelKod9,
        OzelKod10,
        OzelKod11,
        OzelKod12,
        OzelKod13,
        OzelKod14,
        OzelKod15,
        OzelKod16,
        OzelKod17,
        OzelKod18,
        OzelKod19,
        OzelKod20
    }

    public enum TrendyolOrderStatus
    {
        /// <summary>
        /// Müşterinin trendyol.com üzerinde siparişi oluşturduktan sonra ödeme onayından bekleyen siparişler için bu statü dönmektedir. 
        /// (Bu statüdeki siparişler "Created" statüsüne geçene kadar herhangi bir işlem yapmamanız gerekmektedir. Sadece stok güncellemeleri için bu statüyü kullanabilirsiniz.)
        /// </summary>
        Awaiting = 1,
        /// <summary>
        /// Sipariş gönderime hazır statüsünde olduğu zaman dönmektedir.
        /// </summary>
        Created,
        /// <summary>
        /// Sizin tarafınızdan iletilebilecek bir statüdür. Siparişi toplamaya başladığınız zaman veya paketi hazırlamaya başladığınız zaman iletebilirsiniz.
        /// </summary>
        Picking,
        /// <summary>
        /// Siparişin faturasını kestiğiniz zaman bize iletebileceğiniz statüdür.
        /// </summary>
        Invoiced,
        /// <summary>
        /// Taşıma durumuna geçen siparişler bu statüde belirtilmektedir.
        /// </summary>
        Shipped,
        /// <summary>
        /// İptal edilen siparişlerdir.
        /// </summary>
        Cancelled,
        /// <summary>
        /// Teslim edilen siparişlerdir.
        /// </summary>
        Delivered,
        /// <summary>
        /// Sipariş müşteriye ulaştırılamadığı zaman dönen bilgisidir.
        /// </summary>
        UnDelivered,
        /// <summary>
        /// UnDeliveredAndReturned	
        /// </summary>
        UnDeliveredAndReturned
    }
}

using System.Collections.Generic;
using Korgun.Model;

namespace Korgun
{
    public interface IKorgunEntegrasyon
    {
        /// <summary>
        /// Ürünleri filtreli çekmek için kullanılır
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        List<KorgunProduct> GetProducts(GetKorgunProductRequest searchParams);

        /// <summary>
        /// Tüm ürünleri çekmek için kullanılır.
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        List<KorgunProduct> GetProducts();

        /// <summary>
        /// Skod gönderilirse bu skod'a ait resimleri, skod boş ise tüm resimleri döndürür. Resimleri byte olarak indirir.
        /// </summary>
        /// <param name="skod">Ürün Stok kodu.</param>
        /// <param name="basePictureFolder">Korgün resimlerin bulunduğu base klasör.</param>
        /// <returns></returns>
        List<KorgunProductPicture> GetStokResim(string skod, string basePictureFolder);

        /// <summary>
        /// Stok kodu gösterilen ürüne ait resimleri çeker. Resimleri byte veri olarak çekmez.
        /// </summary>
        /// <param name="skod">Ürün stok kod</param>
        /// <returns></returns>
        List<KorgunProductPicture> GetStokResim(string skod);

        /// <summary>
        /// Tüm resimleri çeker
        /// </summary>
        /// <returns></returns>
        List<KorgunProductPicture> GetStokResim();

        /// <summary>
        /// Ürünlerin stoklarını çeker
        /// </summary>
        /// <returns>Ürün stokları</returns>
        List<ProductStok> GetProductStoks();


        /// <summary>
        /// SKOD'a ait stok bedenlerini döndürür.
        /// Hepsini döndürüyor çünkü ???
        /// </summary>
        /// <param name="skod">STOK KOD</param>
        /// <returns></returns>
        List<StokBdn> GetStokBdn(string skod);

        /// <summary>
        /// WS lisansını kontrol etmek için kullanılır.
        /// </summary>
        /// <returns></returns>
        bool IsWSLicensed();

        /// <summary>
        /// Stok kartlarındaki üretici tip ve tanımını çekmek için kullanılır.
        /// </summary>
        /// <returns></returns>
        List<UreticiTip> GetUreticiTip();

        /// <summary>
        /// SetKprFisHar  Perakende Satış ekranında oluşturulan kaydın içine ürünleri yollayacağımız metod.
        /// </summary>
        /// <param name="korgunSatisFisHar"></param>
        /// <returns>FisHarix döndürür.</returns>
        string KorgunSatisBilgiDoldur(KorgunSatisFisHar korgunSatisFisHar);

        /// <summary>
        /// SetKprFisOde Perakende ekranında oluşturduğumuz satışımızın ödemesini kaydedeceğimiz metod. SatNo kullanılarak ödeme tipleri kaydedilir.
        /// </summary>
        /// <param name="korgunSatisFisOde"></param>
        /// <returns>OdemeInx döndürür.</returns>
        string KorgunSatisOdeme(KorgunSatisFisOde korgunSatisFisOde);

        /// <summary>
        /// SetKprFis methodunu kullanarak korgünde satış oluşturur.
        /// </summary>
        /// <param name="korgunSatisFis"></param>
        /// <returns>FisNo döndürür.</returns>
        string KorgunSatisOlustur(KorgunSatisFis korgunSatisFis);

        /// <summary>
        /// SetMusteriKart ile müşteri oluşturur.
        /// </summary>
        /// <param name="korgunMusteriKart"></param>
        /// <returns>Oluşan müşteri kodunu döndürür.</returns>
        string MusteriKartOlustur(KorgunMusteriKart korgunMusteriKart);

        /// <summary>
        /// Stok kartları içindeki üretici markalarını çekmek için kullanılır
        /// </summary>
        /// <returns></returns>
        List<UreticiMarka> GetUreticiMarka();

        /// <summary>
        /// Stok kartları içersinde tanımlı stok tiplerini çeker.
        /// </summary>
        /// <returns></returns>
        List<StokTip> GetStokTip();

        /// <summary>
        /// Stok kartlarının içindeki stok grubu bölümünde stok grubu kodlarını ve tanımlarını çekebileceğimiz metot dur.
        /// </summary>
        /// <returns></returns>
        List<StokGrup> GetStokGrup();

        /// <summary>
        /// Tanımlanmış bütün bedenleri çeker.
        /// </summary>
        /// <returns></returns>
        List<Beden> GetAllBeden();

        /// <summary>
        /// Stok kartları içindeki tüm grup kod tanımlarını çeker.
        /// </summary>
        /// <returns></returns>
        List<GrupKod> GetAllGrupKod();

        KorgunMusteri GetMusteriKart(long? tcKimlikNo = null, string musteriKod = null);

        string SiparisiIptalEt(SiparisIptal siparisIptal);
    }
}
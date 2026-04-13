# MarketplaceFusion

Bu proje, mevcut ERP merkezli akisin tersine bir model uygular:
- Urun kaynagi olarak sadece ERP'ye baglanmaz.
- Trendyol + Hepsiburada urunlerini toplar.
- Kullanici/workspace bazli baglanti yonetimi sunar.
- Trendyol ve Hepsiburada API urunlerini ayri ekranlarda kategori + varyant kiriliminda yonetir.
- Varyant bazinda barkod/stok/fiyat guncellemesi yapar.
- SEO Workbench ile pazaryeri ve kanonik havuzdan SEO taslagi uretir.
- SEO Insights ile rank/CTR/donusum/ROAS metriklerini izler ve otomatik aksiyon onerir.
- SEO Transfer Hub ile aktarim oncesi quality gate uygular (Queued/Blocked/Published).
- Ayni urunu farkli barkod/SKU ile acilmis olsa da tek kanonik urunde birlestirmeye calisir.
- Siparis satirlarini bu kanonik havuzdan cozumleyip ERP'ye aktarir.

## Ana Fikir

Ornek:
- Trendyol urunu: `A1-RED-M`
- Hepsiburada urunu: `A2-RUNNER-RED-M`

Sistem bunlari marka/model/baslik/alias sinyalleriyle eslestirip tek urune baglar.

## Mimari

- `MarketplaceFusion.Domain`
  - Varliklar (`CanonicalProduct`, `ProductAlias`, `MarketplaceOrder`, `ErpOrder`)
- `MarketplaceFusion.Application`
  - Eslestirme motoru (`ProductMatcher`)
  - Urun havuzu olusturma (`CatalogBootstrapService`)
  - Siparis->ERP senkron (`OrderToErpSyncService`)
  - Workspace yonetimi (`WorkspaceService`)
  - Pazaryeri baglanti yonetimi (`MarketplaceConnectionService`)
  - API katalog cekme/guncelleme (`MarketplaceApiCatalogService`)
  - SEO taslak ve skor motoru (`SeoService`)
- `MarketplaceFusion.Infrastructure`
  - SQL Server + EF Core depolari (Web)
  - In-memory depolar (Worker/Test)
  - Fake pazaryeri kaynaklari
  - ERP gateway implementasyonlari
- `MarketplaceFusion.Web`
  - Dashboard
  - Sync Operations
  - Unified Product Pool
  - Matching Review Queue
- `MarketplaceFusion.Worker`
  - Pipeline'i komut satirindan bir kerelik kosar

## Sayfalar

- `/` Dashboard
- `/Workspace/Users` workspace/kullanici yonetimi
- `/Connections/Trendyol` Trendyol API ayarlari
- `/Trendyol/Index` Trendyol tarafi icin kategorize operasyon merkezi
- `/Connections/Hepsiburada` Hepsiburada API ayarlari
- `/ApiProducts/Trendyol` Trendyol API urunleri ve varyant guncelleme
- `/ApiProducts/Hepsiburada` Hepsiburada API urunleri ve varyant guncelleme
- `/Connections/Index` tek ekranda tum pazaryeri API baglantilari
- `/Erp/Connections` tek ekranda tum ERP/muhasebe baglantilari
- `/Erp/Sync` siparis + urun + stok + fiyat ERP senkron operasyonlari
- `/Seo/Workbench` kaynak havuzdan SEO taslak uretme, skorlama ve durum yonetimi
- `/Seo/Insights` KPI izleme, rank gozlemi girisi ve otomatik aksiyon plani
- `/Seo/TransferHub` SEO kalite kapisina gore aktarim kuyrugu olusturma ve publish islemi
- `/Operations/Sync` senkron tetikleme
- `/Catalog/Pool` birlesik urun havuzu
- `/Matching/Review` cozum bekleyen siparis satirlari

## Calistirma

```powershell
# Klasor: repo root

dotnet restore MarketplaceFusion\MarketplaceFusion.sln
dotnet build MarketplaceFusion\MarketplaceFusion.sln

# Web UI
 dotnet run --project MarketplaceFusion\src\MarketplaceFusion.Web\MarketplaceFusion.Web.csproj

# Worker demo
 dotnet run --project MarketplaceFusion\src\MarketplaceFusion.Worker\MarketplaceFusion.Worker.csproj

# Testler
 dotnet test MarketplaceFusion\MarketplaceFusion.sln
```

## SQL Server + EF Core

- Web proje artik SQL Server + EF Core ile calisir.
- Connection string: [appsettings.json](C:\Users\Yazilim\Desktop\Projeler\Pazaryeri\sn\PazaryeriEntegrasyon-master\MarketplaceFusion\src\MarketplaceFusion.Web\appsettings.json)
  - `ConnectionStrings:MarketplaceFusionSqlServer`
- Baslangicta `EnsureCreated` ile tablolar otomatik olusur.
- Varsayilan admin kullanicisi otomatik seed edilir:
  - Kullanici adi: `admin`
  - Sifre: `Admin123!`

## JWT

- JWT ayarlari:
  - [appsettings.json](C:\Users\Yazilim\Desktop\Projeler\Pazaryeri\sn\PazaryeriEntegrasyon-master\MarketplaceFusion\src\MarketplaceFusion.Web\appsettings.json) -> `Jwt` bolumu
- API endpointleri:
  - `POST /api/auth/register`
  - `POST /api/auth/login`
  - `GET /api/auth/me` (Bearer token gerekli)

## Notlar

- Bu bir MVP ve su an `fake source` ile calisir.
- Gercek Trendyol/HB/Korgun baglayicilari icin `IMarketplaceProductSource`, `IMarketplaceOrderSource`, `IErpGateway` implementasyonlari yazilip DI'a eklenmelidir.
- Mevcut eski projeye hic dokunulmadan yeni klasorde gelistirilmistir.

## SEO Motoru Kurallari

- Trendyol Product Create v2 alan limitleri baz alinir (`title=100`, `description=30000`, `barcode=40`).
- Hepsiburada Katalog kurallarina gore baslik marka ile baslar, model kodu ve kampanya metni kontrol edilir.
- Google Merchant title best-practice'i icin onemli nitelikler basligin basina alinacak sekilde uretim yapilir.
- Uretim sonucu her taslak icin `SeoScore`, issue listesi ve durum (`Ready`/`NeedsReview`) kaydedilir.
- SEO Insights tarafinda rank, CTR, donusum ve ROAS metrikleri toplanir; sistem onceliklendirilmis aksiyon listesi uretir.
- Transfer katmaninda sadece kosullari saglayan urunler kuyruga alinir:
  - hedef pazaryeri baglantisi var
  - SEO score esik ustu
  - Error seviyesinde issue yok
  - policy'e gore Ready/Approved durumu uygun

## Trendyol Endpoint Hazirlama

- `Connections/Trendyol` ekrani artik aktif baglantiya gore istek endpointlerini otomatik hazirlar.
- Endpointler:
  - Product filter: `/integration/product/sellers/{sellerId}/products`
  - Approved filter: `/integration/product/sellers/{sellerId}/products/approved`
  - Probe (addresses): `/integration/sellers/{sellerId}/addresses`
- Ekranda `User-Agent` (`{sellerId} - SelfIntegration`) ve cURL ornegi olusur.
- `Addresses Endpoint Test Et` butonu ile Basic Auth ile canli baglanti probe'u yapilir.
- SQL/Web modunda Trendyol urun cekme akisinda `TrendyolApiProductSource` kullanilir (fake yerine gercek API).
- Pull ayarlari:
  - [appsettings.json](C:\Users\Yazilim\Desktop\Projeler\Pazaryeri\sn\PazaryeriEntegrasyon-master\MarketplaceFusion\src\MarketplaceFusion.Web\appsettings.json) -> `Trendyol` bolumu

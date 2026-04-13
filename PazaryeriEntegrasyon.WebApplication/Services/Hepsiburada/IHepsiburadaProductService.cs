using DocumentFormat.OpenXml.EMMA;
using HBClient.Model;
using PazaryeriEntegrasyon.WebApplication.ReturnModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public interface IHepsiburadaProductService
    {
        ProductUpsertResult PublishProducts(List<Models.ProductVariant> products);

        ProductUpsertResult UpdateProduct(List<Models.ProductVariant> productVariants);

        PublishProductResponse GetTrackingIdResultForProducts(string trackingId);

        MertchantProductStatusResponse GetProductsStatus(List<string> skuList);

        ListingUpdateResultResponse GetTrackingIdResultForProductUpdates(string inventoryUploadId);

        ChangeListingStatusResponse ActivateProductVariant(string hbSku);
    }
}

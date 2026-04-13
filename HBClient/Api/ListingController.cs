using HBClient.Client;
using HBClient.Model;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace HBClient.Api
{
    public class ListingController
    {
        #region Ctor
        public ListingController()
        {
            //this.Configuration = new HBClient.Client.Configuration { BasePath = "https://listing-external-sit.hepsiburada.com" };
            this.Configuration = new HBClient.Client.Configuration { BasePath = "https://listing-external.hepsiburada.com" };
            ExceptionFactory = HBClient.Client.Configuration.DefaultExceptionFactory;
            Configuration.DateTimeFormat = "yyyy-MM-dd HH:mm";
        }
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the configuration object
        /// </summary>
        /// <value>An instance of the Configuration</value>
        public Configuration Configuration { get; set; }

        /// <summary>
        /// Provides a factory method hook for the creation of exceptions.
        /// </summary>
        public ExceptionFactory ExceptionFactory
        {
            get
            {
                if (_exceptionFactory != null && _exceptionFactory.GetInvocationList().Length > 1)
                {
                    throw new InvalidOperationException("Multicast delegate for ExceptionFactory is unsupported.");
                }
                return _exceptionFactory;
            }
            set { _exceptionFactory = value; }
        }

        #endregion

        #region Private Fields
        private ExceptionFactory _exceptionFactory = (name, response) => null;
        #endregion

        #region Methods
        /// <summary>
        /// Satıcıya ait listingleri çekmek için kullanılır.
        /// Limit:10 Offset:0 gönderildiğinde ilk 10 listing listelenecektir. Limit:10 Offset:10 gönderildiğinde ilk 10 listingten sonraki 10 listing listelenecektir.
        /// </summary>
        /// <param name="merchantId">Satıcı ID</param>
        /// <param name="offset">x. elemanda sonraki listingleri çekmek için kullanılır</param>
        /// <param name="limit">Bir sayfada kaç eleman olacağını belirtir</param>
        /// <returns></returns>
        public ListingsResponse GetAllListingsWithGET(string merchantId, int? offset = null, int? limit = null)
        {
            if (string.IsNullOrWhiteSpace(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling Listing -> GetAllListingsWithGET");

            var localVarPath = "listings/merchantid/{merchantid}";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<KeyValuePair<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(this.Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, FileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] {
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {
                "*/*"
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            localVarPathParams.Add("merchantid", this.Configuration.ApiClient.ParameterToString(merchantId)); // path parameter

            if(offset != null)
                localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "offset", offset));
            if(limit != null)
                localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "limit", limit));



            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetAllListingsWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return Configuration.ApiClient.DeserializeXML<ListingsResponse>(localVarResponse);

        }

        public UpdateListingResponse UpdateListingWithPOST(string merchantId, UpdateListingRequest request)
        {
            if (string.IsNullOrWhiteSpace(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling Listing -> UpdateListingWithPOST");

            var localVarPath = "/listings/merchantid/{merchantid}/inventory-uploads";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<KeyValuePair<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(this.Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, FileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] { "application/xml"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {
                "application/xml"
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            localVarPathParams.Add("merchantid", this.Configuration.ApiClient.ParameterToString(merchantId)); // path parameter

            localVarPostBody = request;



            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.POST, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("UpdateListingWithPOST", localVarResponse);
                if (exception != null) throw exception;
            }

            return Configuration.ApiClient.DeserializeXML<UpdateListingResponse>(localVarResponse);

        }

        public ListingUpdateResultResponse GetInventoryUpdateResulWithGET(string merchantId, string inventoryUploadId)
        {
            if (string.IsNullOrWhiteSpace(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling Listing -> GetInventoryUpdateResulWithGET");

            if (string.IsNullOrWhiteSpace(inventoryUploadId))
                throw new ApiException(400, "Missing parameter 'inventoryUploadId' while calling Listing -> GetInventoryUpdateResulWithGET");

            var localVarPath = "/listings/merchantid/{merchantid}/inventory-uploads/id/{inventoryuploadid}";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<KeyValuePair<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(this.Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, FileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] { ""
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {
                "application/xml"
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            localVarPathParams.Add("merchantid", this.Configuration.ApiClient.ParameterToString(merchantId)); // path parameter
            localVarPathParams.Add("inventoryuploadid", this.Configuration.ApiClient.ParameterToString(inventoryUploadId)); // path parameter


            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetInventoryUpdateResulWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return Configuration.ApiClient.DeserializeXML<ListingUpdateResultResponse>(localVarResponse);

        }

        public DeleteListingResponse DeleteListingWithDELETE(string merchantId, string hbSKU, string merchantSKU)
        {
            if (string.IsNullOrWhiteSpace(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling Listing -> DeleteListingWithDELETE");

            if (string.IsNullOrWhiteSpace(hbSKU))
                throw new ApiException(400, "Missing parameter 'hbSKU' while calling Listing -> DeleteListingWithDELETE");

            if (string.IsNullOrWhiteSpace(merchantSKU))
                throw new ApiException(400, "Missing parameter 'inventoryUploadId' while calling Listing -> DeleteListingWithDELETE");

            var localVarPath = "/listings/merchantid/{merchantid}/sku/{hbsku}/merchantsku/{merchantsku}";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<KeyValuePair<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(this.Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, FileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] { ""
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {
                "*/*"
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            localVarPathParams.Add("merchantid", this.Configuration.ApiClient.ParameterToString(merchantId)); // path parameter
            localVarPathParams.Add("hbsku", this.Configuration.ApiClient.ParameterToString(hbSKU)); // path parameter
            localVarPathParams.Add("merchantsku", this.Configuration.ApiClient.ParameterToString(merchantSKU)); // path parameter

            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.DELETE, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (localVarStatusCode == 200)
                return new DeleteListingResponse()
                {
                    Successful = true,
                    StatusCode = localVarStatusCode
                };
            if(localVarStatusCode == 404 || localVarStatusCode == 400)
                return (DeleteListingResponse)Configuration.ApiClient.Deserialize(localVarResponse, typeof(DeleteListingResponse));

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("DeleteListingWithDELETE", localVarResponse);
                if (exception != null) throw exception;
            }

            return (DeleteListingResponse)Configuration.ApiClient.Deserialize(localVarResponse, typeof(DeleteListingResponse));

        }


        public ChangeListingStatusResponse DeactivateListingStatusWithPOST(string merchantId, string hbSKU)
        {
            return ChangeListingStatus(merchantId, hbSKU, true);
        }

        public ChangeListingStatusResponse ActivateListingStatusWithPOST(string merchantId, string hbSKU)
        {
            return ChangeListingStatus(merchantId, hbSKU, false);
        }

        private ChangeListingStatusResponse ChangeListingStatus(string merchantId, string hbSKU, bool activate)
        {
            if (string.IsNullOrWhiteSpace(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling Listing -> ChangeListingStatus");

            if (string.IsNullOrWhiteSpace(hbSKU))
                throw new ApiException(400, "Missing parameter 'hbSKU' while calling Listing -> ChangeListingStatus");

            var localVarPath = "/listings/merchantid/{merchantid}/sku/{hbsku}/{changetype}";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<KeyValuePair<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(this.Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, FileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] { ""
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {
                "*/*"
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            localVarPathParams.Add("merchantid", this.Configuration.ApiClient.ParameterToString(merchantId)); // path parameter
            localVarPathParams.Add("hbsku", this.Configuration.ApiClient.ParameterToString(hbSKU)); // path parameter


            if(activate)
                localVarPathParams.Add("changetype", this.Configuration.ApiClient.ParameterToString("activate")); // path parameter
            else
                localVarPathParams.Add("changetype", this.Configuration.ApiClient.ParameterToString("deactivate")); // path parameter


            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.POST, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (localVarStatusCode == 200)
                return new ChangeListingStatusResponse()
                {
                    Successful = true,
                    StatusCode = localVarStatusCode
                };
            if(localVarStatusCode == 404 || localVarStatusCode == 400)
                return (ChangeListingStatusResponse)Configuration.ApiClient.Deserialize(localVarResponse, typeof(ChangeListingStatusResponse));

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("ChangeListingStatus", localVarResponse);
                if (exception != null) throw exception;
            }

            return (ChangeListingStatusResponse)Configuration.ApiClient.Deserialize(localVarResponse, typeof(ChangeListingStatusResponse));

        }

        /// <summary>
        /// Ürün listesine ait buybox sıralamasını alır. Maksimum liste uzunluğu 10 olmalıdır.
        /// </summary>
        /// <param name="merchantId">Hepsiburada satıcı ID</param>
        /// <param name="hbSKUs">Ürünlere ait hepsiburada SKU listesi.</param>
        /// <returns>BuyBoxResponse</returns>
        public BuyBoxResponse GetListingsBuyBoxOrderWithGET(string merchantId, List<string> hbSKUs)
        {
            if (string.IsNullOrWhiteSpace(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling Listing -> GetListingsBuyBoxOrderWithGET");

            if (hbSKUs == null)
                throw new ApiException(400, "Missing parameter 'hbSKUs' while calling Listing -> GetListingsBuyBoxOrderWithGET");

            if (hbSKUs.Count == 0)
                throw new ApiException(400, "Required parameter 'hbSKUs' is empty while calling Listing -> GetListingsBuyBoxOrderWithGET");

            var localVarPath = "buybox-orders/merchantid/{MerchantId}?skuList";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<KeyValuePair<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(this.Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, FileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] { ""
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {
                "*/*"
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            localVarPathParams.Add("MerchantId", this.Configuration.ApiClient.ParameterToString(merchantId)); // path parameter
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs(",", "skuList", hbSKUs));


            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetListingsBuyBoxOrderWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return Configuration.ApiClient.DeserializeXML<BuyBoxResponse>(localVarResponse);

        }
        #endregion

    }
}

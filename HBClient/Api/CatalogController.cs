using HBClient.Client;
using HBClient.Model;
using HBClient.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace HBClient.Api
{
    public class CatalogController
    {
        #region Ctor
        public CatalogController()
        {
            //this.Configuration = new HBClient.Client.Configuration { BasePath = "https://mpop-sit.hepsiburada.com" };
            this.Configuration = new HBClient.Client.Configuration { BasePath = "https://mpop.hepsiburada.com" };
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
        public Authenticate GetAuthTokenWithPOST(AuthRequest getAuthToken)
        {
            if (getAuthToken == null)
                throw new ApiException(400, "Missing required model 'getAuthToken' from GetAuthTokenWithPOST");

            if (string.IsNullOrWhiteSpace(getAuthToken.Username))
                throw new ApiException(400, "Required parameter 'username' is missing from GetAuthTokenWithPOST");

            if (string.IsNullOrWhiteSpace(getAuthToken.Password))
                throw new ApiException(400, "Required parameter 'password' is missing from GetAuthTokenWithPOST");


            var localVarPath = "/api/authenticate";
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

            if (getAuthToken != null && getAuthToken.GetType() != typeof(byte[]))
            {
                localVarPostBody = this.Configuration.ApiClient.Serialize(getAuthToken); // http body (model) parameter
            }


            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.POST, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetAuthTokenWithPOST", localVarResponse);
                if (exception != null) throw exception;
            }

            return (Authenticate)Configuration.ApiClient.Deserialize(localVarResponse, typeof(Authenticate));
        }


        public HBCategories GetAllCategoriesWithGET( int? page = 0, int? size = 100, bool leaf = true, bool available = true, string status = "ACTIVE" )
        {

            var localVarPath = "/product/api/categories/get-all-categories";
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



            if (page != null)
                localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "page", page));
            if (size != null)
                localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "size", size));
                localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "leaf", leaf));
                localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "available", available));
                localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "status", status));

            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetAllCategoriesWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return (HBCategories)Configuration.ApiClient.Deserialize(localVarResponse, typeof(HBCategories));
        }


        public CategoryAttributes GetCategoryAttributesWithGET( long categoryId)
        {

            if (categoryId <= 0)
                throw new ApiException(400, "Incorrect parameter 'CategoryId' while calling Catalog -> GetCategoryAttributesWithGET");

            var localVarPath = "/product/api/categories/{categoryId}/attributes";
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

            localVarPathParams.Add("categoryId", this.Configuration.ApiClient.ParameterToString(categoryId)); // path parameter


            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetCategoryAttributesWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return (CategoryAttributes)Configuration.ApiClient.Deserialize(localVarResponse, typeof(CategoryAttributes));
        }


        public CategoryAttributeValues GetAttributeValuesWithGET( long categoryId, string attributeId, int pageNumber, int pageSize)
        {
          

            if (categoryId <= 0)
                throw new ApiException(400, "Incorrect parameter 'CategoryId' while calling Catalog -> GetAttributeValuesWithGET");

            if (string.IsNullOrWhiteSpace(attributeId))
                throw new ApiException(400, "Missing parameter 'attributeId' while calling Catalog -> GetAttributeValuesWithGET");

            var localVarPath = "/product/api/categories/{categoryId}/attribute/{attributeId}/values";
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

            localVarPathParams.Add("categoryId", this.Configuration.ApiClient.ParameterToString(categoryId)); // path parameter
            localVarPathParams.Add("attributeId", this.Configuration.ApiClient.ParameterToString(attributeId));

            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "page", pageNumber));
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "size", pageSize));
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "version", 4));



            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetAttributeValuesWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return (CategoryAttributeValues)Configuration.ApiClient.Deserialize(localVarResponse, typeof(CategoryAttributeValues));
        }

        public TrackingDTO ImportProductWithPOST(List<Product> products)
        {
         

            if (products == null)
                throw new ApiException(400, "Products can not be null while calling Catalog -> ImportProductWithPOST");

            if (products.Count == 0)
                throw new ApiException(400, "Products can not be empty while calling Catalog -> ImportProductWithPOST");

            var localVarPath = "/product/api/products/import";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<KeyValuePair<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(this.Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, FileParameter>();
            Object localVarPostBody = null;

            // to determine the Content-Type header
            String[] localVarHttpContentTypes = new String[] { "multipart/form-data"
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            // to determine the Accept header
            String[] localVarHttpHeaderAccepts = new String[] {
                "*/*"
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);




            //localVarFileParams.Add("file", FileParameter.Create("file", JsonHelper.ObjectToJsonByteArray(products, new UTF8Encoding()), "prducts.json", "application/json"));


            string mainJsonString = "[\n";
            int index = 0;
            foreach (var product in products)
            {
                index++;


                var jsonString = JsonConvert.SerializeObject(product);

                JObject jo = JObject.Parse(jsonString);
                var attributes = (JObject)jo["attributes"];
                var attributePairs = (JObject)attributes["AttributesAndValues"];

                foreach (var pair in attributePairs)
                {
                    attributes.Add(pair.Key, pair.Value);
                }

                attributes.Remove("AttributesAndValues");
                jsonString = jo.ToString();

                mainJsonString = mainJsonString + jsonString;
                if (products.Count() != 0 && products.Count() != index)
                    mainJsonString += ',';
            }
            mainJsonString = mainJsonString + "\n]";


            localVarFileParams.Add("file", FileParameter.Create("file", JsonHelper.ConvertJsonStringToByteArray(mainJsonString, new UTF8Encoding()), "prducts.json", "application/json"));


            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.POST, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("ImportProductWithPOST", localVarResponse);
                if (exception != null) throw exception;
            }

            var response = (TrackingDTO)Configuration.ApiClient.Deserialize(localVarResponse, typeof(TrackingDTO));

            if (!response.Success)
                throw new ApiException(response.Code, $"Error importing products. Error Code : {response.Code}\nError Message: {response.Message.ToString()}");

            return response;
        }

        public PublishProductResponse GetTrackingStatusWithGET( string trackingId, int page = 0, int size = 50)
        {



            if (string.IsNullOrWhiteSpace(trackingId))
                throw new ApiException(400, "Missing 'trackingId' while calling Catalog -> GetTrackingStatusWithGET");

            var localVarPath = "/product/api/products/status/{trackingId}";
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

            localVarPathParams.Add("trackingId", this.Configuration.ApiClient.ParameterToString(trackingId)); // path parameter
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "page", page));
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "size", size));



            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetTrackingStatusWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return (PublishProductResponse)Configuration.ApiClient.Deserialize(localVarResponse, typeof(PublishProductResponse));
        }

        public TrackingIdHistoryResult GetTrackingIdHistoryWithGET( int page = 0, int size = 100, string sort = "desc")
        {

            var localVarPath = "/product/api/products/trackingId-history";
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

            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "page", page));
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "size", size));
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "sort", sort));



            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetTrackingIdHistoryWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return (TrackingIdHistoryResult)Configuration.ApiClient.Deserialize(localVarResponse, typeof(TrackingIdHistoryResult));
        }

        public MertchantProductStatusResponse GetProductStatusesWithPOST( MertchantProductStatusRequest statusRequest)
        {


            var localVarPath = "/product/api/products/check-product-status";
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

            var request = new List<MertchantProductStatusRequest>() { statusRequest };
            localVarPostBody = this.Configuration.ApiClient.Serialize(request); // http body (model) parameter

            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.POST, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetProductStatusesWithPOST", localVarResponse);
                if (exception != null) throw exception;
            }

            return (MertchantProductStatusResponse)Configuration.ApiClient.Deserialize(localVarResponse, typeof(MertchantProductStatusResponse));
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using RestSharp;
using Newtonsoft.Json;
using System.IO;
using System.Text.RegularExpressions;
using HBClient.Client;
using HBClient.Model;

namespace HBClient.Api
{
    public class OrderController
    {

        #region Ctor
        public OrderController()
        {
            //this.Configuration = new HBClient.Client.Configuration { BasePath = "https://oms-external-sit.hepsiburada.com" };
            this.Configuration = new HBClient.Client.Configuration { BasePath = "https://oms-external.hepsiburada.com" };
            ExceptionFactory = HBClient.Client.Configuration.DefaultExceptionFactory;
            Configuration.DateTimeFormat = "yyyy-MM-dd HH:mm";
        }
        #endregion

        #region Private Fields
        private ExceptionFactory _exceptionFactory = (name, response) => null;
        #endregion

        #region Properties
        /// <summary>
        /// Gets the base path of the API client.
        /// </summary>
        /// <value>The base path</value>
        public String GetBasePath()
        {
            return this.Configuration.ApiClient.RestClient.BaseUrl.ToString();
        }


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

        #region Methods
        public OrderDetail GetOrderDetailsWithGET(string merchantId, string ordernumber)
        {
            if(string.IsNullOrEmpty(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling  Orders -> GetOrderDetailsWithGET");

            if(string.IsNullOrEmpty(ordernumber))
                throw new ApiException(400, "Missing parameter 'ordernumber' while calling Orders -> GetOrderDetailsWithGET");


            var localVarPath = "/orders/merchantid/{merchantid}/ordernumber/{ordernumber}";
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

            if (merchantId != null) localVarPathParams.Add("merchantid", this.Configuration.ApiClient.ParameterToString(merchantId)); // path parameter
            if (ordernumber != null) localVarPathParams.Add("ordernumber", this.Configuration.ApiClient.ParameterToString(ordernumber)); // path parameter

            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetOrderDetailsWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return (OrderDetail)Configuration.ApiClient.Deserialize(localVarResponse, typeof(OrderDetail));
        }

        /// <summary>
        /// Sipariş listesini çekmek için kullanılır.
        /// Limit ve offset 10 verildiğinden 10-20 arasındaki siparişleri çeker.
        /// </summary>
        /// <param name="merchantId">Satıcı ID</param>
        /// <param name="offset">. elemandan sonrasındaki listingleri listelemek için kullanılır</param>
        /// <param name="limit">Bir sayfadaki eleman sayısını belirtmek için kullanılır</param>
        /// <param name="enddate">Siparişlerin başlangıç tarihi</param>
        /// <param name="begindate">Siparişlerin bitiş tarihi</param>
        /// <returns></returns>
        public OrdersDTO GetListOfOrdersWithGET(string merchantId, int offset = 0, int limit = 50, DateTime? enddate = null, DateTime? begindate = null)
        {
            if (string.IsNullOrEmpty(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling  Orders -> GetListOfOrdersWithGET");


            var localVarPath = "/orders/merchantid/{merchantid}";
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

            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "offset", 0));
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "limit", 10000));
            if (enddate != null) localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "enddate", enddate));
            if (begindate != null) localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "begindate", begindate));


            // make the HTTP request
            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetListOfOrdersWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return (OrdersDTO)Configuration.ApiClient.Deserialize(localVarResponse, typeof(OrdersDTO));
        }

        public ShippedPackagesDTO GetShippedPackagesWithGET(string merchantId, int offset = 0, int limit = 50, DateTime? enddate = null, DateTime? begindate = null)
        {
            if (string.IsNullOrEmpty(merchantId))
                throw new ApiException(400, "Missing parameter 'merchantId' while calling Orders -> GetShippedPackagesWithGET");

            var localVarPath = "/packages/merchantid/{merchantid}/shipped";
            var localVarPathParams = new Dictionary<String, String>();
            var localVarQueryParams = new List<KeyValuePair<String, String>>();
            var localVarHeaderParams = new Dictionary<String, String>(this.Configuration.DefaultHeader);
            var localVarFormParams = new Dictionary<String, String>();
            var localVarFileParams = new Dictionary<String, FileParameter>();
            Object localVarPostBody = null;

            String[] localVarHttpContentTypes = new String[] {
            };
            String localVarHttpContentType = this.Configuration.ApiClient.SelectHeaderContentType(localVarHttpContentTypes);

            String[] localVarHttpHeaderAccepts = new String[] {
                "*/*"
            };
            String localVarHttpHeaderAccept = this.Configuration.ApiClient.SelectHeaderAccept(localVarHttpHeaderAccepts);
            if (localVarHttpHeaderAccept != null)
                localVarHeaderParams.Add("Accept", localVarHttpHeaderAccept);

            localVarPathParams.Add("merchantid", this.Configuration.ApiClient.ParameterToString(merchantId));
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "offset", offset));
            localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "limit", limit));
            if (enddate != null) localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "enddate", enddate));
            if (begindate != null) localVarQueryParams.AddRange(this.Configuration.ApiClient.ParameterToKeyValuePairs("", "begindate", begindate));

            IRestResponse localVarResponse = (IRestResponse)this.Configuration.ApiClient.CallApi(localVarPath,
                Method.GET, localVarQueryParams, localVarPostBody, localVarHeaderParams, localVarFormParams, localVarFileParams,
                localVarPathParams, localVarHttpContentType);

            int localVarStatusCode = (int)localVarResponse.StatusCode;

            if (ExceptionFactory != null)
            {
                Exception exception = ExceptionFactory("GetShippedPackagesWithGET", localVarResponse);
                if (exception != null) throw exception;
            }

            return (ShippedPackagesDTO)Configuration.ApiClient.Deserialize(localVarResponse, typeof(ShippedPackagesDTO));
        }
        #endregion
    }
}

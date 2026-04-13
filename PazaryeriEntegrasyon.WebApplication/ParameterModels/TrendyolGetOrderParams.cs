using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PazaryeriEntegrasyon.WebApplication.Util;

namespace PazaryeriEntegrasyon.WebApplication.ParameterModels
{
    public enum OrderByDirection
    {
        ASC,
        DESC
    };

    public enum OrderByField
    {
        LastModifiedDate,
        CreatedDate,
        PackageLastModifiedDate
    };



    public class TrendyolGetOrderParams
    {
        public DateTime? EndDate { get; set; }

        public DateTime? StartDate { get; set; }

       
        /// <summary>
        /// Available values : ASC, DESC
        /// </summary>
        public OrderByDirection OrderByDirection { get; set; }

        /// <summary>
        /// Available values : LastModifiedDate, CreatedDate, PackageLastModifiedDate
        /// </summary>
        public OrderByField OrderByField { get; set; }

        /// <summary>
        /// DateStamp olarak verilmeli.
        /// </summary>
        public long? OrderDate { get; set; }

        /// <summary>
        /// Belirli bir sipariş numarasını getirir.
        /// </summary>
        public string OrderNumber { get; set; }

        /// <summary>
        /// Sayfa numarası
        /// </summary>
        public int? Page { get; set; }

        /// <summary>
        /// Page Size
        /// Maks 200
        /// </summary>
        public int? Size { get; set; }


        /// <summary>
        /// İstenilen StatusListesi
        /// </summary>
        public List<string> StatusList { get; set; }

    }
}

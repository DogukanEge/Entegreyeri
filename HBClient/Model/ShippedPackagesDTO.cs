using System.Collections.Generic;
using System.Runtime.Serialization;

namespace HBClient.Model
{
    [DataContract]
    public class ShippedPackagesDTO
    {
        [DataMember(Name = "totalCount")]
        public int TotalCount { get; set; }

        [DataMember(Name = "limit")]
        public long Limit { get; set; }

        [DataMember(Name = "offset")]
        public int Offset { get; set; }

        [DataMember(Name = "pageCount")]
        public int PageCount { get; set; }

        [DataMember(Name = "items")]
        public IList<ShippedPackageInfo> Items { get; set; }
    }
}

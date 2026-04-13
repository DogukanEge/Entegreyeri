using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class Invoice
    {

        [DataMember(Name = "turkishIdentityNumber")]
        public string TurkishIdentityNumber { get; set; }

        [DataMember(Name = "taxNumber")]
        public string TaxNumber { get; set; }

        [DataMember(Name = "taxOffice")]
        public string TaxOffice { get; set; }

        [DataMember(Name = "address")]
        public Address Address { get; set; }
    }
}

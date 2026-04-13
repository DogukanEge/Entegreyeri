using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace HBClient.Model
{
    [DataContract]
    public class Address
    {

        [DataMember(Name = "addressId")]
        public string AddressId { get; set; }

        [DataMember(Name = "address")]
        public string AddressLine { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "email")]
        public string Email { get; set; }

        [DataMember(Name = "countryCode")]
        public string CountryCode { get; set; }

        [DataMember(Name = "phoneNumber")]
        public string PhoneNumber { get; set; }

        [DataMember(Name = "alternatePhoneNumber")]
        public string AlternatePhoneNumber { get; set; }

        [DataMember(Name = "district")]
        public string District { get; set; }

        [DataMember(Name = "city")]
        public string City { get; set; }

        [DataMember(Name = "town")]
        public string Town { get; set; }
    }
}

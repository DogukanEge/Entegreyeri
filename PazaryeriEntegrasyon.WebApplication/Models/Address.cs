using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class Address : BaseEntity
    {
        public Customer Customer { get; set; }

        public int CustomerId { get; set; }

        public string AddressLine1 { get; set; }

        public string AddressLine2 { get; set; }

        /// <summary>
        /// İl
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// İlçe
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// Posta Kodu
        /// </summary>
        public string PostalCode { get; set; }

        public string Company { get; set; }

        public string EMail { get; set; }

        public string Phone { get; set; }

        public int AddressType { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string FullName { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Models
{
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string EMail { get; set; }

        /// <summary>
        /// TC Kimlik No
        /// </summary>
        public string TCIdentityNumber { get; set; }

        public string PhoneNumber { get; set; }

        public virtual ICollection<Address> Addresses { get; set; }

        public string KorgunCustomerCode { get; set; }

        public string FullName { get; set; }

    }
}

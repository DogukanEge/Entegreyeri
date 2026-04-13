using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class CustomerService : ICustomerService
    {
        #region Fields
        private readonly IRepository<Customer> _customerRepository;
        #endregion

        #region Ctor
        public CustomerService(IRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }
        #endregion


        #region Methods
        public void CreateCustomer(Customer customer)
        {
            _customerRepository.Insert(customer);
        }


        public Customer GetCustomerByTC(string tcIdentityNo)
        {
            return _customerRepository.Table.Where(o => o.TCIdentityNumber == tcIdentityNo).FirstOrDefault();
        }

        public void UpdateCustomer(Customer customer)
        {
            _customerRepository.Update(customer);
        }
        #endregion
    }
}

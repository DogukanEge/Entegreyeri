using DocumentFormat.OpenXml.Drawing;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.ViewModels
{
    public class IndexVM
    {
        public IndexVM()
        {
            LastOrders = new List<Order>();
            ProductSaleNumbers = new List<ProductSaleNumber>();
        }

        public List<Order> LastOrders { get; set; }

        public List<ProductSaleNumber> ProductSaleNumbers { get; set; }
    }

    public class ProductSaleNumber
    {
        public Product Product { get; set; }

        public int NumberOfSold { get; set; }
    }
}

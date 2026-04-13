using HBClient.Api;
using HBClient.Model;
using Microsoft.EntityFrameworkCore;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services.Hepsiburada
{
    public class HepsiburadaOrderService : IHepsiburadaOrderService
    {
        #region Fields
        private readonly IConfigurationService<HepsiburadaConfiguration> _configurationService;
        private readonly OrderController _hbOrderController;
        private readonly IProductService _productService;
        private readonly IMarketplaceSKUService _marketplaceSKUService;
        #endregion

        #region Ctor
        public HepsiburadaOrderService(IConfigurationService<HepsiburadaConfiguration> configurationService,
                                        OrderController hbOrderController,
                                        IProductService productService,
                                        IMarketplaceSKUService marketplaceSKUService)
        {
            _configurationService = configurationService;
            _hbOrderController = hbOrderController;
            _productService = productService;
            _marketplaceSKUService = marketplaceSKUService;
        }
        #endregion

        #region Private methods

        private void ParseFullName(string fullName, out string firstName, out string lastName, out bool isValid)
        {
            if (!fullName.Contains(' '))
            {
                firstName = fullName;
                lastName = fullName;
                isValid = false;
                return;
            }

            firstName = fullName.Substring(0, fullName.IndexOf(' '));
            lastName = fullName.Substring(fullName.IndexOf(' ') + 1);
            isValid = true;
        }
        private Order MapHBOrderToSystemOrder(OrderInfo hbOrderInfo)
        {
            ParseFullName(hbOrderInfo.Invoice.Address.Name, out string firstName, out string lastName, out bool isValidName);

            string customerFirstName = isValidName ? firstName : hbOrderInfo.Invoice.Address.Name;
            string customerLastName = isValidName ? lastName : hbOrderInfo.Invoice.Address.Name;

            //string CTc = null;
            //if (hbOrderInfo.Invoice.TurkishIdentityNumber == null || hbOrderInfo.Invoice.TurkishIdentityNumber == "")
            //{
            //    CTc = "11111111111";

            //}
            //else
            //{
            //    CTc = hbOrderInfo.Invoice.TurkishIdentityNumber;

            //}

            var customer = new Models.Customer()
            { };

            if (hbOrderInfo.Warehouse.ShippingModel == "BNPLMP")
            {
                customer = new Models.Customer()
                {
                    TCIdentityNumber = hbOrderInfo.Invoice.TurkishIdentityNumber,
                    EMail = "tedarikciiletisim@hepsiburada.com.tr",
                    FullName = "D-Market Elektronik Hizmetler ve Tic. A.Ş.",
                    FirstName = "D-Market Elektronik Hizmetler ve Tic. A.Ş.",
                    LastName = "",
                    PhoneNumber = hbOrderInfo.Invoice.Address.PhoneNumber
                };
            }
            else
            {
                customer = new Models.Customer()
                {
                    TCIdentityNumber = hbOrderInfo.Invoice.TurkishIdentityNumber,
                    EMail = hbOrderInfo.Invoice.Address.Email,
                    FullName = hbOrderInfo.Invoice.Address.Name,
                    FirstName = customerFirstName,
                    LastName = customerLastName,
                    PhoneNumber = hbOrderInfo.Invoice.Address.PhoneNumber
                };
            }

            bool sameAddress = hbOrderInfo.Invoice.Address.AddressId == hbOrderInfo.ShippingAddress.AddressId;
            var address = new Models.Address()
            { };
            if (hbOrderInfo.Warehouse.ShippingModel == "BNPLMP")
            {
                address = new Models.Address()
                {
                    AddressLine1 = "Kuştepe mah. Mecidiyeköy yolu cad.Trump Towers Kule 2 No:12 K:2 34387",
                    AddressType = sameAddress ? (int)AddressType.Both : (int)AddressType.ShipmentAddress,
                    City = "İstanbul",
                    EMail = "tedarikciiletisim@hepsiburada.com.tr",
                    District = "Şişli",
                    Phone = "",
                    PostalCode = "34487",
                    FirstName = "D-Market Elektronik Hizmetler ve Tic. A.Ş.",
                    LastName = "",
                    FullName = "D-Market Elektronik Hizmetler ve Tic. A.Ş.",
                    Company = "Boğaziçi Kurumlar VD" + " |" + "34487"

                };
            }
            else
            {
                address = new Models.Address()
                {
                    AddressLine1 = hbOrderInfo.ShippingAddress.AddressLine,
                    AddressType = sameAddress ? (int)AddressType.Both : (int)AddressType.ShipmentAddress,
                    City = hbOrderInfo.ShippingAddress.City,
                    EMail = hbOrderInfo.ShippingAddress.Email,
                    District = hbOrderInfo.ShippingAddress.District,
                    Phone = hbOrderInfo.ShippingAddress.PhoneNumber,
                    PostalCode = hbOrderInfo.ShippingAddress.CountryCode,
                    FirstName = customerFirstName,
                    LastName = customerLastName,
                    FullName = customerFirstName + " " + customerLastName,
                    Company = hbOrderInfo.Invoice.TaxOffice + "|" + hbOrderInfo.Invoice.TaxNumber

                };
            }


            customer.Addresses = new List<Models.Address>();

            customer.Addresses.Add(address);
            if (!sameAddress)
            {
                var invoiceAddress = new Models.Address()
                { };
                if (hbOrderInfo.Warehouse.ShippingModel == "BNPLMP")
                {
                    invoiceAddress = new Models.Address()
                    {
                        AddressLine1 = "Kuştepe mah. Mecidiyeköy yolu cad.Trump Towers Kule 2 No:12 K:2 34387",
                        AddressType = sameAddress ? (int)AddressType.Both : (int)AddressType.ShipmentAddress,
                        City = "İstanbul",
                        EMail = "tedarikciiletisim@hepsiburada.com.tr",
                        District = "Şişli",
                        Phone = "",
                        PostalCode = "34487",
                        FirstName = "D-Market Elektronik Hizmetler ve Tic. A.Ş.",
                        LastName = "",
                        FullName = "D-Market Elektronik Hizmetler ve Tic. A.Ş.",
                        Company = "Boğaziçi Kurumlar VD" + " |" + "34487"

                    };
                }
                else
                {
                    invoiceAddress = new Models.Address()
                    {

                        AddressLine1 = hbOrderInfo.Invoice.Address.AddressLine,
                        AddressType = (int)AddressType.InvoiceAddress,
                        City = hbOrderInfo.Invoice.Address.City,
                        EMail = hbOrderInfo.Invoice.Address.Email,
                        District = hbOrderInfo.Invoice.Address.District,
                        Phone = hbOrderInfo.Invoice.Address.PhoneNumber,
                        PostalCode = hbOrderInfo.Invoice.Address.CountryCode,
                        FirstName = customerFirstName,
                        LastName = customerLastName,
                        FullName = customerFirstName + " " + customerLastName,
                        Company = hbOrderInfo.Invoice.TaxOffice + "|" + hbOrderInfo.Invoice.TaxNumber
                    };
                }

                customer.Addresses.Add(invoiceAddress);
            }

            var orderItems = new List<OrderItem>();

            var orderDetails = GetOrderDetailsForOrder(hbOrderInfo.OrderNumber);

            foreach (var item in orderDetails.Items)
            {
                //string systemSKU = Util.HepsiburadaHelper.DecodeSKU(item.MerchantSKU, out string xkod, out string ykod);

                //var correspondingProduct = _marketplaceSKUService.GetProductFromSKU(systemSKU, Marketplace.Hepsiburada);

                //var correspondingProduct = _productService.GetProductBySku(systemSKU)
                //                           .Include(o => o.ProductVariants).Single();

                //var correspondingVariant = correspondingProduct.ProductVariants.Where(o => o.XKod == xkod && o.YKod == ykod).Single();


                //ürünün sistemdeki Id'si ile kayıt et
                //orderItems.Add(new OrderItem()
                //{
                //    Quantity = item.Quantity,
                //    ItemPrice = (decimal)item.TotalPrice.Amount,
                //    ItemDiscount = (decimal)item.HbDiscount.TotalPrice.Amount,
                //    ProductVariantId = correspondingVariant.Id
                //});

                try
                {
                    string systemSKU = Util.HepsiburadaHelper.DecodeSKU(item.MerchantSKU, out string xkod, out string ykod);

                    var correspondingProduct = _marketplaceSKUService.GetProductFromSKU(systemSKU, Marketplace.Hepsiburada);

                    //var correspondingProduct = _productService.GetProductBySku(systemSKU)
                    //                           .Include(o => o.ProductVariants).Single();

                    var correspondingVariant = correspondingProduct.ProductVariants.Where(o => o.XKod == xkod && o.YKod == ykod).Single();


                    //ürünün sistemdeki Id'si ile kayıt et
                    orderItems.Add(new OrderItem()
                    {
                        Quantity = item.Quantity,
                        ItemPrice = (decimal)item.TotalPrice.Amount + (decimal)item.HbDiscount.TotalPrice.Amount,
                        ItemDiscount = (decimal)item.HbDiscount.TotalPrice.Amount,
                        ProductVariantId = correspondingVariant.Id
                    });
                }
                catch
                {

                }

            }

            return new Order()
            {
                OrderDate = hbOrderInfo.OrderDate,
                OrderNumber = hbOrderInfo.OrderNumber,
                Status = hbOrderInfo.Status,
                ProcessedInKorgun = false,
                Marketplace = (int)Marketplace.Hepsiburada,
                TotalPrice = (decimal)hbOrderInfo.TotalPrice.Amount,
                TotalDiscount = (decimal)hbOrderInfo.HbDiscount.TotalPrice.Amount,
                Customer = customer,
                OrderItems = orderItems
            };
        }

        private Order MapHBOrderDetailToSystemOrder(OrderDetail orderDetail)
        {
            if (orderDetail == null)
                throw new ArgumentNullException(nameof(orderDetail));

            var firstItem = orderDetail.Items?.FirstOrDefault();

            if (firstItem == null)
                throw new ApplicationException($"Order detail items can not be empty. OrderNumber: {orderDetail.OrderNumber}");

            firstItem.OrderNumber = orderDetail.OrderNumber;

            if (orderDetail.OrderDate != default(DateTime))
            {
                firstItem.OrderDate = orderDetail.OrderDate;
            }

            firstItem.Invoice = orderDetail.Invoice;
            firstItem.ShippingAddress = orderDetail.DeliveryAddress;

            return MapHBOrderToSystemOrder(firstItem);
        }

        private OrderDetail GetOrderDetailsForOrder(string orderNumber)
        {
            var config = _configurationService.GetConfigration();

            return _hbOrderController.GetOrderDetailsWithGET(config.MerchantId, orderNumber);
        }
        #endregion

        #region Methods
        public List<Order> GetOrdersFromHepsiburada(DateTime? beginDate = null, DateTime? endDate = null)
        {
            var config = _configurationService.GetConfigration();

            if (config == null)
                throw new ArgumentNullException("Hepsiburada configuration is null");

            _hbOrderController.Configuration.Username = config.APIUsername;
            _hbOrderController.Configuration.Password = config.APIPassword;

            int pageNumber = 0;
            int pageSize = 100;
            var orderList = new List<Order>();
            OrdersDTO hbOrders;

            do
            {
                int offSet = Convert.ToInt32(pageNumber * pageSize);
                hbOrders = _hbOrderController.GetListOfOrdersWithGET(config.MerchantId, offSet, pageSize, endDate, beginDate);

                foreach (var orderInfo in hbOrders.OrderInfos)
                {
                    orderList.Add(MapHBOrderToSystemOrder(orderInfo));
                }

                pageNumber++;
            }
            while (pageNumber < hbOrders.PageCount);

            return orderList;
        }

        public List<Order> GetShippedOrdersFromHepsiburada(DateTime? beginDate = null, DateTime? endDate = null)
        {
            var config = _configurationService.GetConfigration();

            if (config == null)
                throw new ArgumentNullException("Hepsiburada configuration is null");

            _hbOrderController.Configuration.Username = config.APIUsername;
            _hbOrderController.Configuration.Password = config.APIPassword;

            int pageNumber = 0;
            int pageSize = 100;
            var orderNumbers = new HashSet<string>();
            ShippedPackagesDTO shippedPackages;

            do
            {
                int offSet = Convert.ToInt32(pageNumber * pageSize);
                shippedPackages = _hbOrderController.GetShippedPackagesWithGET(config.MerchantId, offSet, pageSize, endDate, beginDate);

                if (shippedPackages.Items != null)
                {
                    foreach (var package in shippedPackages.Items.Where(o => !string.IsNullOrWhiteSpace(o.OrderNumber)))
                    {
                        orderNumbers.Add(package.OrderNumber);
                    }
                }

                pageNumber++;
            }
            while (pageNumber < shippedPackages.PageCount);

            var orderList = new List<Order>();

            foreach (var orderNumber in orderNumbers)
            {
                var orderDetail = GetOrderDetailsForOrder(orderNumber);
                orderList.Add(MapHBOrderDetailToSystemOrder(orderDetail));
            }

            return orderList;
        }

        public List<Order> GetOrdersFromHepsiburadaByOrderNumbers(List<string> orderNumbers)
        {
            if (orderNumbers == null)
                throw new ArgumentNullException(nameof(orderNumbers));

            var config = _configurationService.GetConfigration();

            if (config == null)
                throw new ArgumentNullException("Hepsiburada configuration is null");

            _hbOrderController.Configuration.Username = config.APIUsername;
            _hbOrderController.Configuration.Password = config.APIPassword;

            var normalizedOrderNumbers = orderNumbers
                .Where(o => !string.IsNullOrWhiteSpace(o))
                .Select(o => o.Trim())
                .Distinct()
                .ToList();

            var orderList = new List<Order>();

            foreach (var orderNumber in normalizedOrderNumbers)
            {
                var orderDetail = GetOrderDetailsForOrder(orderNumber);
                orderList.Add(MapHBOrderDetailToSystemOrder(orderDetail));
            }

            return orderList;
        }
        #endregion
    }
}

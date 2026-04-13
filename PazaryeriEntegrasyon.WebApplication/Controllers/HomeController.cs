using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using DocumentFormat.OpenXml.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PazaryeriEntegrasyon.WebApplication.BackgroundWorkers;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.DTO;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.ParameterModels;
using PazaryeriEntegrasyon.WebApplication.Services;
using PazaryeriEntegrasyon.WebApplication.Services.Korgun;
using PazaryeriEntegrasyon.WebApplication.Services.Trendyol;
using PazaryeriEntegrasyon.WebApplication.ViewModels;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IActiveMarketplaceService _activeMarketplaceService;
        private readonly ITrendyolProductService _trendyolProductService;
        private readonly IPublishedProductService _publishedProductService;
        private readonly IMaskedBarcodeService _maskedBarcodeService;
        private readonly IKorgunService _korgunService;
        public HomeController(IProductService productService,
                              IActiveMarketplaceService activeMarketplaceService,
                              IOrderService orderService,
                              ITrendyolProductService trendyolProductService,
                              IPublishedProductService publishedProductService,
                              IMaskedBarcodeService maskedBarcodeService,
                              IKorgunService korgunService)
        {
            _productService = productService;
            _activeMarketplaceService = activeMarketplaceService;
            _orderService = orderService;
            _trendyolProductService = trendyolProductService;
            _publishedProductService = publishedProductService;
            _maskedBarcodeService = maskedBarcodeService;
            _korgunService = korgunService;
        }

        public IActionResult Index()
        {
            var vm = new IndexVM();

            var orders = _orderService.GetAllOrdersAsIQueryable();

            vm.LastOrders = orders.OrderByDescending(o => o.OrderDate).Take(10).Include(o => o.Customer).ToList();

            var orderItems = _orderService.GetAllOrderItemsAsIQueryable();

            var mostSold = (from item in orderItems
                            group item.Quantity by item.ProductVariant.ParentProduct into g
                            orderby g.Sum() descending
                            select new ProductSaleNumber { NumberOfSold = g.Count(), Product = g.Key }).Take(10).ToList();

            vm.ProductSaleNumbers = mostSold;
            return View(vm);
        }

        public JsonResult OrderTotals(int numberOfBars = 10)
        {
            var orders = _orderService.GetAllOrdersAsIQueryable();

            var startDate = DateTime.Now;
            var endDate = startDate.Date.AddDays(-numberOfBars + 1);

            List<OrdersSummaryForMarketplace> summary = new List<OrdersSummaryForMarketplace>();

            if (_activeMarketplaceService.TrendyolActive())
            {
                var trendyolOrdersSummary = Enumerable
                    .Range(0, 1 + (startDate - endDate).Days)
                    .Select(x => endDate.AddDays(x))
                    .GroupJoin(orders.Select(o => o).Where(o => o.Marketplace == (int)Marketplace.Trendyol),
                        dt => dt, o => o.OrderDate.Date,
                        (dt, ordersPerDay) => new OrdersSummaryDTO { Date = dt.Date.ToShortDateString(), NumberOfOrders = (int)ordersPerDay.Sum(o => o.TotalPrice) })
                    .ToList();

                var trendyolSummary = new OrdersSummaryForMarketplace()
                {
                    Marketplace = "Trendyol"
                };

                foreach (var item in trendyolOrdersSummary)
                {
                    trendyolSummary.Orders.Add(item);
                }

                summary.Add(trendyolSummary);
            }

            if (_activeMarketplaceService.HepsiburadaActive())
            {
                var hepsiburadaOrdersSummary = Enumerable
                    .Range(0, 1 + (startDate - endDate).Days)
                    .Select(x => endDate.AddDays(x))
                    .GroupJoin(orders.Select(o => o).Where(o => o.Marketplace == (int)Marketplace.Hepsiburada),
                        dt => dt, o => o.OrderDate.Date,
                        (dt, ordersPerDay) => new OrdersSummaryDTO { Date = dt.Date.ToShortDateString(), NumberOfOrders = (int)ordersPerDay.Sum(o => o.TotalPrice) })
                    .ToList();

                var hbSummary = new OrdersSummaryForMarketplace()
                {
                    Marketplace = "Hepsiburada"
                };

                foreach (var item in hepsiburadaOrdersSummary)
                {
                    hbSummary.Orders.Add(item);
                }

                summary.Add(hbSummary);

            }

            var summaryJson = JsonConvert.SerializeObject(summary);

            return Json(summary);

        }

        public JsonResult NumberOfOrders(int numberOfBars = 10)
        {
            var orders = _orderService.GetAllOrdersAsIQueryable();

            var startDate = DateTime.Now;
            var endDate = startDate.Date.AddDays(-numberOfBars+1);
            List<OrdersSummaryForMarketplace> summary = new List<OrdersSummaryForMarketplace>();

            if (_activeMarketplaceService.TrendyolActive())
            {
                var trendyolOrdersSummary = Enumerable
                    .Range(0, 1 + (startDate - endDate).Days)
                    .Select(x => endDate.AddDays(x))
                    .GroupJoin(orders.Select(o => o).Where(o => o.Marketplace == (int)Marketplace.Trendyol),
                        dt => dt, o => o.OrderDate.Date,
                        (dt, ordersPerDay) => new OrdersSummaryDTO { Date = dt.Date.ToShortDateString(), NumberOfOrders = ordersPerDay.Count() })
                    .ToList();

                var trendyolSummary = new OrdersSummaryForMarketplace()
                {
                    Marketplace = "Trendyol"
                };

                foreach (var item in trendyolOrdersSummary)
                {
                    trendyolSummary.Orders.Add(item);
                }
                summary.Add(trendyolSummary);
            }


            if (_activeMarketplaceService.HepsiburadaActive())
            {
                var hbOrderSummary = Enumerable
                    .Range(0, 1 + (startDate - endDate).Days)
                    .Select(x => endDate.AddDays(x))
                    .GroupJoin(orders.Select(o => o).Where(o => o.Marketplace == (int)Marketplace.Hepsiburada),
                        dt => dt, o => o.OrderDate.Date,
                        (dt, ordersPerDay) => new OrdersSummaryDTO { Date = dt.Date.ToShortDateString(), NumberOfOrders = ordersPerDay.Count() })
                    .ToList();

                var hbSummary = new OrdersSummaryForMarketplace()
                {
                    Marketplace = "Hepsiburada"
                };

                foreach (var item in hbOrderSummary)
                {
                    hbSummary.Orders.Add(item);
                }
                summary.Add(hbSummary);

            }


            var summaryJson = JsonConvert.SerializeObject(summary);

            return Json(summary);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult BarcodeRemove()
        {
            var vm = new BarcodeRemoveVM();

            var products = _trendyolProductService.GetProducts();

            foreach(var product in products.Where(o => o.Approved == false))
            {
                var productVariant = _productService.GetProductVariantByBardoce(product.Barcode);

                if (productVariant == null)
                    continue;

                _publishedProductService.RemovePublishedProduct(productVariant.Id, Marketplace.Trendyol);

                _maskedBarcodeService.RemoveMaskedBarcode(product.Barcode);

                vm.RemovedBarcodes.Add(product.Barcode);
                vm.RemovedProductCount++;
            }

            return View(vm);
        }

        public IActionResult ResetPictures()
        {
            _korgunService.ResetPictures();
            return RedirectToAction("Index");
        }
    }
}

using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface IOrderService
    {
        void CreateOrder(Order order);

        void InsertOrder(Order order);

        void InsertOrder(List<Order> orders);

        void UpdateOrder(Order order);

        IQueryable<Order> GetOrdersForMarketplace(Marketplace marketplace);

        IQueryable<Order> GetAllOrdersAsIQueryable();

        IQueryable<OrderItem> GetAllOrderItemsAsIQueryable();

        /// <summary>
        /// OrderNumbera ait siparişin olup olmadığını kontrol eder.
        /// </summary>
        /// <param name="orderNumber"></param>
        /// <returns></returns>
        bool OrderExists(string orderNumber);

        DateTime? GetLastOrderDateForMarketplace(Marketplace marketplace);

        /// <summary>
        /// Order sistem tarafından muhasebeye aktarılmışmı döndürür.
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        bool OrderProcessedInAccountingBySystem(int orderId);

        void ChangeAccountingStatusToUnprocessed(int orderId);

        void ChangedAccountingStatusToProcessed(int orderId);
    }
}

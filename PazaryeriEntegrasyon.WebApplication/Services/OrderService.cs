using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;

        public OrderService(IRepository<Order> orderRepository,
                            IRepository<OrderItem> orderItemRepository)
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
        }

        public void CreateOrder(Order order)
        {
            _orderRepository.Insert(order);
        }

        public IQueryable<Order> GetOrdersForMarketplace(Marketplace marketplace)
        {
            return _orderRepository.Table.Where(o => o.Marketplace == (int)marketplace);
        }

        public void InsertOrder(List<Order> orders)
        {
            _orderRepository.Insert(orders);
        }

        public void UpdateOrder(Order order)
        {
            _orderRepository.Update(order);
        }

        public DateTime? GetLastOrderDateForMarketplace(Marketplace marketplace)
        {
            return _orderRepository.TableNoTracking.Where(o => o.Marketplace == (int)marketplace)
                   .OrderByDescending(c => c.OrderDate)
                   .Select(o => o.OrderDate)
                   .FirstOrDefault();

        }

        public void InsertOrder(Order order)
        {
            _orderRepository.Insert(order);
        }

        public bool OrderExists(string orderNumber)
        {
            return _orderRepository.TableNoTracking.Where(o => o.OrderNumber == orderNumber).Count() != 0;
        }

        public IQueryable<Order> GetAllOrdersAsIQueryable()
        {
            return _orderRepository.Table;
        }

        public IQueryable<OrderItem> GetAllOrderItemsAsIQueryable()
        {
            return _orderItemRepository.Table;
        }

        public bool OrderProcessedInAccountingBySystem(int orderId)
        {
            var order = _orderRepository.TableNoTracking
                .Where(o => o.Id == orderId).Single();

            //tarih yoksa sistem işlememiş
            if (order.KorgunProcessedDate == null)
                return false;

            //tarih default ise sistem işlememiş
            if (order.KorgunProcessedDate == default(DateTime))
                return false;

            //muhasebe durumu
            return order.ProcessedInKorgun;
        }

        public void ChangeAccountingStatusToUnprocessed(int orderId)
        {
            var order = _orderRepository.Table.Where(o => o.Id == orderId).Single();
            order.ProcessedInKorgun = false;
            _orderRepository.Update(order);
        }

        public void ChangedAccountingStatusToProcessed(int orderId)
        {
            var order = _orderRepository.Table.Where(o => o.Id == orderId).Single();
            order.ProcessedInKorgun = true;
            _orderRepository.Update(order);
        }
    }
}

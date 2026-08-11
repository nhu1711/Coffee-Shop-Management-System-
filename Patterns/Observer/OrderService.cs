using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Observer
{
    public class OrderService : IOrderSubject
    {
        private static OrderService _instance;
        private static readonly object _lock = new object();
        private List<IOrderObserver> _observers;
        private List<object> _orders; // Giả lập danh sách orders

        private OrderService()
        {
            _observers = new List<IOrderObserver>();
            _orders = new List<object>();
        }

        public static OrderService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new OrderService();
                        }
                    }
                }
                return _instance;
            }
        }

        public void Attach(IOrderObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
                System.Diagnostics.Debug.WriteLine($"[OrderService] Attached observer: {observer.GetObserverName()}");
            }
        }

        public void Detach(IOrderObserver observer)
        {
            if (_observers.Contains(observer))
            {
                _observers.Remove(observer);
                System.Diagnostics.Debug.WriteLine($"[OrderService] Detached observer: {observer.GetObserverName()}");
            }
        }

        public void NotifyObservers(OrderEvent orderEvent)
        {
            System.Diagnostics.Debug.WriteLine($"[OrderService] Notifying {_observers.Count} observers about event: {orderEvent.EventType} - Order: {orderEvent.OrderCode}");

            foreach (var observer in _observers)
            {
                observer.Update(orderEvent);
            }
        }

        public List<IOrderObserver> GetObservers()
        {
            return _observers.ToList();
        }

        // Phương thức tạo order mới - gọi khi Cashier confirm order
        public void CreateOrder(int orderId, string orderCode)
        {
            // Giả lập tạo order
            var orderEvent = new OrderEvent(
                OrderEventType.OrderCreated,
                orderId,
                orderCode,
                "Ordered"
            );

            NotifyObservers(orderEvent);
        }

        // Phương thức cập nhật trạng thái order - gọi khi Bartender thay đổi status
        public void UpdateOrderStatus(int orderId, string orderCode, string oldStatus, string newStatus)
        {
            var orderEvent = new OrderEvent(
                OrderEventType.OrderStatusChanged,
                orderId,
                orderCode,
                newStatus,
                oldStatus
            );

            NotifyObservers(orderEvent);
        }
    }
}

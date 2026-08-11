using CoffeeShopManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Models.DTO
{
    public class OrderEvent
    {
        public OrderEventType EventType { get; set; }
        public int OrderId { get; set; }
        public string OrderCode { get; set; }
        public string OldStatus { get; set; }
        public string NewStatus { get; set; }
        public DateTime OccurredAt { get; set; }

        public OrderEvent(OrderEventType eventType, int orderId, string orderCode, string newStatus, string oldStatus = null)
        {
            EventType = eventType;
            OrderId = orderId;
            OrderCode = orderCode;
            NewStatus = newStatus;
            OldStatus = oldStatus;
            OccurredAt = DateTime.Now;
        }
    }
}

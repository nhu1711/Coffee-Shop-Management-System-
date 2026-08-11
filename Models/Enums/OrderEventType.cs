using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Models.Enums
{
    public enum OrderEventType
    {
        OrderCreated,      // Order mới được tạo
        OrderStatusChanged // Trạng thái order thay đổi
    }
}

using CoffeeShopManagement.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Observer
{
    public interface IOrderObserver
    {
        void Update(OrderEvent orderEvent);
        string GetObserverName();
    }
}

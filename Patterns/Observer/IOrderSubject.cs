using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Observer
{
    public interface IOrderSubject
    {
        void Attach(IOrderObserver observer);
        void Detach(IOrderObserver observer);
        void NotifyObservers(Models.DTO.OrderEvent orderEvent);
        List<IOrderObserver> GetObservers();
    }
}

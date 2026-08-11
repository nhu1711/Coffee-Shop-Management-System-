using CoffeeShopManagement.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Decorator
{
    public class BeverageDecorator : IBeverage
    {
        protected IBeverage _beverage;

        protected BeverageDecorator(IBeverage beverage)
        {
            _beverage = beverage;
        }

        public virtual string GetDescription() => _beverage.GetDescription();
        public virtual decimal GetPrice() => _beverage.GetPrice();
        public virtual int GetProductId() => _beverage.GetProductId();
        public virtual int? GetSizeId() => _beverage.GetSizeId();
        public virtual List<AddOnSelection> GetAddOns() => _beverage.GetAddOns();
    }
}

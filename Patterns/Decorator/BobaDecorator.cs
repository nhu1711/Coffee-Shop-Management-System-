using CoffeeShopManagement.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Decorator
{
    public class BobaDecorator : BeverageDecorator
    {
        private int _addOnId;
        private string _addOnName;
        private decimal _price;
        private int _quantity;

        public BobaDecorator(IBeverage beverage, int addOnId, string addOnName, decimal price, int quantity = 1)
            : base(beverage)
        {
            _addOnId = addOnId;
            _addOnName = addOnName;
            _price = price;
            _quantity = quantity;
        }

        public override string GetDescription()
        {
            return _quantity == 1 ? $"{_beverage.GetDescription()} + {_addOnName}"
                                  : $"{_beverage.GetDescription()} + {_addOnName} x{_quantity}";
        }

        public override decimal GetPrice() => _beverage.GetPrice() + (_price * _quantity);

        public override List<AddOnSelection> GetAddOns()
        {
            var addOns = _beverage.GetAddOns();
            var existing = addOns.FirstOrDefault(a => a.AddOnId == _addOnId);
            if (existing != null)
                existing.Quantity += _quantity;
            else
                addOns.Add(new AddOnSelection { AddOnId = _addOnId, Name = _addOnName, Price = _price, Quantity = _quantity, Type = "Topping" });
            return addOns;
        }
    }
}

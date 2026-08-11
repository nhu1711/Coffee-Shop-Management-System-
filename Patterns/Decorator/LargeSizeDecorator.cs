using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Decorator
{
    public  class LargeSizeDecorator : BeverageDecorator
    {
        private int _sizeId;
        private string _sizeName;
        private decimal _priceAdjustment;

        public LargeSizeDecorator(IBeverage beverage, int sizeId, string sizeName, decimal priceAdjustment)
            : base(beverage)
        {
            _sizeId = sizeId;
            _sizeName = sizeName;
            _priceAdjustment = priceAdjustment;
        }

        public override string GetDescription() => $"{_beverage.GetDescription()} ({_sizeName})";
        public override decimal GetPrice() => _beverage.GetPrice() + _priceAdjustment;
        public override int? GetSizeId() => _sizeId;
    }
}

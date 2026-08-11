using CoffeeShopManagement.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Decorator
{
    public class BaseBeverage : IBeverage
    {
        private int _productId;
        private string _productName;
        private decimal _basePrice;
        private int? _sizeId;
        private List<AddOnSelection> _addOns;

        public BaseBeverage(int productId, string productName, decimal basePrice)
        {
            _productId = productId;
            _productName = productName;
            _basePrice = basePrice;
            _addOns = new List<AddOnSelection>();
        }

        public string GetDescription() => _productName;
        public decimal GetPrice() => _basePrice;
        public int GetProductId() => _productId;
        public int? GetSizeId() => _sizeId;
        public List<AddOnSelection> GetAddOns() => _addOns;

        public void SetSize(int? sizeId) => _sizeId = sizeId;
        public void AddAddOn(AddOnSelection addOn) => _addOns.Add(addOn);
    }
}

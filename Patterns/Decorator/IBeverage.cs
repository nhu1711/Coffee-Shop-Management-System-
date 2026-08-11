using CoffeeShopManagement.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Decorator
{
    public interface IBeverage
    {
        string GetDescription();
        decimal GetPrice();
        int GetProductId();
        int? GetSizeId();
        List<AddOnSelection> GetAddOns();
    }
}

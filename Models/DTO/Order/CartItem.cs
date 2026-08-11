using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Models.DTO
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public int? SizeId { get; set; }
        public string SizeName { get; set; }
        public decimal SizePriceAdjustment { get; set; }
        public List<AddOnSelection> AddOns { get; set; }
        public string Note { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
        public string DisplayAddOns => AddOns == null ? "" : string.Join(", ", AddOns.ConvertAll(a => $"{a.Name} x{a.Quantity}"));

        public CartItem()
        {
            AddOns = new List<AddOnSelection>();
        }
    }
}

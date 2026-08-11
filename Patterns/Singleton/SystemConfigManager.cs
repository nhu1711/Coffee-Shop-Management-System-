using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopManagement.Patterns.Singleton
{
    public sealed class SystemConfigManager
    {
        private static SystemConfigManager _instance;
        private static readonly object _lock = new object();

        public string ShopName { get; private set; } = "Coffee Shop Demo";
        public string Address { get; private set; } = "HCMC";
        public string Phone { get; private set; } = "0123456789";

        private SystemConfigManager() { }

        public static SystemConfigManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new SystemConfigManager();
                    return _instance;
                }
            }
        }

        public string GetHeader()
        {
            return $"{ShopName} - {Address} - {Phone}";
        }
    }
}

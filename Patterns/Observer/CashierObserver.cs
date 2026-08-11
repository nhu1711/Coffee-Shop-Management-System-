using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeeShopManagement.Patterns.Observer
{
    public class CashierObserver : IOrderObserver
    {
        private Form _cashierForm;
        private Action<OrderEvent> _onStatusChanged;

        public CashierObserver(Form cashierForm, Action<OrderEvent> onStatusChanged)
        {
            _cashierForm = cashierForm;
            _onStatusChanged = onStatusChanged;
        }

        public void Update(OrderEvent orderEvent)
        {
            // Chỉ xử lý khi form Cashier còn mở
            if (_cashierForm == null || _cashierForm.IsDisposed)
                return;

            // Cashier chỉ quan tâm đến OrderStatusChanged event
            if (orderEvent.EventType == OrderEventType.OrderStatusChanged)
            {
                if (_cashierForm.InvokeRequired)
                {
                    _cashierForm.Invoke(new Action(() => _onStatusChanged?.Invoke(orderEvent)));
                }
                else
                {
                    _onStatusChanged?.Invoke(orderEvent);
                }
            }
        }

        public string GetObserverName()
        {
            return "CashierObserver";
        }
    }
}

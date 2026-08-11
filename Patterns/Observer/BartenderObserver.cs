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
    public class BartenderObserver : IOrderObserver
    {
        private Form _bartenderForm;
        private Action<OrderEvent> _onOrderReceived;

        public BartenderObserver(Form bartenderForm, Action<OrderEvent> onOrderReceived)
        {
            _bartenderForm = bartenderForm;
            _onOrderReceived = onOrderReceived;
        }

        public void Update(OrderEvent orderEvent)
        {
            // Chỉ xử lý khi form Bartender còn mở
            if (_bartenderForm == null || _bartenderForm.IsDisposed)
                return;

            // Bartender chỉ quan tâm đến OrderCreated event
            if (orderEvent.EventType == OrderEventType.OrderCreated)
            {
                // Sử dụng Invoke để cập nhật UI trên đúng thread
                if (_bartenderForm.InvokeRequired)
                {
                    _bartenderForm.Invoke(new Action(() => _onOrderReceived?.Invoke(orderEvent)));
                }
                else
                {
                    _onOrderReceived?.Invoke(orderEvent);
                }
            }
        }

        public string GetObserverName()
        {
            return "BartenderObserver";
        }
    }
}

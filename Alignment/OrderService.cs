using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alignment
{
    public class OrderService
    {
        private readonly IPort_Interface _paymentProcessor;

        public OrderService(IPort_Interface paymentProcessor)
        {
            _paymentProcessor = paymentProcessor;
        }

        public void PlaceOrder(decimal amount)
        {
            _paymentProcessor.ProcessPayment(amount);
        }
    }
}

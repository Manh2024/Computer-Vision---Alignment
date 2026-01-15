using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alignment
{
    public class PayPalProcessor : IPort_Interface
    {
        public bool ProcessPayment(decimal amount)
        {
            Console.WriteLine("Processing " + amount.ToString() + " via PayPal");
            return true;
        }
    }
}

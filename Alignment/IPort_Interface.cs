using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alignment
{
    public interface IPort_Interface
    {
        bool ProcessPayment(decimal amount);
    }
}

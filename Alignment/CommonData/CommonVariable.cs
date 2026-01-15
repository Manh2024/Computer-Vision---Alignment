using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alignment
{
    public enum DeviceStatus
    {
        Unknow =0,
        Pending =1,
        Running =2,
        Completed =3,
        Cancelled =4
    }
    public struct PointStruct
    {
        public int X;
        public int Y;
    }
}

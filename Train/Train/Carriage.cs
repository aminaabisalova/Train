using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Train
{
    internal class Carriage
    {
        public string CarriageType { get; set; }
        public int SeatCount { get; set; }
        public int CarriageNumber { get; set; }
        public ServiceClass ServiceClass { get; set; }

        public Carriage(string carriageType, int seatCount, int carriageNumber, ServiceClass serviceClass)
        {
            CarriageType = carriageType;
            SeatCount = seatCount;
            CarriageNumber = carriageNumber;
            ServiceClass = serviceClass;
        }

        public void Upgrade()
        {
            CarriageNumber++;

            if (ServiceClass == ServiceClass.Platzkarte)
                ServiceClass = ServiceClass.Coupe;
            else if (ServiceClass == ServiceClass.Coupe)
                ServiceClass = ServiceClass.SV;
            else if (ServiceClass == ServiceClass.SV)
                ServiceClass = ServiceClass.Luxury;
        }
    }
}

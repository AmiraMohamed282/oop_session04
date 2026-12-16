using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace oop_session04
{
    internal static class DeliveryReport
    {
        
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        
        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment is Shipment s ? s.TypeName : shipment.GetType().Name;
            string cost = shipment.CalculateInsurance().ToString("F2", CultureInfo.InvariantCulture);
            Console.WriteLine($"{name} Insurance : {cost} EGP");
        }
    }
}

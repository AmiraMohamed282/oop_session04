using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public override string TypeName
        {
            get { return "Priority International Shipment"; }
        }

       
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report: {TrackingCode} -> {DestinationCountry}, Customs Fee = {CustomsFee} EGP (fast-track)");
        }
    }
}

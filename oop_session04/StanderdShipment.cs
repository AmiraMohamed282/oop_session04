using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class StanderdShipment :Shipment , ITrackable, IInsurable
    {
        public StanderdShipment(string trackingCode, string description, decimal weight,
                         decimal deliveryFee, DeliveryAddress destination)
     : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

       
        public override decimal EstimatedCost
        {
            get { return BaseCost; }
        }

        public override string TypeName
        {
            get { return "Standard Shipment"; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(TypeName);
            Console.WriteLine();
            PrintCommonFields();
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        // ITrackable
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        // IInsurable: 5% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}


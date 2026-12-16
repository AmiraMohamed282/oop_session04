using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{

    // sealed class 
    internal sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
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
            get { return "Completed Shipment"; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(TypeName);
            Console.WriteLine();
            PrintCommonFields();
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}

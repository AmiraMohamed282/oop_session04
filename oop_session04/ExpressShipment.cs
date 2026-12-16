using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                          decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
       : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get { return BaseCost + ExtraFee; }
        }

        public override string TypeName
        {
            get { return "Express Shipment"; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(TypeName);
            Console.WriteLine();
            PrintCommonFields();
            PrintLine("Extra Fee", $"{ExtraFee} EGP");
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        // ITrackable
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        // IInsurable: 8% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}

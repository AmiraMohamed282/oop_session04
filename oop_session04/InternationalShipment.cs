using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry = "Unknown";
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {

                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        private decimal customsFee;
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination,
                               string destinationCountry, decimal customsFee)
      : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

       
        public override decimal EstimatedCost
        {
            get { return BaseCost + CustomsFee; }
        }

        public override string TypeName
        {
            get { return "International Shipment"; }
        }

        protected override int LabelWidth
        {
            get { return 20; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(TypeName);
            Console.WriteLine();
            PrintCommonFields();
            PrintLine("Destination Country", DestinationCountry);
            PrintLine("Customs Fee", $"{CustomsFee} EGP");
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        // ITrackable
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        // IInsurable: 12% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        // virtual 
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode} -> {DestinationCountry}, Customs Fee = {CustomsFee} EGP");
        }
    }
}

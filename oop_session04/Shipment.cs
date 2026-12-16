using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal abstract class Shipment
    {
        //private fields:
        private string trackingCode = "UNKNOWN";
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        
        public DeliveryAddress Destination { get; set; }

        // abstract property
        public abstract decimal EstimatedCost { get; }

        // Common part of the calculation, available for the child classes: DeliveryFee + (Weight * 5)
        protected decimal BaseCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public virtual string TypeName
        {
            get { return "Shipment"; }
        }

        
        protected virtual int LabelWidth
        {
            get { return 14; }
        }

        //Q2
        // Constructor 1 (Constructor chaning)
        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {

        }

        // Constructor 2
        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        //Q3
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        
        // Version 1: updates the weight
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        // Version 2: updates the weight after adding the extra packing weight
        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        // abstract 
        public abstract void PrintShipment();

        
        protected void PrintCommonFields()
        {
            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Description", Description);
            PrintLine("Weight", $"{Weight} KG");
            PrintLine("Delivery Fee", $"{DeliveryFee} EGP");
        }

        protected void PrintLine(string label, object value)
        {
            Console.WriteLine($"{label.PadRight(LabelWidth)}: {value}");
        }
    }
}

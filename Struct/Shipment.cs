using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01.Struct
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get => trackingCode;
            private set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    trackingCode = value;
                }
            }
        }
        public string Description
        {
            get => description;
            set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    description = value;
                }
            }
        }
        public double Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get => deliveryFee;
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }
        public decimal EstimatedCost
        {
            get { return deliveryFee + (decimal)(weight * 5); }
        }

        public Shipment(string _trackingCode, string _description, double _weight, decimal _deliveryFee, DeliveryAddress _destination)
        {
            TrackingCode = "DEFAULT_CODE";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50m;


            TrackingCode = _trackingCode;
            Description = _description;
            Weight = _weight;
            DeliveryFee = _deliveryFee;
            Destination = _destination;
        }
        public Shipment(string _trackingCode) 
        {
            TrackingCode = "DEFAULT_CODE";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50m;
            TrackingCode = _trackingCode;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if(newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine("=== Shipment Details ===");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
            Console.WriteLine("========================");
        }
    }
}

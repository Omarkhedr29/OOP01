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
        private double deliveryFee;
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode { 
            get => trackingCode;
            private set
            {
                if(!String.IsNullOrEmpty(value)) {
                    trackingCode = value;
                }
            }
        }
        public string Description
        { 
            get => description;
            set
            {
                if(!String.IsNullOrEmpty(value)) {
                    description = value;
                }
            }
        }
        public double Weight
        { 
            get => weight;
            set
            {
                if(value > 0) {
                    weight = value;
                }
            }
        }
        public double DeliveryFee
        { 
            get => deliveryFee;
            private set
            {
                if(value > 0) {
                    deliveryFee = value;
                }
            }
        }
        public double EstimatedCost {
            get => deliveryFee * (weight * 5);
        }

        public Shipment(string _trackingCode, string _description, double _weight, double _deliveryFee, DeliveryAddress _destination)
        {
            TrackingCode = "DEFAULT_CODE";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;


            TrackingCode = _trackingCode;
            Description = _description;
            Weight = _weight;
            DeliveryFee = _deliveryFee;
            Destination = _destination;
        }
        public Shipment(string _trackingCode) : this( _trackingCode , "Unknown" , 1 , 50 , new DeliveryAddress()){}
    }
}

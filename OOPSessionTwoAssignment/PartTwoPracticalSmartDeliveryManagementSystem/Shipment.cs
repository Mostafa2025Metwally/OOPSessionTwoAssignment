using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionTwoAssignment.PartTwoPracticalSmartDeliveryManagementSystem
{
    internal class Shipment
    {
        public string TrackingCode
        {
            get
            {
                return TrackingCode;
            }
            private set { }
        }
        public string Description
        {
            get
            {
                return Description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    Description = value;
            }
        }
        public double Weight
        {
            get
            {
                return Weight;
            }

            set
            {
                if (value > 0)
                    Weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return DeliveryFee;
            }

            private set
            {
                if (value > 0)
                    DeliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }


        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }


        public Shipment(string trackingCode)
            : this(
                trackingCode,
                "Unknown",
                1,
                50,
                default)
        {
        }

        public Shipment(string trackingCode, string description, double weight,
                                                    decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be empty.", nameof(trackingCode));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.", nameof(description));

            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than zero.");

            if (deliveryFee <= 0)
                throw new ArgumentOutOfRangeException(nameof(deliveryFee), "Delivery fee must be greater than zero.");

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("--------------------------------");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionTwoAssignment.PartTwoPracticalSmartDeliveryManagementSystem
{
    internal class InternationalShipment : Shipment
    {
        public InternationalShipment (string TrackingCode, string Description, double Weight, decimal DeliveryFee,
            DeliveryAddress Destination, string country, decimal CustomsFee)
            : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.CustomsFee = CustomsFee;
        }
        string DestinationCountry
        {
            get;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("Destination country cannot be null or empty");
                DestinationCountry = value;
            }
        }
        decimal CustomsFee
        {
            get;
            set
            {
                if (CustomsFee < 0)
                    throw new ArgumentOutOfRangeException("Customs Fee must be greater than zero.");
                CustomsFee = value;
            }
        }

        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5) + CustomsFee;
            }
        }
    }
}

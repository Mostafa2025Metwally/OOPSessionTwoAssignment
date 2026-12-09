using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionTwoAssignment.PartTwoPracticalSmartDeliveryManagementSystem
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment (string TrackingCode, string Description, double Weight, decimal DeliveryFee,
            DeliveryAddress Destination, decimal ExtraFee)
            : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.ExtraFee = ExtraFee;
        }
        public decimal ExtraFee {  
            get;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee must be greater than zero");
                ExtraFee = value;
            } }

        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5) + ExtraFee;
            }
        }
    }
}

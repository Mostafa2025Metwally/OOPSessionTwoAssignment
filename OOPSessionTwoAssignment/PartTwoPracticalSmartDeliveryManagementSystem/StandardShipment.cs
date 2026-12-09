using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionTwoAssignment.PartTwoPracticalSmartDeliveryManagementSystem
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment (string TrackingCode, string Description, double Weight, decimal DeliveryFee, 
            DeliveryAddress Destination) 
            : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
        }
    }
}

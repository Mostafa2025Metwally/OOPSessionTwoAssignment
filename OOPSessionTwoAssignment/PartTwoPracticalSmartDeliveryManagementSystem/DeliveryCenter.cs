using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionTwoAssignment.PartTwoPracticalSmartDeliveryManagementSystem
{
    internal class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] _shipments;

        public DeliveryCenter()
        {
            _shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                return _shipments[index];

            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
                else
                    _shipments[index] = null;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in _shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }
                return null;
            }
            
        }


        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (string.IsNullOrEmpty(_shipments[i].TrackingCode))
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
        public bool RemoveShipment(string TrackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == TrackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("=====All Stored Shimpments=====");
            
            foreach (Shipment shipment in _shipments)
            {
                if (shipment != null)
                    shipment.PrintShipment();
            }
        }

    }
}

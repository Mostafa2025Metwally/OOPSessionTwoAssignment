using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSessionTwoAssignment.PartTwoPracticalSmartDeliveryManagementSystem
{
    internal class UserInfo
    {
        public string trackingCode;
        public string description;
        public double weight;
        public decimal deliveryFee;
        public string city;
        public string street;
        public int buildingNumber;
        public void AskTheUserForInfo()
        {

            Console.Write("Tracking Code: ");
            trackingCode = Console.ReadLine()!;

            Console.Write("Description: ");
            description = Console.ReadLine()!;

            Console.Write("Weight: ");
            weight = double.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            deliveryFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("City: ");
            city = Console.ReadLine()!;

            Console.Write("Street: ");
            street = Console.ReadLine()!;

            Console.Write("Building Number: ");
            buildingNumber = int.Parse(Console.ReadLine()!);
        }
    }
}

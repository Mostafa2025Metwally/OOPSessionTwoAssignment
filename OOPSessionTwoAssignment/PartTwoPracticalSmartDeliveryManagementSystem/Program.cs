using OOPSessionTwoAssignment.PartTwoPracticalSmartDeliveryManagementSystem;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOPSessionTwoAssignment.PartTwoSmartDeliveryManagementSystem
{
    internal class Program
    {
            
        static void Main(string[] args)
        {
            // 1. Create DeliveryCenter__________________________________________________
            DeliveryCenter center = new DeliveryCenter();

            // 2. Read the center name from the user. 
            Console.WriteLine("Enter center name: ");
            center.CenterName = Console.ReadLine()!;


            UserInfo userInfo = new UserInfo();

            // 3. Create one StandardShipment and read the shipment data from the user.

            Console.WriteLine("\n===== Standard Shipment =====");

            userInfo.AskTheUserForInfo();

            DeliveryAddress address1 =
                new DeliveryAddress(userInfo.city, userInfo.street, userInfo.buildingNumber);

            StandardShipment standard = new StandardShipment(
                userInfo.trackingCode,
                userInfo.description,
                userInfo.weight,
                userInfo.deliveryFee,
                address1
            );


            // 4.Create one ExpressShipment and read the shipment data from the user.. 
            Console.WriteLine("\n===== Express Shipment =====");

            userInfo.AskTheUserForInfo();

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine()!);

            DeliveryAddress address2 =
                new DeliveryAddress(userInfo.city, userInfo.street, userInfo.buildingNumber);

            ExpressShipment express = new ExpressShipment(
                userInfo.trackingCode,
                userInfo.description,
                userInfo.weight,
                userInfo.deliveryFee,
                address2,
                extraFee
            );


            // 5.Create one InternationalShipment and read the shipment data from the user.
            Console.WriteLine("\n===== International Shipment =====");

            userInfo.AskTheUserForInfo();
            Console.Write("Destination Country: ");
            string country = Console.ReadLine()!;

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine()!);

            DeliveryAddress address3 =
                new DeliveryAddress(userInfo.city, userInfo.street, userInfo.buildingNumber);

            InternationalShipment international = new InternationalShipment(
                userInfo.trackingCode,
                userInfo.description,
                userInfo.weight,
                userInfo    .deliveryFee,
                address3,
                country,
                customsFee);


            // 7. Add the shipments to the delivery center.
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            

            // 8. Print all shipments.
            center.PrintAllShipments();


            //9.Search for a shipment using the existing tracking code indexer.
            Console.WriteLine("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine()!;

            Shipment? found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine("Shipment Found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            //10.Remove one shipment using its tracking code.Console.Write("\nEnter Tracking Code to Remove: ");
            Console.WriteLine("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine()!;

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 11. Print the remaining shipments. 
            Console.WriteLine("\n========== REMAINING SHIPMENTS ==========");
            center.PrintAllShipments();

        }


    }
}


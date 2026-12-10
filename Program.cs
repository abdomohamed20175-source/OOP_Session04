using OOP_Session04;
using System;

namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 - Theoretical Questions


            // Q1 
            // a) its take copy from the reference of first object
            // b) no you canot create a new object from the reference of first object
            // c) Copying an object Changes to one object do not affect the other   Copying in reference take copy of address and point in same object
            //Q2 
            // a) its take Copy from object state with new object and new reference
            // b) deep copying is a creating a new object   including all the objects that are referenced by the original object
            // c)  the happen its take copy of the object state with new object and new reference
            // d) the happen in deep copying is a creating a new object including all the objects that are referenced by the original object
            // e) when you pass new object to constructor of another object and create new reference for the new object
            //Q3 
            // a) static field belongs to the class itself and call the method or prop use the class name without create object from the class
            // b) A static field belongs to the class itself  ,YES you can access static method in not static method
            // c) static constructor is used to initialize static members
            // d)we cannot create an object from a static class because it cannot be instantiated.
            // Q4
            // a)  method that adds functionality to an existing type without modifying its original code.
            // b) this
            // c) inside static class 
            // d)No, it can only access public members 
            //Q5
            // a) class that is split into multiple parts across different files
            // b) To organize code and make it easier to maintain and Workteam collaboration
            // c) method declared in one part of a partial class and implemented in another part
            // d) optional partial method



            #endregion

            #region Part 02 - Practical


            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Creating Shipments...");

            Shipment[] shipments = {

                new StandardShipment("SH001","Laptop",3,80,new DeliveryAddress("Alexandria", "Street 1", 10)),
                new ExpressShipment("SH002","Phone",1,100,new DeliveryAddress("Cairo", "Street 2", 20),30),
                new InternationalShipment("SH003","Tablet",2,150,new DeliveryAddress("Germany", "Street 3", 30), "Germany", 100)
            };



            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();


            }

            Console.WriteLine("=================================================");
            Console.WriteLine("Tracking Status:");

            foreach (Shipment shipment in shipments)
            {
                shipment.TrackingStatus();
                Console.WriteLine();
            }

            Console.WriteLine("=================================================");

            foreach (Shipment shipment in shipments)
            {
                if (shipment is IInsurable insurableShipment)
                {
                    Console.WriteLine($"{shipment}   Insurance : {insurableShipment.CalculateInsurance()} EGP");
                }

                Console.WriteLine();
            }

            Console.WriteLine("Total Shipments: " + Shipment.GetTotalShipmentsCreated());

            Console.WriteLine("=================================================");
            Console.WriteLine("Object Copying");

            Shipment original = shipments[0];

            Shipment shipment2 = original;

            Console.WriteLine($"Original Shipment :   {original.TrackingCode}");
            Console.WriteLine($"Assigned Shipment :   {shipment2.TrackingCode}");
            Console.WriteLine("Same Object : " + ReferenceEquals(original, shipment2));

            Shipment copiedShipment = original.CopyShipment();

            Console.WriteLine($"Copied Shipment :   {copiedShipment.TrackingCode}");
            Console.WriteLine("Same Object : " + ReferenceEquals(original, copiedShipment));

            Console.WriteLine("=================================================");
            Console.WriteLine("Shallow Copy");

            Shipment shallowCopy = original.ShallowCopy();

            Console.WriteLine($"Original Address :   {original.Destination.City}");
            Console.WriteLine($"Copied Address   :   {shallowCopy.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");

            shallowCopy.Destination.City = "Giza";

            Console.WriteLine($"Original Address :   {original.Destination.City}");
            Console.WriteLine($"Copied Address   :   {shallowCopy.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");

            shallowCopy.Destination.City = "Giza";

            Console.WriteLine($"Original Address :   {original.Destination.City}");
            Console.WriteLine($"Copied Address   :   {shallowCopy.Destination.City}");

            Console.WriteLine("Same DeliveryAddress Object : " +
                ReferenceEquals(original.Destination, shallowCopy.Destination));

            Console.WriteLine("=================================================");
            Console.WriteLine("Deep Copy");

            original.Destination.City = "Cairo";

            Shipment deepCopy = original.DeepCopy();

            Console.WriteLine($"Original Address :   {original.Destination.City}");
            Console.WriteLine($"Copied Address   :   {deepCopy.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");

            deepCopy.Destination.City = "Giza";

            Console.WriteLine($"Original Address :   {original.Destination.City}");
            Console.WriteLine($"Copied Address   :   {deepCopy.Destination.City}");

            Console.WriteLine("Same DeliveryAddress Object : " +
                ReferenceEquals(original.Destination, deepCopy.Destination));

            Console.WriteLine("=================================================");
            Console.WriteLine("Extension Methods");

         
       

            Console.WriteLine("=================================================");
            Console.WriteLine("Static Utilities");

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());

            Console.WriteLine("=================================================");
            Console.WriteLine("Partial Method");


            Console.WriteLine("=================================================");
            Console.WriteLine("Assignment Completed");

            DeliveryUtilities.PrintSeparator();




            Shipment[] shipments1 = { 
                
                new StandardShipment("SH001","Laptop",3,80,new DeliveryAddress("Alexandria", "Street 1", 10)),
                new ExpressShipment("SH002","Phone",1,100,new DeliveryAddress("Cairo", "Street 2", 20),30),
                new InternationalShipment("SH003","Tablet",2,150,new DeliveryAddress("Germany", "Street 3", 30), "Germany", 100)
            };
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                
            
                Console.WriteLine("-------------------------------------------------");
            }
            Console.WriteLine("=================================================");
            Console.WriteLine("Tracking Status:");
            foreach (Shipment shipment in shipments)
            {
                shipment.TrackingStatus();
                Console.WriteLine(  );
            }
            Console.WriteLine("=================================================");
            foreach (Shipment shipment in shipments)
            {
                if (shipment is IInsurable insurableShipment)
                {
                    Console.WriteLine($"{shipment}   Insurance : {insurableShipment.CalculateInsurance()} EGP");
                }
                Console.WriteLine();
            }
            Console.WriteLine($"Total Shipments: {Shipment.GetTotalShipmentsCreated()}");
            #endregion
        }
    }
}

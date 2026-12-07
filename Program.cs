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
            // a) Abstraction is the process of hiding unnecessary implementation details to end user
            // b)  reduce redundancy and increase reusability of code
            //Q2
            // a) abstract class can have both abstract and concrete methods,  interface can only have abstract methods.
            // b)  we use interfaces when we donot need a concrete methods
            // c)  a class Cannot inherit from multiple  abstractclasses, but it can implement multiple interfaces.


            #endregion

            #region Part 02 - Practical

            Shipment[] shipments = { 
                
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

            #endregion
        }
    }
}

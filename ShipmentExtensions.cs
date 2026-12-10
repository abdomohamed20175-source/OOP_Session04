using OOP_Session02;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal static  class ShipmentExtensions
    {
     
            public static string GetSummary(this Shipment shipment)
            {
            return $"Tracking Code: {shipment.TrackingCode}, Description: {shipment.Description}, Weight: {shipment.Weight},Cost: {shipment.EstimatedCost} ";
                      
            }

            public static bool IsDelivered(this Shipment shipment)
            {
              return shipment is CompletedShipment;
        } 
        }
    }



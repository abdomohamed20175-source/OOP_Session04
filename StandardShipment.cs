using OOP_Session04;
using System;

namespace OOP_Session02
{
    internal class StandardShipment : Shipment, IInsurable, ITrackable
    {
        
        public StandardShipment(string trackingCode, string description, decimal weight,int deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost { get { return DeliveryFee + (int)(Weight * 5); } }

        public decimal CalculateInsurance()
        {
            return 0.05m*EstimatedCost;
        }

        public string GetTrackingStatus()
        {
            return $"Tracking Code: {TrackingCode}";
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }   
        public override void TrackingStatus()
        {
            Console.WriteLine($"Shipment: {TrackingCode}  is Ready ");
        }
        public override string ToString()
        {
            return "Standard  Shipment";
        }
    }
}

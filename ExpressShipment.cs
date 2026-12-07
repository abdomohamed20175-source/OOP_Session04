using OOP_Session04;
using System;

namespace OOP_Session02
{
    internal class ExpressShipment : Shipment, IInsurable, ITrackable
    {

      
        public decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");

                extraFee = value;
            }
        }
        public decimal CalculateInsurance()
        {
            return 0.08m * EstimatedCost;
        }
        public ExpressShipment(string trackingCode, string description, decimal weight,int deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (int)(Weight * 5) + (int)ExtraFee; }
        }

        public string GetTrackingStatus()
        {
            return $"Tracking Code: {TrackingCode}";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        public override void TrackingStatus()
        {
            Console.WriteLine($"Shipment: {TrackingCode}  is  Out for Delivery");
        }
        public override string ToString()
        {
            return "Express  Shipment";
        }
    }
}

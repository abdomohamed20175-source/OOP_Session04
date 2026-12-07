using OOP_Session04;
using System;

namespace OOP_Session02
{
    internal class InternationalShipment : Shipment, IInsurable, ITrackable

    {
        public string destinationCountry;
        public int customsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, int deliveryFee, DeliveryAddress destination, string destinationCountry, int customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public decimal CalculateInsurance()
        {
            return 0.08m * EstimatedCost;
        }
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be empty");

                destinationCountry = value;
            }
        }

        public int CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");

                customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (int)(Weight * 5) + CustomsFee; }
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode} - {DestinationCountry}");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Tracking Code: {TrackingCode}";
        }
        public override void TrackingStatus()
        {
            Console.WriteLine($"Shipment: {TrackingCode}  has been Delivered");
        }
        public override string ToString()
        {
            return "International  Shipment";
        }
    }
}

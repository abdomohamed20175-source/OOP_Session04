namespace OOP_Session02
{
   
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,int deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost { get { return DeliveryFee + (int)(Weight * 5); } }

        public override void PrintShipment()
        {
            Console.WriteLine("\nCompleted Shipment");
         
        }
        public override void TrackingStatus()
        {
            Console.WriteLine($"Shipment: {TrackingCode}  has been Completed");
        }
    }
}

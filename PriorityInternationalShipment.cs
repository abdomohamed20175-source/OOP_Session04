namespace OOP_Session02
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description,decimal weight, int deliveryFee, DeliveryAddress destination,string destinationCountry, int customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,
                destinationCountry, customsFee)
        {
        }

       
        public sealed override void GenerateCustomsReport()
        {
            System.Console.WriteLine(
                $"Priority Customs Report for {TrackingCode} - {DestinationCountry}");
        }
    }
}

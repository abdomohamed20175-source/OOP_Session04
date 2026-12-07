using System;

namespace OOP_Session02
{
    internal abstract class Shipment
    {
        public string trackingCode;
        public string description;
        public decimal weight;
        public int deliveryFee;
       public abstract decimal EstimatedCost { get; }

        public DeliveryAddress Destination { get; set; }

        public Shipment(string trackingCode, string description, decimal weight,int deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, default)
        {
        }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");

                trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");

                description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");

                weight = value;
            }
        }

        public int DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");

                deliveryFee = value;
            }
        }

        
        

       
        public int UpdateDeliveryFee(decimal newFee)
        {
            if (newFee <= 0)
                throw new ArgumentException("New delivery fee must be greater than zero.");

            DeliveryFee = DeliveryFee + (int)newFee;
            return DeliveryFee;
        }

       
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

 
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (extraPackingWeight < 0)
                throw new ArgumentException("Packing weight cannot be negative.");

            Weight = newWeight + extraPackingWeight;
        }

        public abstract void PrintShipment();
        public abstract void TrackingStatus();

    }
}

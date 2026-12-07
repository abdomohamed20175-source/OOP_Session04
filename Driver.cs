using System;

namespace OOP_Session02
{
    internal class Driver
    {
        private string driverId;
        private string fullName;
        private string phoneNumber;

        public Driver(string driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        public string DriverId
        {
            get { return driverId; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Driver ID cannot be empty.");

                driverId = value;
            }
        }

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Driver name cannot be empty.");

                fullName = value;
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone number cannot be empty.");

                phoneNumber = value;
            }
        }
    }
}

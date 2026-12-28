using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public struct DeliveryAddress
    {
        private string? city;
        public string? City
        {
            get
            {
                return city;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    city = value;
                }
           
            }
        }

        private string? street;
        public string? Street
        {
            get
            {
                return street;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    street = value;
                }
               
            }
        }
        private int buildingNumber;
        public int BuildingNumber
        {
            get { return buildingNumber; }
            private set
            {
                if (value > 0)
                    buildingNumber = value;
            }

        }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public override string ToString() => $"{Street}, {City} , {buildingNumber}";
        
    }
}

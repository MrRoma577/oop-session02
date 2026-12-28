using System;
using System.Collections.Generic;
using System.Text;


namespace Gnet_oop2
{
    public class Shipment
    {
        private string? _trackingCode;
        public string? TrackingCode
        {
            get
            {
                return _trackingCode;
            }
            // read-only property, so no setter is provided for external modification
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
               
            }
        }
        private string? _description;
        public string? Description
        {
            get
            {
                return _description;
            }
            // read-write property //
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
               
            }
        }
        private double weight;
        public double Weight
        {
            get
            {
                return weight;
            }
            // read-write property with validation //
            set
            {
                weight = value;
            }
        }
        private double deliveryFee;
        public double DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            

            }
        }

        private DeliveryAddress _destination;
        public DeliveryAddress Destination
        {
            get => _destination;
            set
            {
                _destination = value;
            }


        }
        // ----------------------------- //
        // ------ constructors --------- //
        // ----------------------------- //

        public Shipment() : this("UnKnown") {
        }
        public Shipment(string _trackingCode) : this(_trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {


        }

        public Shipment(string _trackingCode, string _description, double weight, double deliveryFee, DeliveryAddress _destination)
        {
            TrackingCode = _trackingCode;
            Description = _description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = _destination;
        }


        public virtual double EstimatedFee => ((double)deliveryFee + (weight * 5));
        // ------------------- //
        // ----- Methods ----- //
        // ------------------- //
        public void UpdateDeliveryFee(double newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
                Console.WriteLine($"Delivery fee updated to: {DeliveryFee}");
            }
            else
            {
                throw new ArgumentException("Delivery fee cannot be negative or zero.");
            }
        }

        // update the weight as first one //
        public void updateWeight(double newWeight) {
            Weight = newWeight;
        }

        // update the weight as second time //
        public void updateWeight(double newWeight , double extraPackagesWeight)
        {
            Weight = newWeight + extraPackagesWeight;
        }

        public virtual void PrintShipmentDetails()
        {
            Console.WriteLine("=====================================================================================");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
            Console.WriteLine($"Estimated Fee: ${EstimatedFee}");
            Console.WriteLine($"Destination: {Destination.City}, {Destination.Street}, Building Number: {Destination.BuildingNumber}");
            Console.WriteLine("=====================================================================================");
        }


    }
}

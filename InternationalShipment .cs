using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public class InternationalShipment : Shipment
    {
        private string? _destinationCountry;
        public string? DestinationCountry
        {
            get
            {
                return _destinationCountry;
            }
           
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }
        private double customsFee;
        // property specific to InternationalShipment class
        public double CustomsFee
        {
            get => customsFee;
            private set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }
        // the overridden EstimatedFee property calculates the estimated fee for an international shipment,
        // which includes the base delivery fee, a weight-based fee,
        // and an additional customs fee
        public override double EstimatedFee => (DeliveryFee + (Weight * 5) + CustomsFee);
        // this is constructor chaining, which calls the base class constructor with the provided parameters
        public InternationalShipment(
            string _trackingCode,
            string _description,
            double weight,
            double deliveryFee,
            DeliveryAddress _destination,
            double customsFee,
            string? Country)
            : base(_trackingCode, _description, weight, deliveryFee, _destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = Country;
        }

        public override void PrintShipmentDetails()
        {
            Console.WriteLine("[+] ---- International Shipment ---- [+]");
            Console.WriteLine($"[+] CustomFee: {CustomsFee} -> Destination Country: {DestinationCountry}");
            base.PrintShipmentDetails();
        }

        public virtual string GeneralCustomReport() => $"[+] Custom Report:[{TrackingCode}] -> {DestinationCountry} ,Fee:[{CustomsFee}] EGP";
    }
    
}

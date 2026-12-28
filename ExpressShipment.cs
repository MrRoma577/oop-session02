using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public class ExpressShipment : Shipment
    {
        private double extraFee;
        // property specific to ExpressShipment class
        public double ExtraFee {
            get => extraFee;
            private set {
                if (value >= 0) {
                    extraFee = value;
                }    
            } 
        }
     
        
        // this is constructor chaining, which calls the base class constructor with the provided parameters
        public ExpressShipment(
            string _trackingCode,
            string _description,
            double weight,
            double deliveryFee,
            DeliveryAddress _destination,
            double extraFee)
            : base(_trackingCode, _description, weight, deliveryFee, _destination)
        {
                        ExtraFee = extraFee;
        }
        // the overridden EstimatedFee property calculates the estimated fee for an express shipment,
        // which includes the base delivery fee, a weight-based fee,
        // and an additional express fee
        public override double EstimatedFee => (DeliveryFee + (Weight * 5) + ExtraFee);


        public override void PrintShipmentDetails()
        {
            Console.WriteLine("[+] ---- Express shipment ---- [+]");
            Console.WriteLine($"[+] ExtraFee :{ExtraFee} EGP.");
            base.PrintShipmentDetails();
        }

        

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public class StandardShipment : Shipment
    {
        // this is constructor chaining, which calls the base class constructor with the provided parameters
        public StandardShipment(string _trackingCode, string _description, double weight, double deliveryFee, DeliveryAddress _destination)
            : base(_trackingCode, _description,(double) weight, (double)deliveryFee, _destination)
        {
        }

        // overriden method of printShipmentDetails //
        public override void PrintShipmentDetails()
        {
            Console.WriteLine("[+] ---- shipment standard ---- [+]");
            base.PrintShipmentDetails();
        }


       

    }
}

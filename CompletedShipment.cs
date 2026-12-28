using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode,string description,double weight,double deliveryFee, DeliveryAddress address ) 
            : base(trackingCode,description,weight,deliveryFee,address) {
          
        }

        public sealed override void PrintShipmentDetails()
        {
            Console.WriteLine("[#] Sealed Class (completed shipment) [#]");
            base.PrintShipmentDetails();
        }
    }
}

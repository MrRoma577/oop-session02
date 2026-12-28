using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public static class DeliveryHelper
    {
        public static void printShipments(Shipment ship) {
            if (ship == null) {
                return;
            }
            ship.PrintShipmentDetails();
            Console.WriteLine($"{ship.GetType().Name.Replace("Shipment", "")} Shipment Printed Successfully.");
        }
    }
}

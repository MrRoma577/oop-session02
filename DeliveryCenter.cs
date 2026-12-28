using System;
using System.Collections.Generic;
using System.Text;


namespace Gnet_oop2
{
    public class DeliveryCenter
    {
        // ------------------------------------------------------ //
        // -------------------- Fields -------------------------- //
        // ------------------------------------------------------ //
        public string? _centerName;


        public int count;
        private Shipment[] _shipments = new Shipment[100];

        public Driver Driver { get; set; }
        // --------------------------------- //
        // ------ enums -------------------- //
        // --------------------------------- //
      

        // ------------------------------------------------------ //
        // -------------------- Indexers ----------------------- //
        // ------------------------------------------------------ //
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                {
                    return null;
                }
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _shipments.Length)
                {
                    return;
                }
                _shipments[index] = value;
            }
        }
        
        public Shipment? this[string _trackingNumber]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_trackingNumber))
                {
                    return null;
                }
                foreach (var shipment in _shipments)
                {
                    if (shipment != null && shipment.TrackingCode == _trackingNumber)
                    {
                        return shipment;

                    }
                }
                return null;
            }

        }

        public List<Shipment> this[shipmentType _type] {
            get {
                var list = new List<Shipment>();
                for (int i = 0; i < _shipments.Length;i++) {
                    var s = _shipments[i];
                    if (s == null) continue;
                    if (_type == shipmentType.Standard && s is StandardShipment) list.Add(s);
                    if (_type == shipmentType.Express && s is ExpressShipment) list.Add(s);
                    if (_type == shipmentType.International && s is InternationalShipment) list.Add(s);
                    }
                return list;
            }
        }
        
        // ------------------------------------------------------ //
        // -------------------- Methods ------------------------- //
        // ------------------------------------------------------ //
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null) {
                return false;
            }
            for (int i = 0; i < _shipments.Length; i++) {

                if (_shipments[i] == null) {
                    _shipments[i] = shipment;
                    return true;
                }

            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"Shipments in Delivery Center '{_centerName}':");

            if (Driver != null)
            {
                Console.WriteLine($"[+] Driver: {Driver.FullName}");
            }
            foreach (var shipment in _shipments)
            {
                if (shipment == null) {
                    continue;
                }
                shipment.PrintShipmentDetails();

            }
        }
    }
}

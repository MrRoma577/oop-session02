using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public sealed class PriorityInternationalShipment : InternationalShipment 
    {

        public PriorityInternationalShipment(string _trackingCode , string _description , double _weight,
            double _deliveryFee,DeliveryAddress _address, double _customFee,string _destinationCountry) 
            : base(_trackingCode,_description,_weight,_deliveryFee,_address,_customFee,_destinationCountry)
        
        {
            
        // -----------------------------//
        }

        public sealed override string GeneralCustomReport()
        {
            return $"[***] PRIORITY CUSTOM REPORTS [***]\n[**] {TrackingCode}:->{DestinationCountry} [**]" + 
                $"[*] customFee: {CustomsFee} EGP (expedited clearance) [*]";
        }



    }
}

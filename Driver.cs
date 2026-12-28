using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public class Driver
    {
        // ------------------------------------------ //
        // -------------- props --------------------- //
        // ------------------------------------------ //
        public string? DriverID { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        // ------------------------------------------ //
        // ------------ constructors ---------------- //
        // ------------------------------------------ //
        public Driver(string driverID,string fullName,string phoneNumber) {
            DriverID = driverID;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}

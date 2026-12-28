using System;
using System.Collections.Generic;
using System.Text;

namespace Gnet_oop2
{
    public class shipmentType
    {
        public string? Name { get; }
        private shipmentType(string name) => Name = name;
        public static shipmentType Standard = new("standard");
        public static shipmentType Express = new("express");
        public static shipmentType International = new("international");

        public override string ToString()
        {
            return Name;
        }

    }
}

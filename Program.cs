


namespace Gnet_oop2
{
    public class Program
    {
        static void Main(string[] args)
        {
            // ------------------------------ //
            // ------------------------------ //
            #region part-1
            // Theoretical Questions //
            // 1) What is the difference between a class and an struct?
            // Answer: A class is a reference type, while a struct is a value type.
            // Classes support inheritance and polymorphism, while structs do not.
            // Structs are typically used for small data structures that do not require inheritance or reference semantics.
            // 2) Why are classes more suitable than structs for large applications?
            // Answer: Classes are more suitable for large applications because they support inheritance and polymorphism,
            // allowing for more flexible and maintainable code structures.
            // Structs, being value types, are limited in their ability to support these features and are better suited for simple data containers.
            #endregion
            // ------------------------------ //
            #region part-1[Q-2]
            // public class Shipment{
            //     public string TrackingCode { get; set; }
            // }
            // public class ExpressShipment : Shipment{
            //     public decimal ExtraFee { get; set; }
            // }
            // a) Which class is the parent class?
            // - parent class is Shipment
            // b) Which class is the child class? 
            // - child class is ExpressShipment
            // c) What members are inherited by ExpressShipment? 
            // - TrackingCode
            // d) Why is inheritance better than duplicating the same code in multiple classes? 
            // - It promotes code reuse and maintainability.
            #endregion
            // ------------------------------ //
            #region part-2
            // --- Smart Delivery Management System --- //
            // -- User Story -- //
            // In Assignment 01, you built a simple Smart Delivery Management System using structs.
            // Now that you have learned Classes, Inheritance, Constructor Chaining, Access Modifiers,
            // and Class Relationships, you will refactor your project to support multiple shipment types while
            // keeping the existing functionality.
            #endregion
            // ------------------------------ //
            Driver driver = GetDriverInfo();
       
            int shipLength = 3;
            int count = 0;
            shipmentType inputType;
            DeliveryCenter center = new DeliveryCenter();
            center.Driver = driver;
            Console.WriteLine(" -------------------------------------------");
            Console.WriteLine("|Welcome to Smart Delivery Management System|");
            Console.WriteLine(" -------------------------------------------");
            Console.Write("[?] Please enter the delivery center name: ");
            center._centerName = Console.ReadLine();
            Shipment[] shipmentArray = new Shipment[shipLength];
            
            do
            {
                Console.Write("[+] Select shipment type: ");
                inputType = Parse(Console.ReadLine() ?? "");
                if (inputType == shipmentType.Standard)
                {
                    shipmentArray[count] = ReadStandardShipment();
                }
                else if (inputType == shipmentType.Express)
                {
                    shipmentArray[count] = ReadExpressShipment();
                }

                else if (inputType == shipmentType.International)
                {
                    shipmentArray[count] = ReadInternationalShipment();
                }
                else {
                    Console.WriteLine("[!] Invalid shipment type. Defaulting to standard shipment.");
                    shipmentArray[count] = ReadStandardShipment();
                }
                Console.WriteLine("==========================================================");
                center[count] = shipmentArray[count];
                count++;
            } while (count < shipLength);
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("--------Shipments added successfully---------");
            Console.WriteLine("---------------------------------------------");
            Console.Write("[+] Do you want display all types or specific type ? [A -> all] [S -> speific] [N -> No]::");
            string? display = Console.ReadLine() ?? "";
            switch (display) {
                case "A":
                    DisplayTypeShipmentAll(center,count);
                    break;
                case "S":
                    Console.Write("[@] choose your type ? ");
                    inputType = Parse(Console.ReadLine() ?? "");
                    DisplayTypeShipment(center,inputType);
                    break;
                case "N":
                    Console.WriteLine("[#] as you like!");
                    break;
                default:
                    break;

            }

            for (int j = 0;j < shipLength;j++) {
                // remove if you want //
                Console.WriteLine("==================================================================");
                Console.Write("[?] if you want to remove a shipment, Enter the trackingCode of it ? ");
                string? tracking2Code = Console.ReadLine() ?? "";
                bool remove = center.RemoveShipment(tracking2Code);
                if (remove) {
                    Console.WriteLine("[+] The Remaining shipments :: ");
                    DisplayTypeShipmentAll(center, count);
                }
            }

            for (int i = 0; i < shipLength; i++)
            {

                // adding shipment if you want //
                Console.WriteLine("===================================================================");
                Console.Write("[?] if you want to add a shipment, Enter the type you want to add ? ");
                shipmentType Type = Parse(Console.ReadLine() ?? "");
                Shipment newShip;
                shipmentType[] collection = new shipmentType[3];
                collection = [
                shipmentType.Standard,
                shipmentType.Express,
                shipmentType.International
                ];
                foreach (var shipType in collection)
                {
                    if (Type == shipType)
                    {
                        count++;
                        if (Type == Parse("standard"))
                        {
                            newShip = ReadStandardShipment();
                        }
                        else if (Type == Parse("express"))
                        {
                            newShip = ReadExpressShipment();
                        }
                        else if (Type == Parse("international"))
                        {
                            newShip = ReadInternationalShipment();
                        }
                        else
                        {
                            newShip = ReadStandardShipment();
                        }
                        center.AddShipment(newShip);
                        Console.WriteLine("[+]--- new shipments as all ---[+]");
                        DisplayTypeShipmentAll(center, count);
                    }
                    else
                    {
                        continue;
                    }

                }
            }
               

            // search shipment by tracking code //
            for (int i = 0; i < count; i++)
            {
                Console.Write("Enter tracking code to search: ");
                string? trackingCode = Console.ReadLine();
                Shipment? found = center[trackingCode ?? ""];
                if (found == null)
                {
                    Console.WriteLine("[+] Shipment not found!");
                }
                else
                {
                    Console.WriteLine("[+] Shipment found.");
                    Console.WriteLine($"[+] Tracking Code: {found.TrackingCode}, Description: {found.Description}");
                }
            }
            Console.WriteLine("=====-------------------------==============================--------");
            Console.WriteLine($"[+] ------------- finally  all shipments -------------- [+]");
            center.PrintAllShipments();
            Console.WriteLine("=====-------------------------==============================--------");
            StandardShipment standard = ReadStandardShipment();
            Console.WriteLine("[+] updating Weight .... [+]");
            Console.WriteLine($"[+] Orignal Weight: {standard.Weight} KG.");
            // version-1 update //
            Console.Write("[?] Enter the weight ? to update ? ");
            bool weight = double.TryParse(Console.ReadLine(), out double w);
            if (weight)
            {
                standard.updateWeight(w);
                Console.WriteLine($"[+] Updated Weight: {standard.Weight} KG.");
            }
            else {
                throw new ArgumentException("[!] opps, break the program cause you are not desire to continue ;(");
            }
            // version-2 update //
            Console.Write("[?] Enter the weight ? to update ? ");
            bool newWeight = double.TryParse(Console.ReadLine(), out double nw);
            Console.Write("[?] Enter the extra-weight ? to update ? ");
            bool extra = double.TryParse(Console.ReadLine(), out double ex);
            if (newWeight && extra)
            {
                standard.updateWeight(w,ex);
                Console.WriteLine($"[+] Updated Weight after packing : {standard.Weight} KG.");
            }
            else
            {
                throw new ArgumentException("[!] opps, break the program cause you are not desire to continue ;(");
            }
            DeliveryAddress addr = new DeliveryAddress("Egypt","Cairo 12 Nile St",36);
            PriorityInternationalShipment priority = new PriorityInternationalShipment("P001","medical kit",5,150,addr,13,"Germiny");
            Console.WriteLine("[+] Sealed Method demonstration: [+]");
            Console.WriteLine(priority.GeneralCustomReport());
            Console.WriteLine($"Aggregation check — driver still alive: {driver.FullName} ({driver.PhoneNumber})");
        }


        // search by using type //
        public static void DisplayTypeShipment(DeliveryCenter center, shipmentType _type)
        {
            var list = center[_type];
            if (list == null || !list.Any())
            {
                Console.WriteLine($"[!] No {_type} shipments found.");
                return;
            }
            foreach (var s in list) s.PrintShipmentDetails();
        }
            
         
        public static void DisplayTypeShipmentAll(DeliveryCenter center,int count) {
            for (int i = 0;i < count; i++){
                if (center[i] == null)
                    continue;
                center[i].PrintShipmentDetails();
            }
        }
        

        // Read data from user as standard shipment //
        public static StandardShipment ReadStandardShipment()
        {
            Console.Write("[+] Tracking Code: ");
            string? trackingCode = Console.ReadLine() ?? "";
            Console.Write("[+] Description: ");
            string? description = Console.ReadLine() ?? "";
            Console.Write("[+] Weight: ");
            decimal weight = decimal.TryParse(Console.ReadLine(), out decimal w) ? w : 0;
            Console.Write("[+] Delivery Fee: ");
            decimal deliveryFee = decimal.TryParse(Console.ReadLine(), out decimal df) ? df : 0;
            Console.Write("[+] City: ");
            string? city = Console.ReadLine() ?? "";
            Console.Write("[+] street: ");
            string? street = Console.ReadLine() ?? "";
            Console.Write("[+] Building Number: ");
            int buildingNumber = int.TryParse(Console.ReadLine(), out int bn) ? bn : 0;
            DeliveryAddress addr2know = new DeliveryAddress(city, street, buildingNumber);
            return (new StandardShipment(trackingCode, description,(double) weight,(double)deliveryFee, addr2know));
        }
        // Read express shipment data //
        public static ExpressShipment ReadExpressShipment() {
            Console.Write("[+] Tracking Code: ");
            string? trackingCode = Console.ReadLine() ?? "";
            Console.Write("[+] Description: ");
            string? description = Console.ReadLine() ?? "";
            Console.Write("[+] Weight: ");
            double weight = double.TryParse(Console.ReadLine(), out double w) ? w : 0;
            Console.Write("[+] Delivery Fee: ");
            double deliveryFee = double.TryParse(Console.ReadLine() , out double df) ? df : 0;
            Console.Write("[+] City: ");
            string? city = Console.ReadLine() ?? "";
            Console.Write("[+] Street: ");
            string? street = Console.ReadLine() ?? "";
            Console.Write("[+] Building Number: ");
            int buildingNumber = int.TryParse(Console.ReadLine(), out int bn) ? bn : 0;
            DeliveryAddress addr2know = new DeliveryAddress(city,street,buildingNumber);
            Console.Write("[#] ExtraFee: ");
            double extraFee = double.TryParse(Console.ReadLine(),out double ef) ? ef : 0;
            return new ExpressShipment(trackingCode,description,weight,deliveryFee,addr2know,extraFee);
        
        }
        // Read international shipment data //
        public static InternationalShipment ReadInternationalShipment() {
            Console.Write("[+] Tracking Code: ");
            string? trackingCode = Console.ReadLine() ?? "";
            Console.Write("[+] Description: ");
            string? description = Console.ReadLine() ?? "";
            Console.Write("[+] Weight: ");
            decimal weight = decimal.TryParse(Console.ReadLine(), out decimal w) ? w : 0;
            Console.Write("[+] Delivery Fee: ");
            decimal deliveryFee = decimal.TryParse(Console.ReadLine(), out decimal df) ? df : 0;
            Console.Write("[+] City: ");
            string? city = Console.ReadLine() ?? "";
            Console.Write("[+] Street: ");
            string? street = Console.ReadLine() ?? "";
            Console.Write("[+] Building Number: ");
            int buildingNumber = int.TryParse(Console.ReadLine(), out int bn) ? bn : 0;
            DeliveryAddress addr2know = new DeliveryAddress(city, street, buildingNumber);
            Console.Write("[+] CustomFee: ");
            decimal customFee = decimal.TryParse(Console.ReadLine(), out decimal cf) ? cf : 0;
            return new InternationalShipment(trackingCode,description,(double)weight,(double)deliveryFee,addr2know,(double)customFee,city);
        }

        // helper functions //
        public static shipmentType Parse(string? value) => value?.Trim().ToLower() switch
        {
            "standard" => shipmentType.Standard,
            "express" => shipmentType.Express,
            "international" => shipmentType.International,
            _ => shipmentType.Standard
        };

        public static Driver GetDriverInfo() {
            Console.Write("[?] Enter name of Driver you prefer ? ");
            string? nameDriver = Console.ReadLine() ?? "ahmed mohmed";
            Console.Write("[?] Enter driver ID to recognize him ? ");
            string? DriverID = Console.ReadLine() ?? "";
            Console.Write("[?] Enter his phone-number ? ");
            string? phone = Console.ReadLine() ?? "";
            return new Driver(DriverID,nameDriver,phone);
        }
    }
}

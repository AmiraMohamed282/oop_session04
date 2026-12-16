namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            //Q1
            /*(a)
             * Abstraction means hiding the implementation details and showing only the essential features of an object.
             * It focuses on WHAT an object does, not HOW it does it.
             *
             *
             * (b)
             * It is one of the four pillars of OOP because it:
             * - reduces complexity.
             * - lets the code depend on contracts (abstract classes / interfaces) instead of concrete classes.
             * - makes the code easier to extend and change .
             * - is the base of polymorphism and loose coupling.
             */

            //Q2
            /*(a)
             * Abstract Class:
             * - Can contain fields, constructors, implemented members and abstract members.
             * - Can use access modifiers.
             * - A class can inherit from only ONE abstract class.
             * - Represents an "is-a" relationship .
             *
             * Interface:
             * - A contract: only declares members, the implementing class provides the code.
             * - No fields and no constructors.
             * - A class can implement MANY interfaces.
             * - Represents a "can-do" ability.
             *
             * (b)
             * I choose an Interface when:
             * - Unrelated classes must share the same ability.
             * - A class needs more than one contract (multiple implementation).
             * 
             *
             * (c)
             * - A class CANNOT inherit from multiple abstract classes (C# doesn't support multiple class inheritance).
             * - A class CAN implement multiple interfaces.
             */
            #endregion

            #region Practical Questions
            DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            
            StanderdShipment standard = new StanderdShipment("SH001", "Laptop", 3, 80, address);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address, 30);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, address, "Germany", 100);

            
            DeliveryCenter center = new DeliveryCenter();
            center.CenterName = "Cairo Center";
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            center.PrintAllShipments();
            Console.WriteLine("==========================================");

            
            Console.WriteLine("Tracking Status\n");
            center.PrintTrackingStatuses();
            Console.WriteLine();
            Console.WriteLine("==========================================");

            
            Console.WriteLine("Insurance\n");
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);
            Console.WriteLine();
            Console.WriteLine("==========================================");

            
            Console.WriteLine("ITrackable[] Array\n");
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable t in trackables)
            {
                DeliveryReport.PrintShipment(t);
            }
            Console.WriteLine();
            Console.WriteLine("==========================================");

            
            Console.WriteLine("IInsurable[] Array\n");
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable i in insurables)
            {
                DeliveryReport.PrintInsurance(i);
            }
            Console.WriteLine();
            Console.WriteLine("==========================================");

            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            // Shipment is abstract, so this is NOT allowed:
            // Shipment s = new Shipment("SH000");
            // ERROR: Cannot create an instance of the abstract type 'Shipment'
            #endregion
        }
    }
    }


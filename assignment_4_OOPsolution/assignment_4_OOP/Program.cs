/*
=======================================================================================
Part 01: Theoretical Questions
=======================================================================================
Q1: Abstraction
----------------
a) What is Abstraction in Object-Oriented Programming?
الاجابة

 Abstraction is the process of hiding the implementation details
and showing only the essential features of an object to the user
                  
                        ------------------
b) Why is abstraction considered one of the four pillars of OOP?
الاجابة

1-Reduces complexity
2-Improves maintainability
3-Enhances security (hides sensitive details)
4-Promotes flexibility and reusability

======================================================================================
Q2: Abstract Classes vs. Interfaces
------------------------------------
a) What is the difference between an Abstract Class and an Interface?
الاجابة

>Abstract Class:
-Provides a blueprint with abstract and non-abstract members.
-An abstract class cannot be instantiated.
It is used as a base class from which other classes inherit. 
It can contain both implemented (concrete) methods and unimplemented (abstract) methods.

>Interface:
-Provides a contract with only method signatures (no implementation).
-An interface is a reference type that can contain only method,
property, event, indexer and constant definitions.
-It defines a contract.
Classes that implement the interface must provide the implementation.

                        ------------------
b) When would you choose an Interface instead of an Abstract Class?
الاجابة

When you want to define a common behavior for unrelated classes.
When you want to achieve loose coupling.
When you want to support multiple inheritance of type.
When you are building a plugin-based or scalable system.
                        ------------------
c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
الاجابة

  Can a class inherit from multiple abstract classes?
-An abstract class cannot be instantiated. It is used as
a base class from which other classes inherit.
-Provides a common base and enforces a contract.

  Can it implement multiple interfaces?
-Interfaces can be implemented by classes (multiple interfaces can be implemented).
-A class can implement multiple interfaces.
-When you want to support multiple inheritance of type.
-A single class can implement more than one interface.
-A class can implement multiple interfaces and provide 
       implementations for all their members.
 */
/*
=======================================================================================
Part 02 — Practical
=======================================================================================
 */
using System;
using System.Collections.Generic;

namespace assignment_4_OOP
{
    public class DeliveryAddress
    {
        public string Country { get; set; }

        public DeliveryAddress(string country)
        {
            Country = country;
        }
    }

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public abstract class Shipment
    {
        private string _trackingCode = "";
        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination = null!;

        public string TrackingCode
        {
            get { return _trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than 0.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get { return _destination; }
            set
            {
                if (value == null)
                    throw new ArgumentException("Destination cannot be null.");
                _destination = value;
            }
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 15; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description   : " + Description);
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public decimal CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code       : " + TrackingCode);
            Console.WriteLine("Destination Country : " + Destination.Country);
            Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }

    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
            Console.WriteLine();
        }

        public void PrintInsurance(IInsurable shipment)
        {
            string name = shipment.GetType().Name.Replace("Shipment", " Shipment");
            Console.WriteLine(name + " Insurance : " + shipment.CalculateInsurance().ToString("F2") + " EGP");
            Console.WriteLine();
        }
    }

    public class DeliveryCenter
    {
        private List<Shipment> _shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            _shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < _shipments.Count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine();
                if (i < _shipments.Count - 1)
                {
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment s in _shipments)
            {
                ITrackable t = (ITrackable)s;
                Console.WriteLine(t.GetTrackingStatus());
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static void Main()
        {
            string line = "==========================================";

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 50, new DeliveryAddress("Egypt"));
            ExpressShipment express = new ExpressShipment("SH002", "Documents", 1, 70, new DeliveryAddress("Egypt"), 30);
            InternationalShipment international = new InternationalShipment("SH003", "Books", 5, 200, new DeliveryAddress("Germany"), 60);

            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            DeliveryReport report = new DeliveryReport();

            Console.WriteLine(line);
            Console.WriteLine("Delivery Center");
            Console.WriteLine(line);
            Console.WriteLine();
            center.PrintAllShipments();

            Console.WriteLine(line);
            Console.WriteLine();
            Console.WriteLine("Tracking Status");
            Console.WriteLine();
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable t in trackables)
                report.PrintShipment(t);

            Console.WriteLine(line);
            Console.WriteLine();
            Console.WriteLine("Insurance");
            Console.WriteLine();
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable i in insurables)
                report.PrintInsurance(i);

            Console.WriteLine(line);
            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }
    }
}
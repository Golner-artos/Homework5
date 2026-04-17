using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Homework5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose a freight carrier: ");
            Console.WriteLine("1. Truck");
            Console.WriteLine("2. Train");
            Console.WriteLine("3. Plane");

            int transportChoice = int.Parse(Console.ReadLine());
            Console.WriteLine("Choose a distance: ");
            Console.WriteLine("1. From - Dnipro, To - Kyiv, Distance - 592");
            Console.WriteLine("2. From - Zaporizhzia, To - Dnipro, Distance - 87");
            Console.WriteLine("3. From - Dnipro,To - Harkiv, Distance - 218");
            int routeChoice = int.Parse(Console.ReadLine());
            double distance = 0;

            switch (routeChoice)
            {
                case 1:
                    distance = 592;
                    break;
                case 2:
                    distance = 87;
                    break;
                case 3:
                    distance = 218;
                    break;
                default:
                    Console.WriteLine("Invalid route choice.");
                    return;
            }
            switch (transportChoice)
            {
                case 1:
                    Truck truck = new Truck { Distance = distance };
                    Console.WriteLine($"Cost: {truck.CalculateCost():C}, Time: {truck.CalculateTime()}");
                    break;
                case 2:
                    Train train = new Train { Distance = distance };
                    Console.WriteLine($"Cost: {train.CalculateCost():C}, Time: {train.CalculateTime()}");
                    break;
                case 3:
                    Plane plane = new Plane { Distance = distance };
                    Console.WriteLine($"Cost: {plane.CalculateCost():C}, Time: {plane.CalculateTime()}");
                    break;
                default:
                    Console.WriteLine("Invalid transport choice.");
                    break;
            }
        }
        abstract class FreigtCarrier
        {
            public double Distance { get; set; }

            public abstract double CalculateCost();
            public abstract TimeSpan CalculateTime();
        }
        class Truck : FreigtCarrier
        {
            public override double CalculateCost()
            {
                return Distance * 4.25;
            }
            public override TimeSpan CalculateTime()
            {
                return TimeSpan.FromHours(Distance / 85);
            }
        }
        class Train : FreigtCarrier
        {
            public override double CalculateCost()
            {
                return Distance * 3;
            }
            public override TimeSpan CalculateTime()
            {
                return TimeSpan.FromHours(Distance / 70);
            }
        }
        class Plane : FreigtCarrier
        {
            public override double CalculateCost()
            {
                return Distance * 8;
            }
            public override TimeSpan CalculateTime()
            {
                return TimeSpan.FromHours(Distance / 600);
            }
        }
    }
}

// See https://aka.ms/new-console-template for more information
using System;
namespace Abstractclass
{
    public abstract class Vehicle
    {
        public string Brand { get; set; }
        public abstract void Move();
        public virtual void Refuel()
        {
            Console.WriteLine($"{Brand} is refueling.");
        }
    }

    public class Car : Vehicle
    {
        public Car(string brand)
        {
            Brand = brand;
        }

        public override void Move()
        {
            Console.WriteLine($"{Brand} car is start to drive.");
        }

        public override void Refuel()
        {
            Console.WriteLine($"{Brand} car is filling up with disel.");
        }
    }

    public class bike: Vehicle
    {
        public bike(string brand)
        {
            Brand = brand;
        }

        public override void Move()
        {
            Console.WriteLine($"{Brand} Bike is not  pedaling.");
        }

        public override void Refuel()
        {
            Console.WriteLine($"{Brand} bike  need to  be refuel.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Car verna = new Car("verna");
            bike bullet = new bike("bullet");

            verna.Move();
            verna.Refuel();

            bullet.Move();
            bullet.Refuel();
        }
        Console.Readkey();
    }
}

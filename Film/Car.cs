using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Film
{
    internal class Car
    {
        public string Model;
        public bool IsRunning;
        public int Speed;
        public int Gear;

        public Car(string model, int speed, int gear)
        {
            Model = model;
            Speed = speed;
            Gear = gear;
            IsRunning = false;
        }

        public void Start()
        {
            IsRunning = true;
            Console.WriteLine($"Car {Model} started.");
        }

        public void Stop()
        {
            IsRunning = false;
            Speed = 0;
            Console.WriteLine($"Car {Model} stopped.");
        }

        public void SetSpeed(int newSpeed)
        {
            Speed = newSpeed;
            Console.WriteLine($"Speed set to {Speed} km/h.");
        }

        public void ChangeGear(int newGear)
        {
            Gear = newGear;
            Console.WriteLine($"Gear changed to {Gear}.");
        }

        public void Status()
        {
            Console.WriteLine($"[{Model}] Running: {IsRunning}, Speed: {Speed}, Gear: {Gear}");
        }
    }
}

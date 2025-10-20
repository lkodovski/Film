using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Film
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var car = new Car("Civic", 0, 1);

            car.Status();
            car.Start();
            car.SetSpeed(60);
            car.ChangeGear(3);
            car.Status();
            car.Stop();
            car.Status();
        }
    }
}

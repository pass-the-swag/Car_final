using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
     public class Car : Vehicle
    {
        public int MaxPassengers { get; set; }

        public Car(string brand, string model, int year, decimal rentalPricePerDay, int maxPassengers)
            : base(brand, model, year, rentalPricePerDay)
        {
            MaxPassengers = maxPassengers;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Легковой авто / Макс кол-во пассажиров: {MaxPassengers}");
        }

        public override bool CanCarryLoad(double weightKg)
        {
            return weightKg <= 500;
        }

    }
}

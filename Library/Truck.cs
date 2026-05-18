using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Truck : Vehicle
    {
        public double LoadCapacityKg { get; set; }

        public Truck(string brand, string model, int year, decimal rentalPricePerDay, double loadCapacityKg)
            : base(brand, model, year, rentalPricePerDay)
        {
            LoadCapacityKg = loadCapacityKg;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Грузовик / Грузоподъемность: {LoadCapacityKg} кг");
        }

        public override bool CanCarryLoad(double weightKg)
        {
            return weightKg <= LoadCapacityKg;
        }
    }
}

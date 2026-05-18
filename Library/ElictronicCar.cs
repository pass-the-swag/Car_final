using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ElectronicCar : Car
    {
        public double BatteryCapacityKwh { get; set; }

        public ElectronicCar(string brand, string model, int year, decimal rentalPricePerDay, int maxPassengers, double batteryCapacityKwh)
            : base(brand, model, year, rentalPricePerDay, maxPassengers)
        {
            BatteryCapacityKwh = batteryCapacityKwh;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Электромобиль / Емкость батареи: {BatteryCapacityKwh} кВч");
        }
        public override decimal CalculateRentalCost(int days)
        {
            decimal baseCost = base.CalculateRentalCost(days);
            return baseCost * 0.9m;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Flee
    {
        public List<Vehicle> vehicles = new List<Vehicle>();
        public void AddVehicle(Vehicle v)
        {
            vehicles.Add(v);
            Console.WriteLine($"Добавлено: {v.Brand} {v.Model}");
        }
        public bool RemoveVehicle(Vehicle v)
        {
            bool removed = vehicles.Remove(v);
            if (removed)
                Console.WriteLine($"Удален: {v.Brand} {v.Model}");
            else
                Console.WriteLine("Транспорт не найден");
            return removed;
        }
        public List<Vehicle> GetAvailableForLoad(double weightKg)
        {
            return vehicles.Where(v => v.CanCarryLoad(weightKg)).ToList();
        }
        public decimal GetTotalRentalCost(int days)
        {
            decimal total = 0;
            foreach (var vehicle in vehicles)
            {
                total += vehicle.CalculateRentalCost(days);
            }
            return total;
        }
        public void SortByRentalPrice()
        {
            vehicles = vehicles.OrderBy(v => v.RentalPricePerDay).ToList();
        }

        public void DisplayAllVehicles()
        {
            Console.WriteLine("\n! АВТОПАРК !");
            foreach (var vehicle in vehicles)
            {
                vehicle.DisplayInfo();
                Console.WriteLine();
            }
        }
    }
}

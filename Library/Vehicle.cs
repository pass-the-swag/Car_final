using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public decimal RentalPricePerDay { get; set; }

        public Vehicle(string brand, string model, int year, decimal rentalPricePerDay)
        {
            Brand = brand;
            Model = model;
            Year = year;
            RentalPricePerDay = rentalPricePerDay;

        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Транспорт: {Brand} {Model}, {Year} год // Цена аренды: {RentalPricePerDay} рублей");
        }
        public virtual decimal CalculateRentalCost(int days)
        {
            return RentalPricePerDay * days;
        }

        public virtual bool CanCarryLoad(double weightKg)
        {
            return false;
        }

    }
}

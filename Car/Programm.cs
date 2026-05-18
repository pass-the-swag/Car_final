using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library;
namespace Cars
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Flee myFleet = new Flee();
            Car justCar = new Car("volga", "bbb", 1999, 3000m, 5);
            ElectronicCar electroCar = new ElectronicCar("lamba", "model 76767", 2015, 5000m, 5, 75.5);
            Truck fTruck = new Truck("kamaz", "232", 2017, 8000m, 10000);
            myFleet.AddVehicle(justCar);
            myFleet.AddVehicle(electroCar);
            myFleet.AddVehicle(fTruck);

            myFleet.DisplayAllVehicles();

            int rentalDays = 5;
            Console.WriteLine($"Cтоимость аренды на {rentalDays} дней: {myFleet.GetTotalRentalCost(rentalDays)}");

            Console.WriteLine("\nСортировка по цене");
            myFleet.SortByRentalPrice();
            myFleet.DisplayAllVehicles();
            Console.ReadLine();
        }
    }
}

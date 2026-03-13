using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzProject.Models;

namespace TurboAzProject.Services
{
    public class CarService
    {
        public void FilterCars()
        {
            using (var db = new CarDbContext())
            {
                var cars = db.Cars.AsQueryable();

                Console.WriteLine("Marka:");
                string marka = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(marka))
                    cars = cars.Where(x => x.Marka == marka);

                Console.WriteLine("Ban novu:");
                string ban = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(ban))
                    cars = cars.Where(x => x.BanNovu == ban);

                Console.WriteLine("Min yurush:");
                string minY = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(minY))
                {
                    int min = int.Parse(minY);
                    cars = cars.Where(x => x.Yurush >= min);
                }

                Console.WriteLine("Max yurush:");
                string maxY = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(maxY))
                {
                    int max = int.Parse(maxY);
                    cars = cars.Where(x => x.Yurush <= max);
                }

                var result = cars.ToList();

                Console.WriteLine("\n Neticeler:");

                foreach (var car in result)
                {
                    Console.WriteLine(car.Marka + " " + car.Model + " | " + car.Qiymet);
                }
            }
        }
    }

}

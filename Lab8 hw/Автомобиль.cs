using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8 hw 
{
    internal class Car
    {
        string brand = "Wolz";
        string model = "Bug";
        int year = 1990;
        int mileage = 120;

        public Car(string brand, string model)
        {
            Brand = brand;
            Model = model;
        }
        public string Brand { get; set; } 
        public string Model { get; set; } 
        public int Year { set { year = value; } }
        public int Mileage {  set { mileage = value; } }

        public void PrintInfo()
        {
            Console.WriteLine($"Бренд - {Brand}\nМодель - {Model}\nГод - {year}\nПроехали - {mileage} км.");
        }
    }
}

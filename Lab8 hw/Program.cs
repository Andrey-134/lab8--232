//global using Base;
//using Lab_8_2.NewFolder;
//using MyApp.Models;
using System;
namespace Lab hw 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Person garen = new Person();
            //garen.name = "Гарен";
            //garen.age = 25;
            //garen.Print();

            //Person timo = new Person();
            //timo.Print();

            //Person ahri = new();
            //Person brand = new("Brand");
            //Person darius = new("Darius", 25);
            //ahri.Print();
            //brand.Print();
            //darius.Print();

            //var p1 = new Point2D(10, 20);
            //var p2 = new Point2D(13, 24);
            //Console.WriteLine($"Расстояние: {p1.DistanceTo(p2):F2}");

            //Calculate(5);

            //State state1 = new State();
            //Country country1 = new Country();

            //Base.Person tom = new("Tom");
            //tom.Print();

            //Company microsoft = new("Microsoft");
            //Person tom = new("Tom", microsoft);
            //tom.Print();

            //Car car = new Car("Wolz","Bug");
            //car.Year = 1995;
            //car.Mileage = 150;
            //car.PrintInfo();

            //Car car1 = new Car("Toyota","Camry");
            //car1.Year = 2000;
            //car1.Mileage = 200;
            //car1.PrintInfo();

            //Human man = new("Мужчина");
            //User tom = new User("Том", "shcmalivan@yandex.ru", "Не в сети",man);
            //tom.Print();

            //ValueChecker checker = new ValueChecker();
            //checker.CheckType(1);
            //checker.CheckType("slovo");
            //checker.CheckType(1.5);
            //checker.CheckType(null);

            //System system = new System();
            //system.Test();

            Point start = new Point(10,10);
            Rectangle rectangle = new Rectangle(start, 20, 15);

            Point[] points =
            {
                new Point(15,15),
                new Point(5,5),
                new Point(25,20),
            };
            Console.WriteLine(rectangle);
            Console.WriteLine($"Площадь: {rectangle.CalculateArea()}");
            Console.WriteLine($"Периметр: {rectangle.CalculatePerimeter()}");
            Console.WriteLine();

            foreach(Point point in points)
            {
                bool isInside = rectangle.ContainsPoint(point);
                Console.WriteLine($"Точка {point} внутри прямоугольника: {isInside}");
            }
        }
        //static void Calculate(int t)
        //{
        //    object x = 6;
        //    int y = 7;
        //    int z = y + t;
        //}
        //struct State
        //{
        //    public int x; public int y; public Country country;
        //    public State()
        //    {
        //        x = 0; y = 0; country = new Country();
        //    }
        //}
        //class Country
        //{
        //    public int x; public int y;
        //}


    }
}

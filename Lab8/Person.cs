using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8 
{
    class Person
    {
        string name = "Tom";
        int age = 1;
        public int Age { set { age = value; } }
        public string Name { get { return name; } }
        public void Print() => Console.WriteLine($"Name: {name} Age: {age}");

    }
}

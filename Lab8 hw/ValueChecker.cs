using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8 hw 
{
    internal class ValueChecker
    {
        public void CheckType(object input) 
        {
            if ((input is int) || (input is float) || (input is double) || (input is decimal) || (input is byte) || (input is char) || (input is short) || (input is ushort))
            {
                Console.Write("Значимый тип: ");
            }    
            else if ((input is string) || (input == null))
            {
                Console.Write("Ссылочный тип: ");
            }

            if (input is int) Console.WriteLine("int");
            if (input is string) Console.WriteLine("string");
            if (input is float) Console.WriteLine("float");
            if (input is double) Console.WriteLine("double");
            if (input is decimal) Console.WriteLine("decimal");
            if (input is byte) Console.WriteLine("byte");
            if (input is char) Console.WriteLine("char");
            if (input is short) Console.WriteLine("short");
            if (input is ushort) Console.WriteLine("ushort");
            if (input == null) Console.WriteLine("null");

        }
    }
}

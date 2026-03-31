using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTypesPart2
{
     public class Program
    {
        static void Main(string[] args)
        {
            var printer = new Printer();
            printer.PrintDiamond(7);
        }
    }

    public class Printer
    {
        public void PrintRow(int center, int row)
        {
            int outerSpaces = center - row;

            for (int i = 0; i < outerSpaces; i++) 
            {
                Console.Write(" ");
            }

            Console.Write("X");

            if (row > 0)
            {
                int innerSpaces = (row * 2) - 1;

                for (int i = 0; i <= innerSpaces; i++)
                {
                    Console.Write(' ');
                }
                Console.Write("X");
            }
            Console.WriteLine();
        }

        public void PrintDiamond(int size)
        {
            if (size <= 0 || size % 2 == 0) 
            { 
                return; 
            }

            int center = size / 2;

            for (int row = 0; row <= center; row++)
            {
                PrintRow(center, row);
            }

            for (int row = center - 1; row >= 0; row--)
            {
                PrintRow(center, row);
            }
        }
    }



}



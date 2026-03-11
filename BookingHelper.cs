using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session05_OOP
{
   static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            Console.WriteLine("--- BookingHelper.PrintAll ---");
            foreach (var item in items)
                item.Print();
            Console.WriteLine();
        }
    }
}

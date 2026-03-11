using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session05_OOP
{
    internal class Cinema
    {
        private List<IPrintable> tickets = new List<IPrintable>();

        public void Open() => Console.WriteLine("=== Cinema Opened ===\n");
        public void Close() => Console.WriteLine("\n=== Cinema Closed ===");

        public void AddTicket(IPrintable ticket) => tickets.Add(ticket);

        public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets ---");
            foreach (var ticket in tickets)
                ticket.Print();
            Console.WriteLine();
        }
    }
}

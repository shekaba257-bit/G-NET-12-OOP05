using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session05_OOP
{
    internal class IMAXTicket:Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, double price, bool is3D)
            : base(movieName, price)
        {
            Is3D = is3D;
        }

        public override void Print()
        {
            double afterTax = Price * 1.14;
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {afterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new IMAXTicket(this.MovieName, this.Price, this.Is3D);
        }
    }
}

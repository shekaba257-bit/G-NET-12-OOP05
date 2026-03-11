using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session05_OOP
{
    internal class StandardTicket :Ticket
    {
        public string Seat { get; set; }

        public StandardTicket(string movieName, string seat, double price)
            : base(movieName, price)
        {
            Seat = seat;
        }

        public override void Print()
        {
            double afterTax = Price * 1.14;
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {afterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new StandardTicket(this.MovieName, this.Seat, this.Price);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session05_OOP
{
    internal class VIPTicket:Ticket
    {
        public bool Lounge { get; set; }
        public double Fee { get; set; }

        public VIPTicket(string movieName, bool lounge, double fee, double price)
            : base(movieName, price)
        {
            Lounge = lounge;
            Fee = fee;
        }

        public override void Print()
        {
            double afterTax = Price * 1.14;
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(Lounge ? "Yes" : "No")} | Fee: {Fee} | Price: {Price} | After Tax: {afterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket(this.MovieName, this.Lounge, this.Fee, this.Price);
        }
    }
}

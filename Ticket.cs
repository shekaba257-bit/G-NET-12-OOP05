using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session05_OOP
{
  abstract class Ticket : IPrintable, IBookable, ICloneable
    {

        private static int _nextId = 1;

        public int TicketId { get; private set; }
        public string MovieName { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; private set; }

        public Ticket(string movieName, double price)
        {
            TicketId = _nextId++;
            MovieName = movieName;
            Price = price;
            IsBooked = false;
        }

        public virtual bool Book()
        {
            if (IsBooked) return false;
            IsBooked = true;
            return true;
        }

        public virtual bool Cancel()
        {
            if (!IsBooked) return false;
            IsBooked = false;
            return true;
        }

        public abstract void Print();

        public abstract object Clone();
    }
}

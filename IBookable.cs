using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session05_OOP
{
    internal interface IBookable
    {
        bool Book();
        bool Cancel();
        bool IsBooked { get; }
    }
}

using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Security.AccessControl;

namespace Assignment_Session05_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Question01
            //Q1 : What is an interface in C#? Why do we use interfaces instead of depending on concrete classes directly?
            //Mention at least three benefits of using interfaces.
            //Answer
            // interface in C# ==> is a contract that defines methods and properties that a class must implement
            // without providing the implementation

            //Loose coupling between classes
            //Supports polymorphism by allowing different classes to implement the same interface


            #endregion

            #region Question02
            //a) What is the problem with this design? Both interfaces have a method called Greet() — how does the class handle it currently?
            //Answer

            // Both IEnglishSpeaker and IArabicSpeaker contain a method called Greet()
            //The Translator class implements only one method, so the same implementation is used for both interfaces
            //Currently it handles it by using one public Greet() method that prints


            // b) How would you fix this so IEnglishSpeaker.Greet() says "Hello" and IArabicSpeaker.Greet() says "Ahlan" ?
            // What is this technique called ?

            // by using Explicit Interface Implementation

            //c) After applying your fix, can you call Greet() directly on a Translator object (e.g. translator.Greet())?
            //Why or why not? How do you call each version?

            //No, you cannot call translator.Greet() directly
            // Because explicit interface methods are not accessible through the class itself
            // they must be called through the interface


            #endregion

            #region Queston03
            //Q3 : Explain the difference between a shallow copy and a deep copy.
            //When would you use each one? What is the risk of using a shallow copy when the object has reference-type fields?


            //Shallow Copy =>
            //Creates a new object but copies the references of reference-type fields, not the actual objects

            //Deep Copy =>
            //Creates a new object and copies all fields completely, including creating new copies of reference-type objects

            //When to use
            //  Shallow copy: when the object contains only value types or shared references are acceptable
            //Deep copy: when you want a completely independent copy of the object

            //Risk of shallow copy:
            //If the object has reference - type fields, both objects will point to the same referenced object
            //so changing one will affect the other


            #endregion

            #region Question04
            //Q4 : Look at the following code and determine the output. Explain why.
            //Answer
            // Dev - Testing
            // QA - Testing
            #endregion


            #endregion

            #region Part02
            //var cinema = new Cinema();
            //cinema.Open();
            //var t1 = new StandardTicket("Inception", "A5", 80);
            //var t2 = new VIPTicket("Avengers", true, 50, 200);
            //var t3 = new IMAXTicket("Dune", 130, true);
            
            //t1.Book();
            //t2.Book();
            //t3.Book();
            
            //cinema.AddTicket(t1);
            //cinema.AddTicket(t2);
            //cinema.AddTicket(t3);
            //cinema.PrintAllTickets();
            
            //Console.WriteLine("--- Clone Test ---");
            //var clone = (VIPTicket)t2.Clone();
            //clone.MovieName = "Interstellar";
            //clone.Book(); 
            //Console.Write("Original : ");
            //t2.Print();
            
            //Console.Write("Clone    : ");
            //clone.Print();

            //Console.WriteLine("\n--- After Cancellation ---");
            //t1.Cancel();
            //t1.Print();

            //BookingHelper.PrintAll(new IPrintable[] { t1, t2, t3 });

            //cinema.Close();

 
            #endregion
        }
    }
}

  





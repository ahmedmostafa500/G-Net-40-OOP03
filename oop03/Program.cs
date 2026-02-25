using System.ComponentModel;
using System.Reflection.Metadata;
using System.Security.Principal;

namespace oop03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part1
            #region question1

            //Q1: Identify the type of relationship in each scenario below(Inheritance, Association, Aggregation, Composition, or Dependency):
            //a) A University has Departments. If the university is closed, the departments no longer exist:

            // (Composition)

            //b) A Driver uses a Car. The driver does not own the car.

            //(Association)

            //c) A Dog is an Animal.

            //  (Inheritance)

            //d)A Team has Players. If the team is deleted, the players still exist.

            // (Aggregation)

            //e) A method receives a Logger as a parameter and calls it inside the method only.

            //  (Dependency)
            #endregion
            #region question2
            //a) A parent class has a protected field. Can a child class in a different assembly access it?         
            // Yes, a child(derived) class in a different assembly can access the protected field — but only through inheritance
            //What about through an object instance from outside?
            // No, it cannot be accessed through an object instance from outside the class hierarchy.


            //b) Difference between protected internal and private protected:
            //protected internal:Same assembly OR derived class (even in another assembly).
            //private protected:Same assembly AND derived class only.



            // c) What does sealed do?
            // When applied to a class:
            // Prevents inheritance.
            //No class can derive from it

            //When applied to a method:
            //Prevents overriding in further derived classes.
            //It must be used with override.


            //d) Can you create an object from a sealed class using new?
            // Yes, you can.
            //sealed only prevents inheritance — it does NOT prevent object creation.


            #endregion
            #endregion
            #region part2
            Cinema cinema = new Cinema("VIP Cinema");

            cinema.OpenCinema();

            // Create tickets
            Ticket t1 = new StandardTicket("Inception", 120m, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 150m, true);
            Ticket t3 = new IMAXTicket("Dune", 180m, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine("Total Tickets Created: " + Ticket.GetTotalTickets());

            Console.WriteLine("\nBooking Ref 1: " + BookingHelper.GenerateBookingReference());
            Console.WriteLine("Booking Ref 2: " + BookingHelper.GenerateBookingReference());

            cinema.CloseCinema();
            #endregion
        }
    }
}

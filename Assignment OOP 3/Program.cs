using Assignment_OOP_3.Cinema;
using CinemaClass = Assignment_OOP_3.Cinema.Cinema;
namespace Assignment_OOP_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Question 1

            // a) A University has Departments. If the university is closed, the departments no longer exist.
            // This scenario represents a Composition relationship because Strong Ownership ("Part-of" Relationship):
            // The Department is a fundamental part of the University.
            // the Lifecycle: The defining characteristic of composition is that the child object(Department) cannot exist without the parent object(University).If the university is destroyed or closed down, all of its constituent departments are destroyed along with it.

            // b) A Driver uses a Car. The driver does not own the car.
            // This scenario represents an Association relationship because "Uses" Relationship:  The Driver interacts with or uses the Car to achieve a task, but they do not own it.
            // the Lifecycles: Neither object controls the creation or destruction of the other.The Driver can exist perfectly fine without the Car, and the Car can exist without that specific Driver.

            // c) A Dog is an Animal.
            // This scenario represents an Inheritance relationship because "Is-a" Relationship: This is the classic hallmark of inheritance. A Dog is a specific type of Animal.
            // Code Reuse and Specialization: The Animal class acts as the superclass(or parent) that holds general traits and behaviors(like eat() or sleep()), while the Dog class acts as the subclass(or child) that inherits those traits and adds its own specific features(like bark()).

            // d) A Team has Players. If the team is deleted, the players still exist.
            // This scenario represents an Aggregation relationship. because "Has-a" / Whole - Part Relationship: A Team represents the "whole," and the Players represent the "parts."
            // the Lifecycles: Unlike composition, the child objects(Players) do not depend on the parent object(Team) to exist. If the Team club is dissolved or deleted, the Players aren't deleted from existence—they simply become free agents and can go join another team.

            // e) A method receives a Logger as a parameter and calls it inside the method only.
            // This scenario represents a Dependency relationship because "Uses-a" Temporary Relationship: This is the weakest type of relationship between classes. The method only knows about the Logger because it was passed in as a short-lived parameter.




            #endregion

            #region Part01 Question 2

            // a) A parent class has a protected field. Can a child class in a different assembly access it? What about through an object instance from outside?
            // Can a child class in a different assembly access it?
            // Yes.The protected access modifier allows access within its own class and by any derived(child) class
            // Can it be accessed through an object instance from outside?
            // No.You cannot access a protected member using an object instance dot-operator from outside the class.

            // b) What is the difference between protected internal and private protected?
            // private protected: Accessible only by derived(child) classes that are also in the same assembly.
            // protected internal : Accessible by any code in the same assembly OR by any derived(child) class in another assembly.

            // c) What does the sealed keyword do when applied to a class? What about when applied to a method?
            // When applied to a Class: It prevents the class from being inherited. It acts as the absolute end of the inheritance hierarchy.
            // When applied to a Method: It prevents derived classes from further overriding that specific method. It can only be applied to methods that are already using the override keyword(sealed override).

            // d) Can you create an object from a sealed class using new? Why or why not?
            // Yes,You can create an object from a sealed class using the new keyword
            // Because a sealed class is a fully defined, concrete class, it contains a constructor and is completely ready to be used. In fact, many standard library classes you use every day in C# are sealed.

            #endregion


            #region Part02

            Cinema.Cinema cinema = new Cinema.Cinema("Cinema");

            cinema.OpenCinema();

            StandardTicket t1 = new StandardTicket("Inception" , 120m , "A-5");
            VIPTicket t2 = new VIPTicket("Avengers" , 200m , true);
            IMAXTicket t3 = new IMAXTicket("Dune" , 180m , false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine();

            Console.WriteLine("========== Statistics ==========");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
            Console.WriteLine();
            Console.WriteLine($"Booking Reference 1: {BookingUtility.GenerateBookingReference()}");
            Console.WriteLine($"Booking Reference 2: {BookingUtility.GenerateBookingReference()}");
            Console.WriteLine();

            int ticketsCount = 5;
            double ticketPrice = 100;
            double discountedPrice = BookingUtility.CalcGroupDiscount(ticketsCount, ticketPrice);
            Console.WriteLine($"Group Discount ({ticketsCount} x {ticketPrice} EGP): {discountedPrice} EGP (10% off)");

            Console.WriteLine();

            cinema.CloseCinema();




            #endregion
        }
    }
}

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
        }
    }
}

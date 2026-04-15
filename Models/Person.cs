using System;

namespace CW.Models
{
    /// <summary>
    /// Abstract base class representing a person in the education centre.
    /// Encapsulates common properties and forces derived classes to implement GetDetails().
    /// </summary>
    public abstract class Person
    {
        // Auto-implemented properties – Id is now settable for database loading
        public int Id { get; set; }
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Role { get; protected set; } // Set by derived classes

        /// <summary>
        /// Constructor for Person.
        /// Note: Id is no longer assigned here – the database auto‑generates it.
        /// </summary>
        /// <param name="name">Full name</param>
        /// <param name="telephone">Contact number</param>
        /// <param name="email">Email address</param>
        public Person(string name, string telephone, string email)
        {
            // Id is not set – will be assigned by database upon insertion
            Name = name;
            Telephone = telephone;
            Email = email;
            // Role will be set in derived constructors
        }

        /// <summary>
        /// Abstract method to be overridden by derived classes.
        /// Demonstrates polymorphism.
        /// </summary>
        /// <returns>A string containing all details of the person.</returns>
        public abstract string GetDetails();
    }
}
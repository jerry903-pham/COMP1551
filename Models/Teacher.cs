using System.Collections.Generic;

namespace CW.Models
{
    /// <summary>
    /// Represents a teaching staff member.
    /// Inherits from Person and adds salary and two subjects.
    /// </summary>
    public class Teacher : Person
    {
        public double Salary { get; set; }
        public List<string> Subjects { get; set; } // Exactly two subjects expected

        /// <summary>
        /// Constructor for Teacher.
        /// </summary>
        public Teacher(string name, string telephone, string email, double salary, List<string> subjects)
            : base(name, telephone, email)
        {
            Role = "Teacher";
            Salary = salary;
            Subjects = subjects ?? new List<string>();
        }

        /// <summary>
        /// Returns formatted details of the teacher, overriding the abstract method.
        /// </summary>
        public override string GetDetails()
        {
            string subjectsStr = Subjects.Count > 0 ? string.Join(", ", Subjects) : "None";
            return $"ID: {Id}\n" +
                   $"Name: {Name}\n" +
                   $"Role: {Role}\n" +
                   $"Telephone: {Telephone}\n" +
                   $"Email: {Email}\n" +
                   $"Salary: {Salary:C}\n" +
                   $"Subjects: {subjectsStr}";
        }
    }
}
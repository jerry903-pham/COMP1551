using System.Collections.Generic;

namespace CW.Models
{
    public class Student : Person
    {
        public List<string> Subjects { get; set; } // Three subjects expected

        public Student(string name, string telephone, string email, List<string> subjects)
            : base(name, telephone, email)
        {
            Role = "Student";
            Subjects = subjects ?? new List<string>();
        }

        public override string GetDetails()
        {
            string subjectsStr = Subjects.Count > 0 ? string.Join(", ", Subjects) : "None";
            return $"ID: {Id}\n" +
                   $"Name: {Name}\n" +
                   $"Role: {Role}\n" +
                   $"Telephone: {Telephone}\n" +
                   $"Email: {Email}\n" +
                   $"Subjects: {subjectsStr}";
        }
    }
}
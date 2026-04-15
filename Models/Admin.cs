namespace CW.Models
{
    /// <summary>
    /// Represents an administrative staff member.
    /// </summary>
    public class Admin : Person
    {
        public double Salary { get; set; }
        public bool IsFullTime { get; set; }
        public int WorkingHours { get; set; }

        public Admin(string name, string telephone, string email, double salary, bool isFullTime, int workingHours)
            : base(name, telephone, email)
        {
            Role = "Admin";
            Salary = salary;
            IsFullTime = isFullTime;
            WorkingHours = workingHours;
        }

        public override string GetDetails()
        {
            string employmentType = IsFullTime ? "Full-time" : "Part-time";
            return $"ID: {Id}\n" +
                   $"Name: {Name}\n" +
                   $"Role: {Role}\n" +
                   $"Telephone: {Telephone}\n" +
                   $"Email: {Email}\n" +
                   $"Salary: {Salary:C}\n" +
                   $"Employment: {employmentType}\n" +
                   $"Working Hours: {WorkingHours} hrs/week";
        }
    }
}
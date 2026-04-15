using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace CW.Models
{
    /// <summary>
    /// Manages Person records using SQL Server database storage.
    /// Provides CRUD operations with persistent storage.
    /// </summary>
    public class SystemManager
    {
        private string connectionString;

        public SystemManager()
        {
            // Read connection string from App.config
            connectionString = ConfigurationManager.ConnectionStrings["EducationCentreDB"].ConnectionString;
        }

        /// <summary>
        /// Adds a new Person record to the database.
        /// </summary>
        public void AddRecord(Person p)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Persons 
                    (Name, Telephone, Email, Role, Salary, Subject1, Subject2, IsFullTime, WorkingHours, Subject3)
                    VALUES (@Name, @Telephone, @Email, @Role, @Salary, @Subj1, @Subj2, @IsFullTime, @Hours, @Subj3)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", p.Name);
                    cmd.Parameters.AddWithValue("@Telephone", p.Telephone);
                    cmd.Parameters.AddWithValue("@Email", p.Email);
                    cmd.Parameters.AddWithValue("@Role", p.Role);

                    if (p is Teacher t)
                    {
                        cmd.Parameters.AddWithValue("@Salary", t.Salary);
                        cmd.Parameters.AddWithValue("@Subj1", t.Subjects.Count > 0 ? t.Subjects[0] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj2", t.Subjects.Count > 1 ? t.Subjects[1] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsFullTime", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Hours", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj3", DBNull.Value);
                    }
                    else if (p is Admin a)
                    {
                        cmd.Parameters.AddWithValue("@Salary", a.Salary);
                        cmd.Parameters.AddWithValue("@Subj1", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj2", DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsFullTime", a.IsFullTime);
                        cmd.Parameters.AddWithValue("@Hours", a.WorkingHours);
                        cmd.Parameters.AddWithValue("@Subj3", DBNull.Value);
                    }
                    else if (p is Student s)
                    {
                        cmd.Parameters.AddWithValue("@Salary", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj1", s.Subjects.Count > 0 ? s.Subjects[0] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj2", s.Subjects.Count > 1 ? s.Subjects[1] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsFullTime", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Hours", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj3", s.Subjects.Count > 2 ? s.Subjects[2] : (object)DBNull.Value);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Deletes a record by ID.
        /// </summary>
        public bool DeleteRecord(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Persons WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        /// <summary>
        /// Edits an existing record by ID.
        /// </summary>
        public bool EditRecord(int id, Person updatedPerson)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE Persons SET 
                    Name = @Name, Telephone = @Telephone, Email = @Email, Role = @Role,
                    Salary = @Salary, Subject1 = @Subj1, Subject2 = @Subj2,
                    IsFullTime = @IsFullTime, WorkingHours = @Hours, Subject3 = @Subj3
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name", updatedPerson.Name);
                    cmd.Parameters.AddWithValue("@Telephone", updatedPerson.Telephone);
                    cmd.Parameters.AddWithValue("@Email", updatedPerson.Email);
                    cmd.Parameters.AddWithValue("@Role", updatedPerson.Role);

                    if (updatedPerson is Teacher t)
                    {
                        cmd.Parameters.AddWithValue("@Salary", t.Salary);
                        cmd.Parameters.AddWithValue("@Subj1", t.Subjects[0]);
                        cmd.Parameters.AddWithValue("@Subj2", t.Subjects[1]);
                        cmd.Parameters.AddWithValue("@IsFullTime", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Hours", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj3", DBNull.Value);
                    }
                    else if (updatedPerson is Admin a)
                    {
                        cmd.Parameters.AddWithValue("@Salary", a.Salary);
                        cmd.Parameters.AddWithValue("@Subj1", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj2", DBNull.Value);
                        cmd.Parameters.AddWithValue("@IsFullTime", a.IsFullTime);
                        cmd.Parameters.AddWithValue("@Hours", a.WorkingHours);
                        cmd.Parameters.AddWithValue("@Subj3", DBNull.Value);
                    }
                    else if (updatedPerson is Student s)
                    {
                        cmd.Parameters.AddWithValue("@Salary", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj1", s.Subjects[0]);
                        cmd.Parameters.AddWithValue("@Subj2", s.Subjects[1]);
                        cmd.Parameters.AddWithValue("@IsFullTime", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Hours", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Subj3", s.Subjects[2]);
                    }
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        /// <summary>
        /// Returns all records from the database.
        /// </summary>
        public List<Person> GetAllRecords()
        {
            List<Person> list = new List<Person>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Persons";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Person p = CreatePersonFromReader(reader);
                        if (p != null) list.Add(p);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Returns records filtered by role.
        /// </summary>
        public List<Person> GetRecordsByRole(string role)
        {
            List<Person> list = new List<Person>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Persons WHERE Role = @Role";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Role", role);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Person p = CreatePersonFromReader(reader);
                            if (p != null) list.Add(p);
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Helper method to create appropriate Person object from SqlDataReader.
        /// </summary>
        private Person CreatePersonFromReader(SqlDataReader r)
        {
            int id = r.GetInt32(r.GetOrdinal("Id"));
            string name = r.GetString(r.GetOrdinal("Name"));
            string tel = r.GetString(r.GetOrdinal("Telephone"));
            string email = r.GetString(r.GetOrdinal("Email"));
            string role = r.GetString(r.GetOrdinal("Role"));

            // Use reflection to set the auto‑generated ID for the new object
            if (role == "Teacher")
            {
                double salary = r.IsDBNull(r.GetOrdinal("Salary")) ? 0 : (double)r.GetDecimal(r.GetOrdinal("Salary"));
                List<string> subjects = new List<string>();
                if (!r.IsDBNull(r.GetOrdinal("Subject1"))) subjects.Add(r.GetString(r.GetOrdinal("Subject1")));
                if (!r.IsDBNull(r.GetOrdinal("Subject2"))) subjects.Add(r.GetString(r.GetOrdinal("Subject2")));
                Teacher t = new Teacher(name, tel, email, salary, subjects);
                typeof(Person).GetProperty("Id")?.SetValue(t, id);
                return t;
            }
            else if (role == "Admin")
            {
                double salary = r.IsDBNull(r.GetOrdinal("Salary")) ? 0 : (double)r.GetDecimal(r.GetOrdinal("Salary"));
                bool isFullTime = !r.IsDBNull(r.GetOrdinal("IsFullTime")) && r.GetBoolean(r.GetOrdinal("IsFullTime"));
                int hours = r.IsDBNull(r.GetOrdinal("WorkingHours")) ? 0 : r.GetInt32(r.GetOrdinal("WorkingHours"));
                Admin a = new Admin(name, tel, email, salary, isFullTime, hours);
                typeof(Person).GetProperty("Id")?.SetValue(a, id);
                return a;
            }
            else if (role == "Student")
            {
                List<string> subjects = new List<string>();
                if (!r.IsDBNull(r.GetOrdinal("Subject1"))) subjects.Add(r.GetString(r.GetOrdinal("Subject1")));
                if (!r.IsDBNull(r.GetOrdinal("Subject2"))) subjects.Add(r.GetString(r.GetOrdinal("Subject2")));
                if (!r.IsDBNull(r.GetOrdinal("Subject3"))) subjects.Add(r.GetString(r.GetOrdinal("Subject3")));
                Student s = new Student(name, tel, email, subjects);
                typeof(Person).GetProperty("Id")?.SetValue(s, id);
                return s;
            }
            return null;
        }
    }
}
using System;
using Microsoft.Data.SqlClient;

namespace ADODotNetPrac
{
    internal class Program
    {
        static string ConnectionString = "Data Source=localhost;Initial Catalog=StudentDB;Integrated Security=True;Trust Server Certificate=True;";

        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- Student Database Menu ---");
                Console.WriteLine("1. View All Students");
                Console.WriteLine("2. Insert Student");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewStudents();
                        break;
                    case "2":
                        InsertStudent();
                        break;
                    case "3":
                        UpdateStudent();
                        break;
                    case "4":
                        DeleteStudent();
                        break;
                    case "5":
                        exit = true;
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        static void ViewStudents()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                string sql = "SELECT * FROM Student";
                SqlCommand command = new SqlCommand(sql, connection);
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                Console.WriteLine("\n--- Student Records ---");
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]} - {reader["StName"]} - {reader["Age"]} - {reader["Email"]}");
                }
                reader.Close();
            }
        }

        static void InsertStudent()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = int.TryParse(Console.ReadLine(), out int parsedAge) ? parsedAge : 0;

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                string sql = "INSERT INTO Student (StName, Age, Email) VALUES (@name, @age, @email)";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@age", age);
                command.Parameters.AddWithValue("@email", email);

                try
                {
                    connection.Open();
                    int result = command.ExecuteNonQuery();
                    Console.WriteLine("Student added successfully.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                        Console.WriteLine("Error: This email already exists.");
                    else
                        Console.WriteLine("SQL Error: " + ex.Message);
                }
            }
        }

        static void UpdateStudent()
        {
            Console.Write("Enter Student ID to update: ");
            int id = int.TryParse(Console.ReadLine(), out int parsedId) ? parsedId : 0;

            Console.Write("Enter new name: ");
            string name = Console.ReadLine();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                string sql = "UPDATE Student SET StName = @name WHERE Id = @id";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@id", id);

                try
                {
                    connection.Open();
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                        Console.WriteLine("Student updated successfully.");
                    else
                        Console.WriteLine("No student found with that ID.");
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
            }
        }

        static void DeleteStudent()
        {
            Console.Write("Enter Student ID to delete: ");
            int id = int.TryParse(Console.ReadLine(), out int parsedId) ? parsedId : 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                string sql = "DELETE FROM Student WHERE Id = @id";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);

                try
                {
                    connection.Open();
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                        Console.WriteLine("Student deleted successfully.");
                    else
                        Console.WriteLine("No student found with that ID.");
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
            }
        }
    }
}

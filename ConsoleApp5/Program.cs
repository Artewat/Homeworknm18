using System;
using Microsoft.Data.SqlClient;
using System.Text;

class Program
{
    static void Main()
    {

        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=UniversityDB;Trusted_Connection=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            Console.WriteLine("Добавляем студентов...");
            string insertSql = @"
                INSERT INTO Students (FirstName, LastName, BirthDate, Grade) VALUES
                (N'Иван', N'Петров', '2001-05-15', 3.6),
                (N'Мария', N'Иванова', '1999-12-10', 4.1),
                (N'Алексей', N'Сидоров', '2002-03-22', 3.9),
                (N'Ольга', N'Алексеева', '2000-07-01', 3.2),
                (N'Дмитрий', N'Андреев', '2003-11-30', 3.75)";
            using (SqlCommand cmd = new SqlCommand(insertSql, connection))
            {
                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Обновляем таблицу Students...");
            string alterSql1 = "IF COL_LENGTH('Students', 'Email') IS NULL ALTER TABLE Students ADD Email NVARCHAR(255) NULL";
            using (SqlCommand cmd = new SqlCommand(alterSql1, connection))
            {
                cmd.ExecuteNonQuery();
            }

            string alterSql2 = "ALTER TABLE Students ALTER COLUMN Grade DECIMAL(3,2)";
            using (SqlCommand cmd = new SqlCommand(alterSql2, connection))
            {
                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Обновляем данные студентов...");
            string update1 = "UPDATE Students SET Grade = 3.95 WHERE Id = 1";
            using (SqlCommand cmd = new SqlCommand(update1, connection))
            {
                cmd.ExecuteNonQuery();
            }

            string update2 = "UPDATE Students SET Email = 'ivan.petrov@mail.com' WHERE Id = 1";
            using (SqlCommand cmd = new SqlCommand(update2, connection))
            {
                cmd.ExecuteNonQuery();
            }

            string update3 = "UPDATE Students SET Email = 'maria.ivanova@mail.com' WHERE Id = 2";
            using (SqlCommand cmd = new SqlCommand(update3, connection))
            {
                cmd.ExecuteNonQuery();
            }

            string update4 = "UPDATE Students SET LastName = 'Смирнов' WHERE Id = 3";
            using (SqlCommand cmd = new SqlCommand(update4, connection))
            {
                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("\nВсе студенты:");
            RunQuery(connection, "SELECT * FROM Students");

            Console.WriteLine("\nТолько имена и фамилии:");
            RunQuery(connection, "SELECT FirstName, LastName FROM Students");

            Console.WriteLine("\nСтуденты с оценкой > 3.5:");
            RunQuery(connection, "SELECT FirstName, LastName, Grade FROM Students WHERE Grade > 3.5");

            Console.WriteLine("\nСтуденты, родившиеся после 2000:");
            RunQuery(connection, "SELECT FirstName, LastName, BirthDate FROM Students WHERE BirthDate > '2000-01-01'");

            Console.WriteLine("\nСтуденты, фамилия начинается на 'А':");
            RunQuery(connection, "SELECT FirstName, LastName FROM Students WHERE LastName LIKE N'А%'");
        }
    }

    static void RunQuery(SqlConnection connection, string sql)
    {
        using (SqlCommand cmd = new SqlCommand(sql, connection))
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    Console.Write(reader.GetName(i) + ": " + reader[i] + " | ");
                }
                Console.WriteLine();
            }
        }
    }
}

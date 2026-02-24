using System;
using Domain.Entities;
using Infrastructure.Infrastructure;
using Npgsql;

namespace Infrastructure.Service;

public class CourseService : ICourseService
{
    private const string connectionString = @"Host=localhost;
                                            Port=5432;
                                            Username=postgres;
                                            Database=University_db;
                                            Password=nemat1409;";
    public void AddCourse(Courses course)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmdText = @"INSERT INTO courses 
                    (title,price,duration_weeks) 
                    VALUES (@title, @price, @duration_weeks)";

        using var command = new NpgsqlCommand(cmdText, connection);
        command.Parameters.AddWithValue("@title", course.Title);
        command.Parameters.AddWithValue("@price", course.Price);
        command.Parameters.AddWithValue("@duration_weeks", course.DurationWeeks);
    }

    public void GetMostExpensiveCourse()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"SELECT *
                FROM courses
                WHERE price = (SELECT MAX(price) FROM courses);";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("Most Expensive Course:");
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine("id | title | price | duration_weeks | created_at");
        Console.WriteLine("------------------------------------------------------------");

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt32(0)} | " +
                              $"{reader.GetString(1)} | " +
                              $"{reader.GetDecimal(2)} | " +
                              $"{reader.GetInt32(3)} | " +
                              $"{reader.GetDateTime(4)}");
        }
    }

    public void GetStudentsCountPerCourse()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"SELECT c.title, COUNT(e.student_id) AS count
                FROM courses c
                LEFT JOIN enrollments e ON c.id = e.course_id
                GROUP BY c.title
                ORDER BY c.title;";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("Students Count Per Course:");
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine("title | count");
        Console.WriteLine("------------------------------------------------------------");

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetString(0)} | {reader.GetInt64(1)}");
        }
    }

    public void GetAveragePriceOfActiveCourses()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"SELECT AVG(price)
                FROM courses
                WHERE id IN 
                (SELECT DISTINCT course_id FROM enrollments);";

        using var command = new NpgsqlCommand(sql, connection);

        var result = command.ExecuteScalar();

        Console.WriteLine("Average Price of Active Courses:");
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine($"AVG: {result}");
    }

    public void GetStudentsWithoutCourses()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"SELECT *
                FROM students s
                WHERE NOT EXISTS (
                    SELECT 1 FROM enrollments e
                    WHERE e.student_id = s.id
                );";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("Students Without Courses:");
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine("id | full_name | email | birth_date | created_at");
        Console.WriteLine("------------------------------------------------------------");

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt32(0)} | " +
                              $"{reader.GetString(1)} | " +
                              $"{reader.GetString(2)} | " +
                              $"{reader.GetDateTime(3).ToShortDateString()} | " +
                              $"{reader.GetDateTime(4)}");
        }
    }

    public void DeleteCourse(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"Drop FROM courses WHERE id = @id";
        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public List<Courses> GetAllCourses()
    {
        var courses = new List<Courses>();

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"SELECT id, title, price, duration_weeks FROM courses";
        using var command = new NpgsqlCommand(cmd, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var course = new Courses
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Price = reader.GetDecimal(2),
                DurationWeeks = reader.GetInt32(3)
            };
            courses.Add(course);
        }

        return courses;
    }

    public Courses? GetCourseById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"SELECT id, title, price, duration_weeks FROM courses WHERE id = @id";
        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Courses
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Price = reader.GetDecimal(2),
                DurationWeeks = reader.GetInt32(3)
            };
        }

        return null;
    }

    public void UpdateCourse(Courses course)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"UPDATE courses 
                    SET title = @title, price = @price, duration_weeks = @duration_weeks 
                    WHERE id = @id";

        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("@id", course.Id);
        command.Parameters.AddWithValue("@title", course.Title);
        command.Parameters.AddWithValue("@price", course.Price);
        command.Parameters.AddWithValue("@duration_weeks", course.DurationWeeks);

        command.ExecuteNonQuery();
    }
}

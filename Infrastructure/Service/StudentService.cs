using System;
using Domain.Entities;
using Infrastructure.Infrastructure;
using Npgsql;

namespace Infrastructure.Service;

public class StudentService : IStudentService
{
    private const string connectionString = @"Host=localhost;
                                            Port=5432;
                                            Username=postgres;
                                            Database=University_db;
                                            Password=nemat1409;";
    public void AddStudent(Students student)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmdText = @"INSERT INTO students 
                    (full_name, email, birth_date) 
                    VALUES (@fullname, @email, @birthdate)";

        using var command = new NpgsqlCommand(cmdText, connection);

        command.Parameters.AddWithValue("@fullname", student.FullName);
        command.Parameters.AddWithValue("@birthdate", student.BirthDate);
        command.Parameters.AddWithValue("@email", student.Email);
        command.Parameters.AddWithValue("@birthdate", student.BirthDate);

        int result = command.ExecuteNonQuery();
    }

    public void DeleteStudent(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"drop FROM students WHERE id = @id";
        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public List<Students> GetAllStudents()
    {
        var students = new List<Students>();

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"SELECT id, full_name, email, birth_date FROM students";
        using var command = new NpgsqlCommand(cmd, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var student = new Students
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Email = reader.GetString(2),
                BirthDate = reader.GetDateTime(3)
            };
            students.Add(student);
        }

        return students;
    }

    public Students? GetStudentById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"SELECT id, full_name, email, birth_date FROM students WHERE id = @id";
        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Students
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Email = reader.GetString(2),
                BirthDate = reader.GetDateTime(3)
            };
        }

        return null;
    }

    public void UpdateStudent(Students student)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"UPDATE students 
                    SET full_name = @fullname, email = @email, birth_date = @birthdate 
                    WHERE id = @id";

        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("@id", student.Id);
        command.Parameters.AddWithValue("@fullname", student.FullName);
        command.Parameters.AddWithValue("@email", student.Email);
        command.Parameters.AddWithValue("@birthdate", student.BirthDate);

        command.ExecuteNonQuery();
    }
}

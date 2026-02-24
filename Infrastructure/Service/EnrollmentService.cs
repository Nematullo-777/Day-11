using System;
using Domain.Entities;
using Infrastructure.Infrastructure;
using Npgsql;

namespace Infrastructure.Service;

public class EnrollmentService : IEnrollmentService
{
    
    private const string connectionString = @"Host=localhost;
                                            Port=5432;
                                            Username=postgres;
                                            Database=University_db;
                                            Password=nemat1409;";
    public void DeleteEnrollment(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"DELETE FROM enrollments WHERE id = @id";
        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public void EnrollStudent(int studentId, int courseId)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"INSERT INTO enrollments (student_id, course_id) VALUES (@studentId, @courseId)";
        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("@studentId", studentId);
        command.Parameters.AddWithValue("@courseId", courseId);
        command.ExecuteNonQuery();
    }

    public List<Enrollments> GetAllEnrollments()
    {
        var enrollments = new List<Enrollments>();

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"SELECT id, student_id, course_id FROM enrollments";
        using var command = new NpgsqlCommand(cmd, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var enrollment = new Enrollments
            {
                Id = reader.GetInt32(0),
                StudentId = reader.GetInt32(1),
                CourseId = reader.GetInt32(2)
            };
            enrollments.Add(enrollment);
        }

        return enrollments;
    }
}

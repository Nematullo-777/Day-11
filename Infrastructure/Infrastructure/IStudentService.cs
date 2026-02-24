using System;
using Domain.Entities;

namespace Infrastructure.Infrastructure;

public interface IStudentService
{
    void AddStudent(Students student);
    List<Students> GetAllStudents();
    Students? GetStudentById(int id);
    void UpdateStudent(Students student);
    void DeleteStudent(int id);
}

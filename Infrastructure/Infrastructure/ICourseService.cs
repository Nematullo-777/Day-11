using System;
using Domain.Entities;

namespace Infrastructure.Infrastructure;

public interface ICourseService
{
    void AddCourse(Courses course);
    List<Courses> GetAllCourses();
    Courses? GetCourseById(int id);
    void UpdateCourse(Courses course);
    void DeleteCourse(int id);
}

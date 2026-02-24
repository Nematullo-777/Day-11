using System;
using Domain.Entities;

namespace Infrastructure.Infrastructure;

public interface IEnrollmentService
{
    void EnrollStudent(int studentId, int courseId);
    List<Enrollments> GetAllEnrollments();
    void DeleteEnrollment(int id);
}

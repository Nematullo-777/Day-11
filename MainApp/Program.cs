using System;
using Infrastructure.Service;
using Infrastructure.Infrastructure;
var service = new CourseService();

service.GetMostExpensiveCourse();
service.GetStudentsCountPerCourse();
service.GetAveragePriceOfActiveCourses();
service.GetStudentsWithoutCourses();
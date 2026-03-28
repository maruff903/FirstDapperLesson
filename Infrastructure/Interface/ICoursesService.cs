using Domain.Modelse;

namespace Infrastructure.Interface;

public interface ICoursesService
{
    void AddCourses(Courses courses);
    List<Courses> GetAllCourses();
    Courses GetCourses(int courseId);
    void UpdateCourse(Courses courses);
    void DeleteCourse(int courseId);
}

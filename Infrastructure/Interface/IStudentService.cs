using Domain.Modelse;

namespace Infrastructure.Interface;

public interface IStudentService
{
    void AddStudent(Student student);
    List<Student> GetStudents();
    Student GetStudent(int studentId);
    void UpdateStudent(Student student);
    void DeleteStudent(int studentId);
}

using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class StudentServices : IStudentService
{
    private readonly AplicationDbContext _context = new();
    public void AddStudent(Student student)
    {
        using var conn = _context.Connect();
        var query = "insert into students(fullname, email, phone) values(@fullname, @email, @phone)";
        conn.Execute(query, new { student.FullName, student.Email, student.Phone });
    }

    public void DeleteStudent(int studentId)
    {
        using var conn = _context.Connect();
        var query = "delete from students where studentid=@studentid";
        conn.Execute(query, new { studentId });
    }



    public Student GetStudent(int studentId)
    {
        using var conn = _context.Connect();
        var sql = "select * from students where studentid=@studentid";
        return conn.QueryFirstOrDefault<Student>(sql, new { studentId }) ?? new Student();
    }

    public List<Student> GetStudents()
    {
        using var conn = _context.Connect();
        var sql = "select * from students";
        return conn.Query<Student>(sql).ToList();
    }

    public void UpdateStudent(Student student)
    {
        using var conn = _context.Connect();
        var query = "update students set fullname=@fullname, email=@email, phone=@phone where studentid=@studentid";
        conn.Execute(query, new { student.FullName, student.Email, student.Phone, student.StudentId });
    }


}

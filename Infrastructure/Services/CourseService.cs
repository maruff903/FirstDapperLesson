using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class CourseService : ICoursesService
{
    private readonly AplicationDbContext _context = new();

    public void AddCourses(Courses courses)
    {
        using var conn = _context.Connect();
        var query = "insert into courses( title, description,durationweeks) values(@title, @description, @durationweeks)";
        conn.Execute(query, new { courses.Title, courses.Description, courses.DurationWeeks });
    }


    public void DeleteCourse(int courseId)
    {
        using var conn = _context.Connect();
        var query = "delete from courses where courseid=@courseid";
        conn.Execute(query, new { courseId });
    }


    public List<Courses> GetAllCourses()
    {
        using var conn = _context.Connect();
        var sql = "select * from courses";
        return conn.Query<Courses>(sql).ToList();
    }

    public Courses GetCourses(int courseId)
    {
        using var conn = _context.Connect();
        var sql = "select * from courses where courseid=@courseid";
        return conn.QueryFirstOrDefault<Courses>(sql, new { courseId }) ?? new Courses();
    }

    public void UpdateCourse(Courses courses)
    {
        using var conn = _context.Connect();
        var query = "update courses set title=@title, description=@description, durationWeeks=@durationWeeks where courseid=@coursetid";
        conn.Execute(query, new { courses.Title, courses.Description, courses.DurationWeeks, courses.CourseId });
    }

}

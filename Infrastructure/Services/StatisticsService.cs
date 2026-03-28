using Dapper;
using Infrastructure.Data;

namespace Infrastructure.Services;

public class StatisticsService
{

    private readonly AplicationDbContext _context = new();

    public int GetTotalStudentsCount()
    {
        using var conn = _context.Connect();
        return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Students");
    }

    public int GetTotalGroupsCount()
    {
        using var conn = _context.Connect();
        return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Groups");
    }

    public int GetTotalCoursesCount()
    {
        using var conn = _context.Connect();
        return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Courses");
    }

    public int GetTotalMentorsCount()
    {
        using var conn = _context.Connect();
        return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Mentors");
    }

    public IEnumerable<DateTime> GetAllStartDates()
    {
        using var conn = _context.Connect();

        return conn.Query<DateTime>(
            "SELECT DISTINCT StartDate FROM Groups ORDER BY StartDate"
        );
    }
    public partial class StudentService
    {
        private readonly AplicationDbContext _context = new();
        public IEnumerable<dynamic> GetStudentsWithGroups()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT s.StudentId, s.FullName, g.GroupName
            FROM Students s
            LEFT JOIN StudentGroups sg ON s.StudentId = sg.StudentId
            LEFT JOIN Groups g ON sg.GroupId = g.GroupId
            ORDER BY s.StudentId
        ");
        }

        public IEnumerable<dynamic> GetStudentsWithoutGroups()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT *
            FROM Students s
            WHERE NOT EXISTS (
                SELECT 1 FROM StudentGroups sg
                WHERE sg.StudentId = s.StudentId
            )
        ");
        }

        public IEnumerable<dynamic> GetDroppedOutStudents()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT DISTINCT s.*
            FROM Students s
            JOIN StudentGroups sg ON s.StudentId = sg.StudentId
            WHERE sg.Status = 'Отчислен'
        ");
        }

        public IEnumerable<dynamic> GetGraduatedStudents()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT DISTINCT s.*
            FROM Students s
            JOIN StudentGroups sg ON s.StudentId = sg.StudentId
            WHERE sg.Status = 'Завершил'
        ");
        }
    }


    public partial class GroupService
    {
        private readonly AplicationDbContext _context = new();

        public IEnumerable<dynamic> GetStudentsPerGroup()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT g.GroupId, g.GroupName, COUNT(sg.StudentId) AS StudentsCount
            FROM Groups g
            LEFT JOIN StudentGroups sg ON g.GroupId = sg.GroupId
            GROUP BY g.GroupId, g.GroupName
            ORDER BY StudentsCount DESC
        ");
        }

        public IEnumerable<dynamic> GetEmptyGroups()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT g.*
            FROM Groups g
            LEFT JOIN StudentGroups sg ON g.GroupId = sg.GroupId
            WHERE sg.StudentId IS NULL
        ");
        }
    }


    public partial class CourseService
    {
        private readonly AplicationDbContext _context = new();
        public IEnumerable<dynamic> GetStudentsPerCourse()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT c.CourseId, c.Title, COUNT(sg.StudentId) AS StudentsCount
            FROM Courses c
            LEFT JOIN Groups g ON c.CourseId = g.CourseId
            LEFT JOIN StudentGroups sg ON g.GroupId = sg.GroupId
            GROUP BY c.CourseId, c.Title
            ORDER BY StudentsCount DESC
        ");
        }

        public dynamic GetMostPopularCourse()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT c.Title, COUNT(sg.StudentId) AS StudentsCount
            FROM Courses c
            LEFT JOIN Groups g ON c.CourseId = g.CourseId
            LEFT JOIN StudentGroups sg ON g.GroupId = sg.GroupId
            GROUP BY c.Title
            ORDER BY StudentsCount DESC
            LIMIT 1");
        }

        public IEnumerable<dynamic> GetLeastPopularCourses()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT c.Title, COUNT(sg.StudentId) AS StudentsCount
            FROM Courses c
            LEFT JOIN Groups g ON c.CourseId = g.CourseId
            LEFT JOIN StudentGroups sg ON g.GroupId = sg.GroupId
            GROUP BY c.Title
            ORDER BY StudentsCount ASC
            LIMIT 3
        ");
        }

        public IEnumerable<dynamic> GetTopThreeCourses()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT c.Title, COUNT(sg.StudentId) AS StudentsCount
            FROM Courses c
            LEFT JOIN Groups g ON c.CourseId = g.CourseId
            LEFT JOIN StudentGroups sg ON g.GroupId = sg.GroupId
            GROUP BY c.Title
            ORDER BY StudentsCount DESC
            LIMIT 3
        ");
        }
    }
    public partial class MentorService
    {
        private readonly AplicationDbContext _context = new();
        public dynamic GetMentorWithMostStudents()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT m.FullName, COUNT(sg.StudentId) AS StudentsCount
            FROM Mentors m
            JOIN Groups g ON m.MentorId = g.MentorId
            JOIN StudentGroups sg ON g.GroupId = sg.GroupId
            GROUP BY m.FullName
            ORDER BY StudentsCount DESC
            LIMIT 1
        ");
        }

        public IEnumerable<dynamic> GetMentorsWithMultipleCourses()
        {
            using var conn = _context.Connect();

            return conn.Query(@"
            SELECT m.FullName, COUNT(DISTINCT g.CourseId) AS CoursesCount
            FROM Mentors m
            JOIN Groups g ON m.MentorId = g.MentorId
            GROUP BY m.FullName
            HAVING COUNT(DISTINCT g.CourseId) > 1
        ");
        }
    }

}


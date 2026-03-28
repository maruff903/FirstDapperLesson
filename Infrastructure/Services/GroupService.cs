using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class GroupService:IGroupsService
{
    private readonly AplicationDbContext _context = new();


    public void AddGroup(string name, int courseId, int mentorId)
    {
        using var conn = _context.Connect();

        conn.Execute(@"INSERT INTO Groups (GroupName, CourseId, MentorId, StartDate)
                       VALUES (@name, @courseId, @mentorId, CURRENT_DATE)",
                       new { name, courseId, mentorId });
    }

    public IEnumerable<dynamic> GetAllGroups()
    {
        using var conn = _context.Connect();

        return conn.Query(@"
            SELECT g.GroupId, g.GroupName, c.Title, m.FullName
            FROM Groups g
            JOIN Courses c ON g.CourseId = c.CourseId
            JOIN Mentors m ON g.MentorId = m.MentorId
        ");
    }

    public void DeleteGroup(int id)
    {
        using var conn = _context.Connect();

        var count = conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM StudentGroups WHERE GroupId=@id", new { id });

        if (count > 0)
        {
            Console.WriteLine(" В группе есть студенты");
            return;
        }

        conn.Execute("DELETE FROM Groups WHERE GroupId=@id", new { id });
    }

    public void AddGroup(Groups groups)
    {
        using var conn = _context.Connect();

        conn.Execute(@"INSERT INTO Groups (GroupName, CourseId, MentorId, StartDate)
                       VALUES (@name, @courseId, @mentorId, CURRENT_DATE)",
                       new {  });
    }

    List<Groups> IGroupsService.GetAllGroups()
    {
        throw new NotImplementedException();
    }

    public Groups GetGroups(int groupId)
    {
        throw new NotImplementedException();
    }

    public void UpdateGroup(Groups groups)
    {
        throw new NotImplementedException();
    }

}

using Dapper;
using Infrastructure.Data;

namespace Infrastructure.Services;

public class StudentGroupsService
{
    private readonly AplicationDbContext _context = new();


    public void AddStudentToGroup(int studentId, int groupId)
    {
        using var conn = _context.Connect();

        conn.Execute(@"INSERT INTO StudentGroups (StudentId, GroupId, Status)
                       VALUES (@studentId, @groupId, 'Активен')",
                       new { studentId, groupId });
    }

    public IEnumerable<dynamic> GetStudentsInGroup(int groupId)
    {
        using var conn = _context.Connect();

        return conn.Query(@"
            SELECT s.FullName, sg.Status
            FROM StudentGroups sg
            JOIN Students s ON sg.StudentId = s.StudentId
            WHERE sg.GroupId=@groupId
        ", new { groupId });
    }

    public void UpdateStatus(int studentId, int groupId, string status)
    {
        using var conn = _context.Connect();

        conn.Execute(@"UPDATE StudentGroups
                       SET Status=@status
                       WHERE StudentId=@studentId AND GroupId=@groupId",
                       new { studentId, groupId, status });
    }

    public void RemoveStudent(int studentId, int groupId)
    {
        using var conn = _context.Connect();

        conn.Execute(@"DELETE FROM StudentGroups
                       WHERE StudentId=@studentId AND GroupId=@groupId",
                       new { studentId, groupId });
    }
}
using Dapper;
using Infrastructure.Data;

namespace Infrastructure.Services;

public class MentorService
{
    private readonly AplicationDbContext _context = new();


    public void AddMentor(string name, string email, string phone, string spec)
    {
        using var conn = _context.Connect();

        conn.Execute(@"INSERT INTO Mentors (FullName, Email, Phone, Specialization)
                       VALUES (@name, @email, @phone, @spec)",
                       new { name, email, phone, spec });
    }

    public IEnumerable<dynamic> GetAllMentors()
    {
        using var conn = _context.Connect();
        return conn.Query("SELECT * FROM Mentors");
    }

    public dynamic GetMentor(int id)
    {
        using var conn = _context.Connect();
        return conn.QueryFirst("SELECT * FROM Mentors WHERE MentorId=@id", new { id });
    }

    public void UpdateMentor(int id, string name, string email, string phone, string spec)
    {
        using var conn = _context.Connect();

        conn.Execute(@"UPDATE Mentors 
                       SET FullName=@name, Email=@email, Phone=@phone, Specialization=@spec
                       WHERE MentorId=@id",
                       new { id, name, email, phone, spec });
    }

    public void DeleteMentor(int id)
    {
        using var conn = _context.Connect();

        var count = conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM Groups WHERE MentorId=@id", new { id });

        if (count > 0)
        {
            Console.WriteLine(" Наставник привязан к группе");
            return;
        }

        conn.Execute("DELETE FROM Mentors WHERE MentorId=@id", new { id });
    }
}

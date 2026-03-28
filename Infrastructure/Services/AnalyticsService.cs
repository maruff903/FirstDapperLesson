using Infrastructure.Data;
using Npgsql;
using Dapper;
namespace Infrastructure.Services;

public class AnalyticsService
{
    private readonly AplicationDbContext _context;

    public AnalyticsService(AplicationDbContext context)
    {
        _context = context;
    }

    public double GetCompletionRate()
    {
        using var conn = _context.Connect();

        var data = conn.QueryFirstOrDefault<(int completed, int total)>(@"
            SELECT 
                COUNT(*) FILTER (WHERE Status = 'Завершил') AS completed,
                COUNT(*) AS total
            FROM StudentGroups
        ");

        if (data.total == 0) return 0;

        return Math.Round((double)data.completed / data.total * 100, 2);
    }
}


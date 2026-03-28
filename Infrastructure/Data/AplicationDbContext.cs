using Npgsql;

namespace Infrastructure.Data;

public class AplicationDbContext
{
    private readonly string connString = "Host=localhost;Port=5432;Database=Dapper;Username=postgres;Password=maruf500507205";

    public NpgsqlConnection Connect()=> new NpgsqlConnection(connString);
}

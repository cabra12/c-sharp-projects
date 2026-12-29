using CodingTracker.Domain;
using Dapper;
using Microsoft.Data.SqlClient;
namespace CodingTracker.Data;

public class CodingSessionRepository : ICodingSessionRepository
{
    private readonly string _connectionString;
    //saves the database address so every method can use it without being passed in again

    public CodingSessionRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        //will throw exception if there's an issue 
        //fails fast
        _connectionString = connectionString;
    }
    //private constructor in CodingSession class blocks raw, unvalidated calls from everywhere
    //CodingSessionRow is a "dumb" shipping box Dapper fills from SQL, doesn't create CodingSession by itself
    //TryRehydrate is the controlled gate for database rows, it has internal checks and refuses broken info

    private sealed class CodingSessionRow
    {
        //sealed means nothing else can inherit from it, and init means Dapper/object initializers can set the values when creating the row, then lock them
        //this class loads raw data without fighting CodingSession's private constructor
        public int Id { get; init; }
        public DateTimeOffset StartTime { get; init; }
        public DateTimeOffset EndTime { get; init; }
    }

    public async Task<CodingSession?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT Id, StartTime, EndTime
            FROM CodingSession
            WHERE Id = @Id;
        """;

        //instantiate a new connection per operation
        await using var connection = new SqlConnection(_connectionString);
        //creates fresh Sql server connection for this single call and cleans it up after method finishes with "await using"

        //CommandDefintion object in Dapper, which bundles your SQL query, parameters and execution settings into a single package before sending it to SQL server
        var command = new CommandDefinition(
            //first argument is your SQL query string
            sql,
            parameters: new { id }
            //maps id to @Id parameter in sql string, prevents SQL injection
        );

        var row = await connection.QuerySingleOrDefaultAsync<CodingSessionRow>(command);
        //executes SQL command async and maps result to CodingSessionRow object (or returns null)
        //QuerySingleOrDefaultAsync is a Dapper extension method that runs the query and maps the columsn from SQL server directly to matching property names on your CodingSessionRow class

        if (row is null) return null;

        //reminder: TryRehydrate is the only valid way for existing database rows to have proper information shaped by CodingSession object
        //rehydrating is the step after finding/loading existing row form database, turning those saved columns back into valid CodingSession object in memory
        if (!CodingSession.TryRehydrate(row.Id, row.StartTime, row.EndTime, out var session, out var error))
        {
            throw new InvalidOperationException($"Failed to rehydrate CodingSession {row.Id}: {error}");
        }

        return session;
    }

    public async Task<IReadOnlyList<CodingSession>> GetAllAsync()
    {
        const string sql = """
            SELECT Id, StartTime, EndTime
            FROM CodingSession
            ORDER BY StartTime DESC;
        """;

        await using var connection = new SqlConnection(_connectionString);

        var command = new CommandDefinition(sql);
        var rows = (await connection.QueryAsync<CodingSessionRow>(command)).AsList();
        //QueryAsync returns a sequence of rows
        //fetches results, for SELECT, no changes
        // never returns null
        List<CodingSession> list = new List<CodingSession>(rows.Count);

        foreach (var row in rows)
        {
            if (CodingSession.TryRehydrate(row.Id, row.StartTime, row.EndTime, out var session, out var error))
            {
                list.Add(session);
            }
            else
            {
                throw new InvalidOperationException($"Failed to rehydrate CodingSession {row.Id}: {error}");
            }
        }
        return list;
    }

    public async Task<int> AddAsync(CodingSession codingSession)
    {
        ArgumentNullException.ThrowIfNull(codingSession);

        const string sql = """
            INSERT INTO CodingSession(StartTime, EndTime)
            OUTPUT INSERTED.Id
            VALUES (@StartTime, @EndTime);
        """;
        //"OUTPUT..." can fail if there's triggers

        await using var connection = new SqlConnection(_connectionString);

        var command = new CommandDefinition(
            sql,
            parameters: new { codingSession.StartTime, codingSession.EndTime }
        );

        return await connection.ExecuteScalarAsync<int>(command);
        //ExecuteScalarAsync returns the "OUTPUT..." you wanted in the SQL command
    }

    public async Task<bool> UpdateAsync(CodingSession codingSession)
    {
        ArgumentNullException.ThrowIfNull(codingSession);

        const string sql = """
            UPDATE CodingSession
            SET StartTime = @StartTime, EndTime = @EndTime
            WHERE Id = @Id;
        """;

        await using var connection = new SqlConnection(_connectionString);

        var command = new CommandDefinition(
            sql,
            parameters: new { codingSession.Id, codingSession.StartTime, codingSession.EndTime }
        );

        var rowsAffected = await connection.ExecuteAsync(command);
        //ExecuteAsync is what you use when you're changing records (with UPDATE, DELETE, etc.)
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM CodingSession WHERE Id = @Id";
        await using var connection = new SqlConnection(_connectionString);

        var command = new CommandDefinition(sql, parameters: new { id });

        var rowsAffected = await connection.ExecuteAsync(command);
        //ExecuteAsync is what you use when you're changing records (with UPDATE, DELETE, etc.)
        if (rowsAffected > 1) throw new InvalidOperationException($"Expected at most 1 row deleted for CodingSession {id}, but got {rowsAffected}.");
        return rowsAffected == 1;
    }
}

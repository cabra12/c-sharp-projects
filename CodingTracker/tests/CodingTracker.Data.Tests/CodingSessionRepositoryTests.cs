namespace CodingTracker.Data.Tests;

using System.Data;
using Microsoft.Data.SqlClient;
using CodingTracker.Domain;
using CodingTracker.Data;
using Xunit;
using System.Globalization;

public class CodingSessionRepositoryTests
{
    private const string ConnectionStringEnvVar = "CODINGTRACKER_TEST_CONNECTION_STRING";

    [Theory]
    [InlineData(null, typeof(ArgumentNullException))]
    [InlineData("", typeof(ArgumentException))]
    [InlineData("    ", typeof(ArgumentException))]
    public void CodingSessionRepositoryTests_Constructor_EmptyNull(string? invalidConnectionString, Type expectedExceptionType)
    {
        Exception exception = Assert.Throws(expectedExceptionType, () => new CodingSessionRepository(invalidConnectionString!));
        //the ! after this means "trust me, treat this as non null", null supression operator

        ArgumentException argException = Assert.IsType<ArgumentException>(exception, exactMatch: false);
        //Assert.IsType<ArgumentException>(...) -- verifies the runtime type of exception, if it works it returns the object as ArgumentException
        //exactMatch: false -- subclasses like ArgumentNullException and ArgumentOutOfRangeException will pass

        Assert.Equal("connectionString", argException.ParamName);
        //verifies the thrown exception actually blames connectionString
    }

    private static string? ResolveConnectionString()
    {
        string? envValue = Environment.GetEnvironmentVariable(ConnectionStringEnvVar);
        if (!string.IsNullOrWhiteSpace(envValue))
        {
            return envValue;
        }

        DirectoryInfo? dir = new(AppContext.BaseDirectory);
        while (dir is not null)
        {
            string envPath = Path.Combine(dir.FullName, ".env");
            if (File.Exists(envPath))
            {
                foreach (string rawLine in File.ReadAllLines(envPath))
                {
                    string line = rawLine.Trim();
                    if (line.Length == 0 || line.StartsWith('#'))
                    {
                        continue;
                    }

                    const string prefix = $"{ConnectionStringEnvVar}=";
                    if (line.StartsWith(prefix, StringComparison.Ordinal))
                    {
                        return line[prefix.Length..].Trim().Trim('\'', '"');
                    }
                }
            }

            dir = dir.Parent;
        }

        return null;
    }

    private static async Task<int> InsertSessionAsync(string connectionString, DateTimeOffset startTime, DateTimeOffset endTime)
    {
        await using SqlConnection connection = new(connectionString);
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO CodingSession (StartTime, EndTime)
            OUTPUT INSERTED.Id
            VALUES (@StartTime, @EndTime);
            """;

        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@StartTime", SqlDbType.DateTimeOffset).Value = startTime;
        command.Parameters.Add("@EndTime", SqlDbType.DateTimeOffset).Value = endTime;

        object? scalar = await command.ExecuteScalarAsync();
        return Convert.ToInt32(scalar);
    }

    private static async Task DeleteSessionAsync(string connectionString, int id)
    {
        await using SqlConnection connection = new(connectionString);
        await connection.OpenAsync();

        const string sql = "DELETE FROM CodingSession WHERE Id = @Id;";
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await command.ExecuteNonQueryAsync();
    }

    private static async Task DeleteSessionSafeAsync(string connectionString, int id)
    {
        try
        {
            await DeleteSessionAsync(connectionString, id);
        }
        catch (SqlException exception)
        {
            Console.WriteLine($"Cleanup skipped for CodingSession id#{id}: {exception.Message}");
        }
    }

    private static DateTimeOffset ParseDate(string dateStr)
    {
        return DateTimeOffset.Parse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
    }

    [Fact]
    [Trait("Category", "Integration")] //assigning this test as an integration test (Category = Integration)
    public async Task GetByIdAsync_MissingId_ReturnsNull()
    {
        string? connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString)) return;

        CodingSessionRepository repository = new CodingSessionRepository(connectionString);

        CodingSession? session = await repository.GetByIdAsync(id: -999_999);

        Assert.Null(session);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetByIdAsync_ExistingRow_ReturnsValue_HappyPath()
    {
        string? connectionString = ResolveConnectionString();

        if (string.IsNullOrWhiteSpace(connectionString)) return;

        DateTimeOffset start = new DateTimeOffset(2026, 5, 10, 8, 0, 0, TimeSpan.FromHours(-4));
        DateTimeOffset end = new DateTimeOffset(2026, 5, 10, 10, 30, 0, TimeSpan.FromHours(-4));

        int insertedId = await InsertSessionAsync(connectionString, start, end);

        try
        {
            CodingSessionRepository repository = new CodingSessionRepository(connectionString);
            CodingSession? session = await repository.GetByIdAsync(insertedId);

            Assert.NotNull(session);
            Assert.Equal(insertedId, session.Id);
            Assert.Equal(start.ToUniversalTime(), session.StartTime.ToUniversalTime());
            Assert.Equal(end.ToUniversalTime(), session.EndTime.ToUniversalTime());
        }
        finally
        {
            await DeleteSessionSafeAsync(connectionString, insertedId);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetAllAsync_WhenTableIsEmpty_ReturnsEmptyList()
    {
        string? connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString)) return;

        CodingSessionRepository repository = new CodingSessionRepository(connectionString);
        IReadOnlyList<CodingSession> result = await repository.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetAllAsync_MultipleSessions_HappyPath()
    {
        string? connectionString = ResolveConnectionString();

        if (string.IsNullOrWhiteSpace(connectionString)) return;

        DateTimeOffset earliestStart = new(2026, 5, 10, 7, 0, 0, TimeSpan.FromHours(-4));
        DateTimeOffset middleStart = new(2026, 5, 10, 9, 0, 0, TimeSpan.FromHours(-4));
        DateTimeOffset latestStart = new(2026, 5, 10, 11, 0, 0, TimeSpan.FromHours(-4));

        int id1 = await InsertSessionAsync(connectionString, earliestStart, earliestStart.AddHours(1));
        int id2 = await InsertSessionAsync(connectionString, latestStart, latestStart.AddHours(1));
        int id3 = await InsertSessionAsync(connectionString, middleStart, middleStart.AddHours(1));

        try
        {
            CodingSessionRepository repository = new CodingSessionRepository(connectionString);
            IReadOnlyCollection<CodingSession> sessions = await repository.GetAllAsync();

            List<CodingSession> inserted = sessions.Where(s => s.Id == id1 || s.Id == id2 || s.Id == id3).ToList();
            Assert.Equal(3, inserted.Count);
            Assert.Equal(id2, inserted[0].Id);
            Assert.Equal(id1, inserted[^1].Id); //^1 is the last element
            Assert.Equal(id3, inserted[1].Id);

        }
        finally
        {
            foreach (int id in new[] { id1, id2, id3 }) //initalizes an array with these id variables
            {
                await DeleteSessionSafeAsync(connectionString, id);
            }
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetAllAsync_CorruptRow_ThrowsInvalidOperationException()
    {
        string? connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString)) return;
        DateTimeOffset start = new(2026, 5, 10, 10, 0, 0, TimeSpan.FromHours(-4)); //end < start
        DateTimeOffset invalidEnd = new(2026, 5, 10, 9, 0, 0, TimeSpan.FromHours(-4));

        int corruptId = await InsertSessionAsync(connectionString, start, invalidEnd);

        try
        {
            CodingSessionRepository repository = new(connectionString);
            InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.GetAllAsync());

            Assert.Contains(corruptId.ToString(), exception.Message);
        }
        finally
        {
            await DeleteSessionSafeAsync(connectionString, corruptId);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task AddAsync_NullSession_ThrowsArgumentNullException()
    {
        CodingSessionRepository repository = new CodingSessionRepository(ResolveConnectionString() ?? "Server=localhost,1433;Database=CodingTracker;User Id=sa;Password=dummy;");

        await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null!));
    }

    [Theory]
    [Trait("Category", "Integration")]
    [InlineData("2026-12-29T10:00:00Z", "2026-12-29T12:30:00Z")]
    public async Task AddAsync_PositiveId_HappyPath(string startStr, string endStr)
    {
        string? connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString)) return;

        DateTimeOffset startTime = ParseDate(startStr);
        DateTimeOffset endTime = ParseDate(endStr);

        bool isSession = CodingSession.TryCreate(startTime, endTime, out CodingSession? result, out string error);
        Assert.True(isSession, error); //if isSession is false, error message comes up to help here
        Assert.Empty(error);
        Assert.NotNull(result);

        CodingSessionRepository repository = new CodingSessionRepository(connectionString);
        int insertedId = 0;

        try
        {
            insertedId = await repository.AddAsync(result);

            Assert.True(insertedId > 0);

            CodingSession? checkIfPersisted = await repository.GetByIdAsync(insertedId);

            Assert.NotNull(checkIfPersisted);
            Assert.Equal(insertedId, checkIfPersisted.Id);
            Assert.Equal(startTime.ToUniversalTime(), checkIfPersisted.StartTime.ToUniversalTime());
            Assert.Equal(endTime.ToUniversalTime(), checkIfPersisted.EndTime.ToUniversalTime());

        }
        finally
        {
            if (insertedId > 0)
            {
                await DeleteSessionSafeAsync(connectionString, insertedId);
            }
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpdateAsync_NullSession_ThrowsArgumentNullException()
    {
        CodingSessionRepository repository = new CodingSessionRepository(ResolveConnectionString() ?? "Server=localhost,1433;Database=CodingTracker;User Id=sa;Password=dummy;");

        await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null!));
    }

    [Theory]
    [Trait("Category", "Integration")]
    // [InlineData("2026-12-29T10:00:00Z", "2026-12-29T12:30:00Z")]
    [InlineData("2026-12-29T10:00:00-05:00", "2026-12-29T16:00:00+00:00")]
    public async Task UpdateAsync_PositiveId_ReturnsTrueAndPreservesRow(string startStr, string endStr)
    {
        string? connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString)) return;

        DateTimeOffset initialStart = ParseDate(startStr);
        DateTimeOffset initialEnd = ParseDate(endStr);

        int insertedId = await InsertSessionAsync(connectionString, initialStart, initialEnd);

        DateTimeOffset updatedStart = ParseDate("2026-12-29T10:00:00Z");
        DateTimeOffset updatedEnd = ParseDate("2026-12-29T12:30:00Z");

        bool rehydrated = CodingSession.TryRehydrate(
            insertedId,
            updatedStart,
            updatedEnd,
            out CodingSession? updatedSession,
            out string error);

        Assert.True(rehydrated, error);
        Assert.NotNull(updatedSession);

        CodingSessionRepository repository = new(connectionString);

        try
        {
            bool isUpdated = await repository.UpdateAsync(updatedSession);
            Assert.True(isUpdated);

            CodingSession? persisted = await repository.GetByIdAsync(insertedId);
            Assert.NotNull(persisted);
            Assert.Equal(insertedId, persisted.Id);
            Assert.Equal(updatedStart.ToUniversalTime(), persisted.StartTime.ToUniversalTime());
            Assert.Equal(updatedEnd.ToUniversalTime(), persisted.EndTime.ToUniversalTime());
        }
        finally
        {
            await DeleteSessionSafeAsync(connectionString, insertedId);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DeleteAsync_MissingId_ReturnsFalse()
    {
        string? connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString)) return;

        CodingSessionRepository repository = new CodingSessionRepository(connectionString);

        bool isDeleted = await repository.DeleteAsync(id: -999_999);

        Assert.False(isDeleted);
    }

    [Theory]
    [Trait("Category", "Integration")]
    [InlineData("2026-12-29T10:00:00Z", "2026-12-29T12:30:00Z")]
    public async Task DeleteAsync_ExistingRow_ReturnsTrue_HappyPath(string startStr, string endStr)
    {
        string? connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString)) return;

        DateTimeOffset startTime = ParseDate(startStr);
        DateTimeOffset endTime = ParseDate(endStr);

        int insertedId = await InsertSessionAsync(connectionString, startTime, endTime);

        try
        {
            CodingSessionRepository repository = new CodingSessionRepository(connectionString);
            bool isDeleted = await repository.DeleteAsync(insertedId);

            Assert.True(isDeleted);
            Assert.Null(await repository.GetByIdAsync(insertedId));
        }
        finally
        {
            await DeleteSessionSafeAsync(connectionString, insertedId);
        }
    }
}

namespace CodingTracker.Domain.Tests;

using System.Globalization;
using CodingTracker.Domain;
using Xunit;

public class CodingSessionTests
{
    [Theory]
    [InlineData("2026-12-29T10:00:00Z", "2026-12-29T12:30:00Z", 150)]
    [InlineData("2026-12-29T10:00:00-05:00", "2026-12-29T16:00:00+00:00", 60)]
    public void TryCreate_ValidRange_CalculatesExpectedDuration_HappyPath(string startStr, string endStr, double expectedMinutes)
    {
        DateTimeOffset startTime = DateTimeOffset.Parse(startStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        DateTimeOffset endTime = DateTimeOffset.Parse(endStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        bool isSession = CodingSession.TryCreate(startTime, endTime, out CodingSession? result, out string error);

        Assert.True(isSession);
        Assert.NotNull(result);
        Assert.Equal(result.StartTime, startTime);
        Assert.Equal(result.EndTime, endTime);

        Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), result.Duration);
    }

    [Theory]
    [InlineData("2026-12-29T12:30:00Z", "2026-12-29T10:00:00Z")]              // end before start (UTC)
    [InlineData("2026-12-29T17:00:00+00:00", "2026-12-29T10:00:00-05:00")] // 17:00Z > 15:00Z (cross-offset)
    [InlineData("2026-12-29T10:00:00Z", "2026-12-29T10:00:00Z")]            // equal start and end
    public void TryCreate_InvalidRange_ReturnsFalseAndError_SadPath(string startStr, string endStr)
    {
        DateTimeOffset startTime = DateTimeOffset.Parse(startStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        DateTimeOffset endTime = DateTimeOffset.Parse(endStr, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        bool isSession = CodingSession.TryCreate(startTime, endTime, out CodingSession? result, out string error);
        string expectedErrorString = "Start time cannot be after or equal to end time.";

        Assert.False(isSession);
        Assert.Equal(expectedErrorString, error);
        //format Assert.Equal(expected, actual)
        Assert.Null(result);
    }



}

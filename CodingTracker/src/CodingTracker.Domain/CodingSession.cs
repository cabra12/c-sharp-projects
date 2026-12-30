using System.Diagnostics.CodeAnalysis;

namespace CodingTracker.Domain;

public class CodingSession
{
    public int Id { get; private set; }
    public DateTimeOffset StartTime { get; private set; }
    public DateTimeOffset EndTime { get; private set; }
    public TimeSpan Duration => CalculateDuration(StartTime, EndTime);

    public static TimeSpan CalculateDuration(DateTimeOffset startTimeInput, DateTimeOffset endTimeInput) => endTimeInput - startTimeInput;

    private CodingSession(int id, DateTimeOffset startTimeInput, DateTimeOffset endTimeInput)
    {
        Id = id;
        StartTime = startTimeInput;
        EndTime = endTimeInput;
    }

    public static bool TryCreate(DateTimeOffset startTimeInput, DateTimeOffset endTimeInput, out CodingSession? result, out string error) => TryBuild(id: 0, requirePositiveId: false, startTimeInput, endTimeInput, out result, out error);

    internal static bool TryRehydrate(int id, DateTimeOffset startTimeInput, DateTimeOffset endTimeInput, [NotNullWhen(true)] out CodingSession? result, out string error) => TryBuild(id, requirePositiveId: true, startTimeInput, endTimeInput, out result, out error);
    //[NotNullWhen(true)] to a parameter tells compiler that the parameter is guaranteed not to be null whenver the method returns true

    private static bool TryBuild(int id, bool requirePositiveId, DateTimeOffset startTimeInput, DateTimeOffset endTimeInput, out CodingSession? result, out string error)
    {
        if (requirePositiveId && id <= 0)
        {
            result = null;
            error = "Persisted session Id must be greater than zero.";
            return false;
        }

        if (startTimeInput >= endTimeInput)
        {
            result = null;
            error = "Start time cannot be after or equal to end time.";
            return false;
        }

        result = new CodingSession(id, startTimeInput, endTimeInput);
        error = string.Empty;
        return true;
    }

}

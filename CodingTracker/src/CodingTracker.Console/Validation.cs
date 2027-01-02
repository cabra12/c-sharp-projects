using System.Globalization;

namespace CodingTracker.Console;

public class Validation
{
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm zzz";
    //zzz is hours and minutes offset from UTC

    public static bool TryGetEmptyInputError(string? input, out string error)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            error = "Input cannot be empty or filled with only whitespace.";
            return true;
        }

        error = string.Empty;
        return false;
    }

    public static bool TryParseDateTime(string? input, out DateTimeOffset result, out string error)
    {
        result = default;
        //default is a keyword used primarily to get the initial fallback value of a data type
        error = string.Empty;

        if (TryGetEmptyInputError(input, out string emptyError))
        {
            error = emptyError;
            return false;
        }

        bool isCorrectFormat = DateTimeOffset.TryParseExact(input, DateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        //TryParseExact returns a bool

        if (isCorrectFormat) return true;

        error = $"Date time is not in the correct format. Correct format: {DateTimeFormat}";
        return false;
    }

    public static bool TryParseSessionId(string? input, out int id, out string error)
    {
        id = 0;
        error = string.Empty;

        if (TryGetEmptyInputError(input, out string emptyError))
        {
            error = emptyError;
            return false;
        }

        if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out id) && id > 0) return true;

        error = "Input must be a positive whole number greater than 0.";
        id = 0;
        return false;
    }
}

namespace MathGame.Domain;
//Input Rules
public class Rules
{
    // public static bool IsInInclusiveRange(int value, int min, int max)
    // {
    //     return value >= min && value <= max;
    // }

    public static int GenerateRandomNum(int min, int max)
    {
        return Random.Shared.Next(min, max);
    }
}

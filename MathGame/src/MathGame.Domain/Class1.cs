namespace MathGame.Domain;
//Input Rules
public class Class1
{
    public static bool IsInInclusiveRange(int value, int min, int max)
    {
        return value >= min && value <= max;
    }

    //equivalent concise single line shorthand:
    //public static bool IsInInclusiveRange(int value, int min, int max) => value >= min && value <= max;

    public static int GenerateRandomNum()
    {
        return Random.Shared.Next(1, 101);
    }
}

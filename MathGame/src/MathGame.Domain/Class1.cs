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

    public static bool IsCorrectAnswer(int num1, int num2, string operation, int userInput)
    {
        int trueResult = operation switch
        {
            "+" => num1 + num2,
            "-" => num1 - num2,
            "*" => num1 * num2,
            "/" => num1 / num2,
            _ => 0
        };

        return trueResult == userInput;
    }

    public static (int, int) GenerateNums(string operation)
    {
        int firstNum = 0, secondNum = 0;

        if (operation == "+" || operation == "-" || operation == "*")
        {
            firstNum = Rules.GenerateRandomNum(1, 101);
            secondNum = Rules.GenerateRandomNum(1, 101);
        }
        else if (operation == "/")
        {
            while (firstNum == 0 || firstNum > 100)
            {
                int numDiv = Rules.GenerateRandomNum(1, 13);
                secondNum = Rules.GenerateRandomNum(1, 13);
                firstNum = numDiv * secondNum;
            }
        }

        return (firstNum, secondNum);
    }
}



using MathGame.Domain;

int min = 0;
int max = 100;
string? rawOptionInput = "";
string[] validOptions = ["a", "s", "m", "d"];
int score = 0;

Console.WriteLine("Welcome to the Math Game...");
Console.WriteLine("---------------------------\n");
Console.WriteLine("INFO: If you are wanting to do a division operation, the first number you enter must be the larger number");

for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"Question {i + 1}");
    int num1 = PromptIntInRange($"Type a whole number from {min} to {max}, and then press Enter", min, max);
    int num2 = PromptIntInRange($"Type another whole number from {min} to {max}, and then press Enter", min, max);

    while (!validOptions.Contains(rawOptionInput))
    {
        Console.WriteLine("Choose an option from the following list:");
        Console.WriteLine("\ta - Add");
        Console.WriteLine("\ts - Subtract");
        Console.WriteLine("\tm - Multiply");
        Console.WriteLine("\td - Divide");
        Console.Write("Your option?: ");
        rawOptionInput = Console.ReadLine();

        if (!validOptions.Contains(rawOptionInput))
        {
            Console.WriteLine("Incorrect option");
        }
    }

    switch (rawOptionInput)
    {
        case "a" or "A":
            TakeAnswer(num1, num2, "+", score);
            break;
        case "s" or "S":
        case "m" or "M":
        case "d" or "D":
        default:
            Console.WriteLine("Invalid Input.");
            break;

    }
    
}

static int PromptIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.WriteLine(prompt);
        string? rawInput = Console.ReadLine();

        if (!int.TryParse(rawInput, out int value))
        {
            Console.WriteLine("Please enter a whole number.");
            continue;
        }

        if (!Class1.IsInInclusiveRange(value, min, max))
        {
            Console.WriteLine($"Please enter a whole number between {min} and {max}.");
            continue;
        }

        return value;
    }
}

static int TakeAnswer(int num1, int num2, string symbol, int score)
{
    while (true)
    {
        Console.WriteLine($"What is {num1} {symbol} {num2}?");
        string? rawAnswer = Console.ReadLine();
        if (!int.TryParse(rawAnswer, out int numUserAnswer))
        {
            Console.WriteLine("Please enter a valid number");
            continue;
        }

        int trueAnswer = GetTrueAnswer(symbol, num1, num2);
        return score = CheckAnswer(numUserAnswer, trueAnswer, score);
    }

}

static int GetTrueAnswer(string symbol, int num1, int num2)
{
    int trueAnswer = symbol switch
    {
        "+" => num1 + num2,
        "-" => num1 - num2,
        "*" => num1 * num2,
        "/" => num1 / num2,
        _ => throw new InvalidOperationException($"Unknown operator: {symbol}")
    };

    return trueAnswer;

}

static int CheckAnswer(int numUserAnswer, int trueAnswer, int score)
{
    if (numUserAnswer == trueAnswer)
    {
        score++;
        Console.WriteLine("That's correct! Next Question...");
    }
    else
    {
        Console.WriteLine("Sorry. That was incorrect. Let's move on the the next question...");
    }

    return score;
}

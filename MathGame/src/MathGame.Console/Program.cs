using MathGame.Domain;

var historyOfScores = new List<string>();

Console.WriteLine("Welcome to the Math Game...");
Console.WriteLine("---------------------------\n");

while (true)
{
    Console.WriteLine("Which would you like to do?");
    Console.WriteLine("\ta - Add");
    Console.WriteLine("\ts - Subtract");
    Console.WriteLine("\tm - Multiply");
    Console.WriteLine("\td - Divide");
    Console.WriteLine("\th - View History");
    Console.WriteLine("\tq - Quit");
    Console.Write("Your option? ");
    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
    Console.WriteLine(keyInfo.KeyChar);

    switch (keyInfo.Key)
    {
        case ConsoleKey.A:
            GetQuestionsAndScore("+");
            break;
        case ConsoleKey.S:
            GetQuestionsAndScore("-");
            break;
        case ConsoleKey.M:
            GetQuestionsAndScore("*");
            break;
        case ConsoleKey.D:
            GetQuestionsAndScore("/");
            break;
        case ConsoleKey.H:
            PrintHistory();
            break;
        case ConsoleKey.Q:
            Console.WriteLine("Quitting program...");
            return;
        default:
            Console.WriteLine("Invalid option");
            break;
    } 
}


void GetQuestionsAndScore(string mathSymbol)
{
    int userNumInput;
    int score = 0;

    for (int i = 1; i < 6; i++)
    {
        int num1 = 0, num2 = 0;

        if (mathSymbol == "+" || mathSymbol == "-" || mathSymbol == "*")
        {
            num1 = Rules.GenerateRandomNum(1, 101);
            num2 = Rules.GenerateRandomNum(1, 101);
        }
        else if (mathSymbol == "/")
        {
            while (num1 == 0 || num1 > 100)
            {
                int numDiv = Rules.GenerateRandomNum(1, 13);
                num2 = Rules.GenerateRandomNum(1, 13);
                num1 = numDiv * num2;
            }

        }

        Console.WriteLine(FindOperation(i, num1, num2, mathSymbol));
        string cleanUserInput = ReadFromConsole();

        while (!int.TryParse(cleanUserInput, out userNumInput))
        {
            Console.Write("Invalid number. Please try again: ");
            cleanUserInput = ReadFromConsole();
        }

        bool answer = IsCorrectAnswer(num1, num2, mathSymbol, userNumInput);
        score += ChangeScore(answer);
    }

    historyOfScores.Add($"{score}/5 | Mode: {mathSymbol}");
}

static string ReadFromConsole()
{
    string questionUserInput = Console.ReadLine() ?? "";
    return (questionUserInput ?? string.Empty).Trim().ToLowerInvariant();
}

static string FindOperation(int i, int num1, int num2, string operation)
{
    return operation switch
    {
        "+" => $"Question {i}: What is {num1} + {num2}",
        "-" => $"Question {i}: What is {num1} - {num2}",
        "*" => $"Question {i}: What is {num1} * {num2}",
        "/" => $"Question {i}: What is {num1} / {num2}",
        _ => "Incorrect symbol"
    };

}

static bool IsCorrectAnswer(int num1, int num2, string operation, int userInput)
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

static int ChangeScore(bool canUpdateScore)
{
    if (canUpdateScore)
    {

        Console.WriteLine("That's correct!");
        return 1;
    }
    else
    {
        Console.WriteLine("That's incorrect. Here's the next question...");
        return 0;
    }
}

void PrintHistory()
{
    if (historyOfScores.Count == 0)
    {
        Console.WriteLine("There are no past scores to display. Start a game!");
    }
    else
    {
        Console.WriteLine("Here's a list of past scores");
        Console.WriteLine("-----------------------------");
        for (int i = 0; i < historyOfScores.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {historyOfScores[i]}");
        }     
    }

}

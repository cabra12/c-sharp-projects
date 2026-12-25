using MathGame.Domain;

var historyOfScores = new List<string>();
string? mode = null;
int? roundScore = null;


Console.WriteLine("Welcome to the Math Game...");
Console.WriteLine("---------------------------\n");

while (true)
{
    mode = null;
    roundScore = null;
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
            roundScore = GetQuestionsAndScore("+");
            mode = "Addition";
            break;
        case ConsoleKey.S:
            roundScore = GetQuestionsAndScore("-");
            mode = "Subtraction";
            break;
        case ConsoleKey.M:
            roundScore = GetQuestionsAndScore("*");
            mode = "Multiplication";
            break;
        case ConsoleKey.D:
            roundScore = GetQuestionsAndScore("/");
            mode = "Division";
            break;
        case ConsoleKey.H:
            PrintHistory();
            break;
        case ConsoleKey.Q:
            Console.WriteLine("Quitting program...");
            return;
        default:
            Console.WriteLine("\n***Invalid option***\n");
            break;
    }

    if (mode is not null && roundScore is not null)
    {
        historyOfScores.Add($"{roundScore}/5 | Mode: {mode}");
        Console.WriteLine($"\nRound finished: {roundScore}/5\n");
    }
}


int GetQuestionsAndScore(string mathSymbol)
{
    int userNumInput;
    int score = 0;

    for (int i = 1; i < 6; i++)
    {
        (int num1, int num2) = Rules.GenerateNums(mathSymbol);

        Console.WriteLine("\nMATH QUIZ");
        Console.Write(FindOperation(i, num1, num2, mathSymbol));
        string cleanUserInput = ReadFromConsole();

        userNumInput = ValidateIfNum(cleanUserInput);

        bool answer = Rules.IsCorrectAnswer(num1, num2, mathSymbol, userNumInput);
        score += ChangeScore(answer);
    }

    return score;
}

static int ValidateIfNum(string cleanedInput)
{
    int numInput; 
    while (!int.TryParse(cleanedInput, out numInput))
    {
        Console.Write("Invalid input. Please try again: ");
        cleanedInput = ReadFromConsole();
    }

    return numInput;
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
        "+" => $"Question {i}: What is {num1} + {num2}?: ",
        "-" => $"Question {i}: What is {num1} - {num2}?: ",
        "*" => $"Question {i}: What is {num1} * {num2}?: ",
        "/" => $"Question {i}: What is {num1} / {num2}?: ",
        _ => "Incorrect symbol"
    };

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
        Console.WriteLine("That's incorrect.");
        return 0;
    }
}

void PrintHistory()
{
    if (historyOfScores.Count == 0)
    {
        Console.WriteLine("\nThere are no past scores to display. Start a game!");
    }
    else
    {
        Console.WriteLine("\nHere's a list of past scores");
        Console.WriteLine("-----------------------------");
        for (int i = 0; i < historyOfScores.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {historyOfScores[i]}");
        }
        Console.WriteLine();     
    }

}

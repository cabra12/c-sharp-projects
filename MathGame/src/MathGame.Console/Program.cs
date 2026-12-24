using MathGame.Domain;

int min = 0;
int max = 100;
string rawOptionInput = "";
string[] validOptions = ["a", "s", "m", "d"];
int score = 0;

Console.WriteLine("Welcome to the Math Game...");
Console.WriteLine("---------------------------\n");
Console.WriteLine("INFO: If you are wanting to do a division operation, the first number you enter must be the larger number");
Console.WriteLine("Which would you like to do?");
Console.WriteLine("\ta - Add");
Console.WriteLine("\ts - Subtract");
Console.WriteLine("\tm - Multiply");
Console.WriteLine("\td - Divide");
Console.WriteLine("\th - View History");
Console.WriteLine("\tq - Quit");
Console.Write("Your option? ");
rawOptionInput = Console.ReadLine() ?? "";
string cleanInput = CleanInput(rawOptionInput);

switch (cleanInput)
{
    "a" => ,
    "s" => ,
    "m" => ,
    "d" => ,
    "h" => ,
    "q" => ,
    _ => "Incorrect option"
};

static void Operation()
{
    for (int i = 1; i < 6; i++)
    {
        int num1 = Class1.GenerateRandomNum();
        int num2 = Class1.GenerateRandomNum();
        Console.WriteLine($"Question {i}: What is {num1} + {num2}?");
        string questionUserInput = Console.ReadLine() ?? "";
        string cleanUserInput = CleanInput(questionUserInput);

    }
}

static string CleanInput(string? rawInput)
{
    return (rawInput ?? string.Empty).Trim().ToLowerInvariant();
}


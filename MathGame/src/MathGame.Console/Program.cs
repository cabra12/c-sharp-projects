using MathGame.Domain;

int min = 0;
int max = 100;

Console.WriteLine("Welcome to the Math Game...");
Console.WriteLine("---------------------------\n");

PromptIntInRange($"Type a whole number from {min} to {max}, and then press Enter", min, max);
PromptIntInRange($"Type another whole number from {min} to {max}, and then press Enter", min, max);


Console.WriteLine("Choose an option from the following list:");
Console.WriteLine("\ta - Add");
Console.WriteLine("\ts - Subtract");
Console.WriteLine("\tm - Multiply");
Console.WriteLine("\td - Divide");
Console.Write("Your option?: ");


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

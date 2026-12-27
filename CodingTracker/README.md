use this for Console
if (CodingSession.TryCreate(start, end, out CodingSession? newCodingSession, out string errorMessage))
{
     SaveToDatabase(newCodingSession!);
}
else
{
     Console.WriteLine(errorMessage);
}
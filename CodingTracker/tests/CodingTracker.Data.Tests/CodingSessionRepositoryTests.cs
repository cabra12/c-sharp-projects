namespace CodingTracker.Data.Tests;
using CodingTracker.Domain;
using CodingTracker.Data;
using Xunit;

public class CodingSessionRepositoryTests
{
    [Theory]
    [InlineData(null, typeof(ArgumentNullException))]
    [InlineData("", typeof(ArgumentException))]
    [InlineData("    ", typeof(ArgumentException))]
    public void CodingSessionRepositoryTests_Constructor_EmptyNull(string? invalidConnectionString, Type expectedExceptionType)
    {
        Exception exception = Assert.Throws(expectedExceptionType, () => new CodingSessionRepository(invalidConnectionString!));
        //the ! after this means "trust me, treat this as non null", null supression operator

        ArgumentException argException = Assert.IsType<ArgumentException>(exception, exactMatch: false);
        //Assert.IsType<ArgumentException>(...) -- verifies the runtime type of exception, if it works it returns the object as ArgumentException
        //exactMatch: false -- subclasses like ArgumentNullException and ArgumentOutOfRangeException will pass
        Assert.Equal("connectionString", argException.ParamName);
        //verifies the thrown exception actually blames connectionString
    }
}

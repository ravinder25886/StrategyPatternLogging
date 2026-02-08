
namespace StrategyPattern.API.Strategies;

public class ConsoleLoggerService : ILoggerStrategyServcie
{
 
    public string Name => "console";

    public Task LogAsync(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            throw new ArgumentNullException("message");
        }
        Console.WriteLine(
           $"[{DateTime.UtcNow}]{message}"
       );
        return Task.CompletedTask;
    }
}

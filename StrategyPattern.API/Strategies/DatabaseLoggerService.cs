namespace StrategyPattern.API.Strategies;

public class DatabaseLoggerService : ILoggerStrategyServcie
{
    public string Name => "db";
    // In a real implementation, this would interact with a database context to save logs.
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

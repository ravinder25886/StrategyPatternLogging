namespace StrategyPattern.API.Strategies;

public class FileLoggerService: ILoggerStrategyServcie
{
    public string Name => "file";
    private readonly string _filePath = "logs.txt";

    public Task LogAsync(string message)
    {

        if (string.IsNullOrEmpty(message))
        {
           throw new ArgumentNullException("message");
        }
        File.AppendAllText(_filePath, message + Environment.NewLine);
   
       return Task.CompletedTask;
    }
}

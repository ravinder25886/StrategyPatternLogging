namespace StrategyPattern.API.Strategies;

public interface ILoggerStrategyServcie
{
    public string Name { get; }
    public Task LogAsync(string message);
}

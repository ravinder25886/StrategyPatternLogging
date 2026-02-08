using StrategyPattern.API.Strategies;

namespace StrategyPattern.API.Factory;

public class LoggerResolver(IEnumerable<ILoggerStrategyServcie> loggers)
{
    private readonly IEnumerable<ILoggerStrategyServcie> _loggers = loggers ?? throw new ArgumentNullException(nameof(loggers));

    public ILoggerStrategyServcie Resolve(string name)
    {
        var logger = _loggers.FirstOrDefault(l => l.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        return logger ?? throw new NotSupportedException($"Logger '{name}' not supported");
    }
}


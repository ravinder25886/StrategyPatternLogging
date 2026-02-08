using Microsoft.AspNetCore.Mvc;

using StrategyPattern.API.Factory;
namespace StrategyPattern.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LogController(LoggerResolver resolver) : ControllerBase
{
    private readonly LoggerResolver _resolver=resolver;
     
    [HttpPost]
    public IActionResult Log(string message, string logger)
    {
        var strategy = _resolver.Resolve(logger);
        strategy.LogAsync(message);
        return Ok("Logged successfully");
    }
}

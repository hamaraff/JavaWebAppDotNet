namespace WebApp.Services;

public class HelloWorldService
{
    private readonly ILogger<HelloWorldService> _logger;

    public HelloWorldService(ILogger<HelloWorldService> logger)
    {
        _logger = logger;
    }

    public string GetDesc()
    {
        _logger.LogDebug("GetDesc() is executed!");
        return ".NET + ASP.NET Core MVC + Jenkins + Docker Example";
    }

    public string GetTitle(string? name)
    {
        _logger.LogDebug("GetTitle() is executed! name : {Name}", name);

        if (string.IsNullOrWhiteSpace(name))
        {
            return "Hello Docker";
        }

        return $"Hello {name}";
    }
}
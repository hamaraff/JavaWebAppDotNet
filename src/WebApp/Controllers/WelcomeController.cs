using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers;

public class WelcomeController : Controller
{
    private readonly ILogger<WelcomeController> _logger;
    private readonly HelloWorldService _helloWorldService;

    public WelcomeController(ILogger<WelcomeController> logger, HelloWorldService helloWorldService)
    {
        _logger = logger;
        _helloWorldService = helloWorldService;
    }

    [HttpGet("/")]
    public IActionResult Index()
    {
        _logger.LogDebug("Index() is executed!");

        ViewData["Title"] = _helloWorldService.GetTitle(null);
        ViewData["Msg"] = _helloWorldService.GetDesc();

        return View();
    }

    [HttpGet("/hello/{*name}")]
    public IActionResult Hello(string? name)
    {
        _logger.LogDebug("Hello() is executed - name {Name}", name);

        ViewData["Title"] = _helloWorldService.GetTitle(name);
        ViewData["Msg"] = _helloWorldService.GetDesc();

        return View("Index");
    }
}
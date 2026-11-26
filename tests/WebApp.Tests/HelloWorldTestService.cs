using Microsoft.Extensions.Logging.Abstractions;
using WebApp.Services;
using Xunit;

namespace WebApp.Tests;

public class HelloWorldServiceTests
{
    private readonly HelloWorldService _service;

    public HelloWorldServiceTests()
    {
        var logger = NullLogger<HelloWorldService>.Instance;
        _service = new HelloWorldService(logger);
    }

    [Fact]
    public void GetDesc_ReturnsExpectedDescription()
    {
        var result = _service.GetDesc();
        Assert.Equal(".NET + ASP.NET Core MVC + Jenkins + Docker Example", result);
    }

    [Fact]
    public void GetTitle_WithNullOrWhitespace_ReturnsHelloDocker()
    {
        Assert.Equal("Hello Docker", _service.GetTitle(null));
        Assert.Equal("Hello Docker", _service.GetTitle(""));
        Assert.Equal("Hello Docker", _service.GetTitle("   "));
    }

    [Fact]
    public void GetTitle_WithName_ReturnsHelloName()
    {
        var result = _service.GetTitle("Mohamed");
        Assert.Equal("Hello Mohamed", result);
    }
}
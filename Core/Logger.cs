using NLog;
using OpenQA.Selenium.DevTools;

namespace selenium.Core;

public class Logger
{
    private readonly ILogger _logger;

    public Logger()
    {
        _logger = LogManager.GetCurrentClassLogger();
    }
}
using NLog;
using OpenQA.Selenium.BiDi.BrowsingContext;


namespace selenium.Core;

public class Logger
{
    private readonly ILogger _logger;

    public Logger(string name)
    {
        _logger = LogManager.GetLogger(name);
    }

    public void Info(string massage)
    {
        _logger.Info(massage);
    }


}
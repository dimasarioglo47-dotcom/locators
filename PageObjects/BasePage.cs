using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace JobSearchAutomation.Tests;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    private const int DefaultWaitSeconds = 10;
    public WebDriverWait Wait { get; }
    protected string BaseUrl { get; }

    protected BasePage(IWebDriver driver)

    {
        Driver = driver;
        driver.Manage().Window.Maximize();
        var config = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
        BaseUrl = config["BaseUrl"] ??
                  throw new InvalidOperationException("BaseUrl is not set");
        int waitSeconds = int.TryParse(config["Seconds"], out var result) ? result : DefaultWaitSeconds;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(waitSeconds));
        Wait.IgnoreExceptionTypes(
            typeof(StaleElementReferenceException),
            typeof(ElementClickInterceptedException));
    }

    public void CloseCookieBanner()
    {
        WaitForDisplayed(By.Id("onetrust-accept-btn-handler")).Click();
        Wait.Until(d => !d.FindElements(By.Id("onetrust-banner-sdk")).Any(e => e.Displayed));
    }

    public IWebElement WaitForDisplayed(By by)
    {
        var el = Wait.Until(d =>
        {
            return d.FindElements(by)
                .FirstOrDefault(e => e is { Displayed: true, Enabled: true });
        });

        return el ?? throw new WebDriverTimeoutException($"Element '{by}' was not displayed");
    }
}
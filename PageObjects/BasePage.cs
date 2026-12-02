using Microsoft.Extensions.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace JobSearchAutomation.Tests;

public abstract class BasePage
{
    //const
    private const string AppSettingsFileName = "appsettings.json";
    private const string BaseUrlKey = "BaseUrl";
    private const string WaitSecondsKey = "Seconds";
    private const int DefaultWaitSeconds = 10;

    protected readonly IWebDriver Driver;

    //locators
    private readonly By _acceptCookiesButton = By.Id("onetrust-accept-btn-handler");
    private readonly By _cookiesBanner = By.Id("onetrust-banner-sdk");
    protected WebDriverWait Wait { get; }
    protected string BaseUrl { get; }

    protected BasePage(IWebDriver driver)

    {
        Driver = driver;
        driver.Manage().Window.Maximize();
        var config = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(AppSettingsFileName, optional: false)
            .Build();
        BaseUrl = config[BaseUrlKey] ??
                  throw new InvalidOperationException("BaseUrl is not set");
        int waitSeconds = int.TryParse(config[WaitSecondsKey], out var result) ? result : DefaultWaitSeconds;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(waitSeconds));
        Wait.IgnoreExceptionTypes(
            typeof(ElementNotInteractableException));
    }

    public void CloseCookieBanner() 
    {
        WaitAndClick(_acceptCookiesButton);
        Wait.Until(d => !d.FindElements(_cookiesBanner).Any(e => e.Displayed));
        
    }


    protected void WaitAndClick(By by)
    {
        IWebElement el = WaitForDisplayedAndEnabled(by);
        Wait.Until(d =>
        {
            try
            {
                el.Click();
            }
            catch (StaleElementReferenceException)
            {
                el = WaitForDisplayedAndEnabled(by);
                return false;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }

            return true;
        });
    }
    protected IWebElement WaitForDisplayedAndEnabled(By by)
    {
        IWebElement el = Wait.Until(d =>
            d.FindElements(by)
                .FirstOrDefault(e => e is { Displayed: true, Enabled: true }));
        return el;

        
    }
}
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
    private const int Attempts = 2;
    
    //readonly
    private readonly TimeSpan _timeForSleepMicroSeconds = TimeSpan.FromMicroseconds(300);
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
        int counter = 0;

       while(true)
       {
           counter++;
            try
            {
                el.Click();
                return;
            }
            catch (StaleElementReferenceException) when(counter<Attempts)
            {
                el = WaitForDisplayedAndEnabled(by);

            }
            catch (ElementClickInterceptedException)when(counter<Attempts)
            {
                Thread.Sleep(_timeForSleepMicroSeconds);
                el = WaitForDisplayedAndEnabled(by);
            }
        }

    }

    protected IWebElement WaitForDisplayedAndEnabled(By by)
    {
        IWebElement el = Wait.Until(d =>
            d.FindElements(by)
                .FirstOrDefault(e => e is { Displayed: true, Enabled: true }));
        return el;

        
    }
}
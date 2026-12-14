using OpenQA.Selenium;
using selenium.Core;
using selenium.Core.WebDriver;

namespace selenium.PageObjects;

public abstract class BasePage
{
    
    protected WebDriverWrapper WebDriverWrapper { get; }
    protected Logger Logger { get; }
  

//locators
    private readonly By _acceptCookiesButton = By.Id("onetrust-accept-btn-handler");
    private readonly By _cookiesBanner = By.Id("onetrust-banner-sdk");
    

    
    protected BasePage(WebDriverWrapper webDriverWrapper)

    {
        
        WebDriverWrapper = webDriverWrapper;
        Logger = new Logger(GetType().Name);
    }

    public void CloseCookieBanner(Func<By,IWebElement> WaitForElement) 
    {
        
        WebDriverWrapper.Click(_acceptCookiesButton);
        WebDriverWrapper.WaitForElementToDisappear(_cookiesBanner);
        Logger.Info("Invoke method CloseCookieBanner");
        
    }
    public void CloseCookieBanner()
    { 
        CloseCookieBanner(WebDriverWrapper.WaitForElementToBePresent);
    }
}

  

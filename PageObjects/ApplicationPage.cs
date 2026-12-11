using NLog;
using OpenQA.Selenium;
using selenium.Core.WebDriver;

namespace selenium.PageObjects;

public sealed class ApplicationPage : BasePage
{
  
    //locators 
    private readonly By _applicationFormTitle = By.XPath("//h2[contains(text(),'Application')]");

    public ApplicationPage(WebDriverWrapper webDriverWrapper) : base(webDriverWrapper)
    {
        
    }

    public bool IsApplicationFormDisplayed(By by)
    {
        try
        {
            return WebDriverWrapper.WaitForElementToBePresent(by).Displayed;
        }
        catch (WebDriverTimeoutException)
        { 
            return false;
        }
    }
}
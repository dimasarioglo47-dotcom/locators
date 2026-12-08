using NLog;
using OpenQA.Selenium;

namespace selenium.PageObjects;

public class ApplicationPage : BasePage
{
  
    //locators 
    private readonly By _applicationFormTitle = By.XPath("//h2[contains(text(),'Application')]");

    public ApplicationPage(IWebDriver driver) : base(driver)
    {
        
    }

    public bool IsApplicationFormDisplayed()
    {
        try
        {
            return Wait.Until(d => d.FindElement(_applicationFormTitle)).Displayed;
        }
        catch (WebDriverTimeoutException)
        { 
            return false;
        }
    }
}
using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public class ApplicationPage : BasePage
{
    //locators 
    private By _applicationFormTitle = By.XPath("//h2[contains(text(),'Application')]");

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
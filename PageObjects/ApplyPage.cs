using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public class ApplicationPage : BasePage
{
    public ApplicationPage(IWebDriver driver) : base(driver)
    {
    }

    public bool IsApplicationFormDisplayed()
    {
        try
        {
            return Wait.Until(d => d.FindElement(By.XPath("//h2[contains(text(),'Application')]")).Displayed);
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }
}
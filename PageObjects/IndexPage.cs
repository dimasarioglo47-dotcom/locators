using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public class IndexPage : BasePage
{
    //locators
    private By careersBy = By.LinkText("Careers");

    public IndexPage(IWebDriver driver) : base(driver)
    {
    }

    public void Open() => Driver.Navigate().GoToUrl(BaseUrl);
    public void NavigateToCareers() => WaitForDisplayed(careersBy).Click();
}
using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public class CareersPage : BasePage
{
    private static readonly By ButtonStartYourSearch = By.PartialLinkText("START YOUR SEARCH");

    public CareersPage(IWebDriver driver) : base(driver: driver)
    {
    }

    public void NavigateToJobs() => WaitForDisplayed(ButtonStartYourSearch).Click();
}
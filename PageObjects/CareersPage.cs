using OpenQA.Selenium;
using selenium.PageObjects;

namespace JobSearchAutomation.Tests;

public sealed class CareersPage : BasePage
{
    //locators
    private static readonly By ButtonStartYourSearch = By.PartialLinkText("START YOUR SEARCH");

    public CareersPage(IWebDriver driver) : base(driver: driver)
    {
    }

    public JobsPage NavigateToJobs()
    {
        WaitAndClick(ButtonStartYourSearch);
        return new JobsPage(Driver);
    }
}
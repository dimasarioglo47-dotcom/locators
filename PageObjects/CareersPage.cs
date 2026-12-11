using OpenQA.Selenium;
using selenium.Core.WebDriver;
using selenium.PageObjects;

namespace JobSearchAutomation.Tests;

public sealed class CareersPage : BasePage
{
    //locators
    private static readonly By ButtonStartYourSearch = By.PartialLinkText("START YOUR SEARCH");

    public CareersPage(WebDriverWrapper webDriverWrapper) : base(webDriverWrapper)
    {
        
    }

    public JobsPage NavigateToJobs(By by)
    {
        WebDriverWrapper.Click(ButtonStartYourSearch);
        return new JobsPage(WebDriverWrapper);
    }
}
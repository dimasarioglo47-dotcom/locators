using OpenQA.Selenium;
using selenium.Core.WebDriver;
using selenium.PageObjects;

namespace JobSearchAutomation.Tests;

public sealed class CareersPage : BasePage
{
    //locators
    private static readonly By ButtonStartYourSearch = By.PartialLinkText("START YOUR SEARCH");

    public CareersPage(BrowserType  browserType) : base(browserType)
    {
        
    }

    public JobsPage NavigateToJobs()
    {
        WaitAndClick(ButtonStartYourSearch);
        return new JobsPage(BrowserType);
    }
}
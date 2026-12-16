using OpenQA.Selenium;
using selenium.Core.WebDriver;
using selenium.PageObjects;

namespace JobSearchAutomation.Tests;

public sealed class CareersPage(WebDriverWrapper webDriverWrapper) : BasePage(webDriverWrapper)
{
    //locators
    private static readonly By ButtonStartYourSearch = By.PartialLinkText("START YOUR SEARCH");

    public JobsPage NavigateToJobs()
    {
        WebDriverWrapper.Click(ButtonStartYourSearch);
        Logger.Info("Invoke NavigateToJobs");
        return new JobsPage(WebDriverWrapper);
    }
}
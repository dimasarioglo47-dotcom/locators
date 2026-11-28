using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public class IndexPage : BasePage
{
    public IndexPage(IWebDriver driver) : base(driver)
    {
    }

    public void Open() => Driver.Navigate().GoToUrl(BaseUrl);
}
using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public sealed class IndexPage : BasePage
{
    //locators
    private static readonly By LinkTextCareers = By.LinkText("Careers");


    public IndexPage(IWebDriver driver) : base(driver)
    {
    }

    public void Open() => Driver.Navigate().GoToUrl(BaseUrl);

    public CareersPage NavigateToCareers()
    {
        WaitForDisplayed(LinkTextCareers).Click();
        return new CareersPage(Driver);
    }
}
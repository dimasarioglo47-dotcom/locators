using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace JobSearchAutomation.Tests;

public sealed class IndexPage : BasePage
{
    //locators
    private static readonly By LinkTextCareers = By.LinkText("Careers");
    private static readonly By Footer = By.TagName("footer");

    private static readonly By LinkTextCodeOfEthicalConduct =
        By.XPath("//a[contains(.,'Code of Ethical Conduct (PDF)')]");


    public IndexPage(IWebDriver driver) : base(driver)
    {
    }

    public void Open() => Driver.Navigate().GoToUrl(BaseUrl);

    public CareersPage NavigateToCareers()
    {
        WaitAndClick(LinkTextCareers);
        return new CareersPage(Driver);
    }

    public IndexPage MoveToFooter()
    {
        IWebElement footer = WaitForDisplay(Footer);
        int CurrentY = 0;
        int PreviousY = -1;
        while (CurrentY != PreviousY)
        {
            PreviousY = CurrentY;
            new Actions(Driver).ScrollToElement(footer).Perform();
            CurrentY = footer.Location.Y;
        }

        return this;
    }

    public IndexPage ClickToLinkTextCodeOfEthicalConduct()
    {
        WaitAndClick(LinkTextCodeOfEthicalConduct);
        return this;
    }
}
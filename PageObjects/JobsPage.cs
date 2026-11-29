using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public sealed class JobsPage : BasePage
{
    private const string AriaExpandedAttribute = "aria-expanded";

    //locators 
    private readonly By _showTheList = By.CssSelector("[data-testid='country-dropdown'] .dropdown__control");
    private readonly By _inputCountry = By.CssSelector("input[aria-label='Choose your country']:not([disabled])");
    private readonly By _remotecheckbox = By.XPath("//label[contains(.,'Remote')]");

    public JobsPage(IWebDriver driver) : base(driver: driver)
    {
    }

    public void SelectCountry(string country)
    {
       WaitAndClick(_showTheList);
        var input = Wait.Until(webDriver =>
            {
                var el = webDriver.FindElement(_inputCountry);
                return el.GetDomAttribute(AriaExpandedAttribute) == "true" ? el : null;
            }
        );
        input.Clear();
        input.SendKeys(country);
        input.SendKeys(Keys.Enter);
    }
    public void RemoteCheckBox()
    {
        WaitAndClick(_remotecheckbox);
    }
}
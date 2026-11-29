using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public sealed class JobsPage : BasePage
{
    private const string AriaExpandedAttribute = "aria-expanded";

    //locators 
    private readonly By _showTheList = By.CssSelector("[data-testid='country-dropdown'] .dropdown__control");
    private readonly By _inputCountry = By.CssSelector("input[aria-label='Choose your country']:not([disabled])");

    public JobsPage(IWebDriver driver) : base(driver: driver)
    {
    }

    public void SelectCountry(string country)
    {
        var countryDropdown = WaitForDisplayed(_showTheList);
        countryDropdown.Click();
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
}
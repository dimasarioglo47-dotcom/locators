using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public sealed class JobsPage : BasePage
{
    public JobsPage(IWebDriver driver) : base(driver: driver)
    {
    }

    public void SelectCountry(string country)
    {
        var countryDropdown = WaitForDisplayed(By.CssSelector("[data-testid='country-dropdown']"));
        var control = countryDropdown.FindElement(By.ClassName("dropdown__control"));
        control.Click();
        var input = Wait.Until(webDriver =>
            {
                var el = webDriver.FindElement(
                    By.CssSelector("input[aria-label='Choose your country']:not([disabled])"));
                return el.GetAttribute("aria-expanded") == "true" ? el : null;
            }
        );
        input.Clear();
        input.SendKeys(country);
        input.SendKeys(Keys.Enter);
    }
}
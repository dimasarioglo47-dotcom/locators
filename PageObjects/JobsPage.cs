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

    public void ClickRemoteCheckbox()
    {
        WaitAndClick(_remotecheckbox);
    }

    public void InputProgramLanguage(string programLanguage)
    {
        Wait.Until(webDriver => webDriver.FindElement(By.CssSelector("[data-testid='search-input']")))
            .SendKeys(programLanguage);
    }

    public void ClickSubmit()
    {
        WaitAndClick(By.Name("submit_search_box_button"));
    }

    public void SelectLastJob()
    {
        WaitAndClick(By.XPath("(//a[@data-testid='job-card-link'])[last()]"));
    }

    public ApplicationPage ClickApply()
    {
        var apply = Wait.Until(d => d.FindElements(By.TagName("button"))
            .FirstOrDefault(b =>
                b.Text.Contains("apply", StringComparison.OrdinalIgnoreCase) &&
                b is { Displayed: true, Enabled: true }));
        apply.Click();
        return new ApplicationPage(Driver);
    }
}
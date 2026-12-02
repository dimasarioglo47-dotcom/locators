using OpenQA.Selenium;

namespace JobSearchAutomation.Tests;

public sealed class JobsPage : BasePage
{
    //const
    private const string AriaExpandedAttribute = "aria-expanded";

    private const string ApplyText = "apply";

    //locators 
    private readonly By _showTheList = By.CssSelector("[data-testid='country-dropdown'] .dropdown__control");
    private readonly By _countryInput = By.CssSelector("input[aria-label='Choose your country']:not([disabled])");
    private readonly By _remoteCheckbox = By.XPath("//label[contains(.,'Remote')]");
    private readonly By _languageInput = By.CssSelector("[data-testid='search-input']");
    private readonly By _submitSearchButton = By.Name("submit_search_box_button");
    private readonly By _lastJobCard = By.XPath("(//a[@data-testid='job-card-link'])[last()]");
    private readonly By _allButtons = By.TagName("button");

    public JobsPage(IWebDriver driver) : base(driver: driver)
    {
    }

    public JobsPage SelectCountry(string country)
    {
        WaitAndClick(_showTheList);
        var input = Wait.Until(webDriver =>
            {
                var el = webDriver.FindElement(_countryInput);
                return el.GetDomAttribute(AriaExpandedAttribute) == "true" ? el : null;
            }
        );
        input.Clear();
        input.SendKeys(country);
        input.SendKeys(Keys.Enter);
        return this;
    }

    public JobsPage ClickRemoteCheckbox()
    {
        WaitAndClick(_remoteCheckbox);
        return this;
    }

    public JobsPage InputProgramLanguage(string programLanguage)
    {
        Wait.Until(webDriver => webDriver.FindElement(_languageInput))
            .SendKeys(programLanguage);
        return this;
    }

    public JobsPage ClickSubmit()
    {
        WaitAndClick(_submitSearchButton);
        return this;
    }

    public JobsPage SelectLastJob()
    {
        WaitAndClick(_lastJobCard);
        return this;
    }

    public ApplicationPage ClickApply()
    {
        var apply = Wait.Until(d => d.FindElements(_allButtons)
            .FirstOrDefault(b =>
                b.Text.Contains(ApplyText, StringComparison.OrdinalIgnoreCase) &&
                b is { Displayed: true, Enabled: true }));
        apply.Click();
        return new ApplicationPage(Driver);
    }
}
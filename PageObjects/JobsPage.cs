using OpenQA.Selenium;
using selenium.Core.WebDriver;

namespace selenium.PageObjects;

public sealed class JobsPage : BasePage
{
    //const
    private const string AriaExpandedAttribute = "aria-expanded";



    //locators 
    private readonly By _showTheList = By.CssSelector("[data-testid='country-dropdown'] .dropdown__control");
    private readonly By _countryInput = By.CssSelector("input[aria-label='Choose your country']:not([disabled])");
    private readonly By _remoteCheckbox = By.XPath("//label[contains(.,'Remote')]");
    private readonly By _languageInput = By.CssSelector("[data-testid='search-input']");
    private readonly By _submitSearchButton = By.Name("submit_search_box_button");
    private readonly By _lastJobCard = By.XPath("(//a[@data-testid='job-card-link'])[last()]");
    private readonly By _ApplyButton = By.CssSelector("button[type='submit']");
    private WebDriverWrapper WebDriverWrapper {get;set;}

    public JobsPage(WebDriverWrapper webDriverWrapper) : base(webDriverWrapper)
    {
        WebDriverWrapper = webDriverWrapper;
        }
    

    public JobsPage SelectCountry(string country)
    {
       WebDriverWrapper.Click(_showTheList);
         WebDriverWrapper.EnterText(_countryInput,country);
        WebDriverWrapper.EnterText(_showTheList,Keys.Enter);
        return this;
    }

    public JobsPage ClickRemoteCheckbox()
    {
        WebDriverWrapper.Click(_remoteCheckbox);
        return this;
    }

    public JobsPage InputProgramLanguage(string programLanguage)
    {
         WebDriverWrapper.EnterText(_languageInput,programLanguage);
          return this;
    }

    public JobsPage ClickSubmit()
    {
        WebDriverWrapper.Click(_submitSearchButton);
        return this;
    }

    public JobsPage SelectLastJob()
    {
        WebDriverWrapper.Click(_lastJobCard);
        return this;
    }

    public ApplicationPage ClickApply()
    {
      WebDriverWrapper.Click(_ApplyButton);
      
        return new ApplicationPage(WebDriverWrapper);
    }
}
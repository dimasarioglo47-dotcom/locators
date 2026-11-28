using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;

namespace JobSearchAutomation.Tests;

[TestFixture]
class RemoteJobSearchTests
{
    private WebDriverWait _wait;
    private IWebDriver _driver;
    private IndexPage _indexPage;


    [SetUp]
    public void SetUp()
    {
        _driver = new ChromeDriver();
        _indexPage = new IndexPage(_driver);
        _wait = _indexPage.Wait;

        _indexPage.Open();
    }

    [Test]
    [TestCase("C#", "All Locations")]
    [TestCase("Python", "Ukraine")]
    public void RemoteJobSearch_ByCountryAndLanguage_LeadsToApplyForm(string programLanguage, string country)
    {
        _indexPage.CloseCookieBanner();
        _indexPage.WaitForDisplayed(By.LinkText("Careers")).Click();
        _indexPage.WaitForDisplayed(By.PartialLinkText("START YOUR SEARCH")).Click();
        _indexPage.CloseCookieBanner();
        SelectCountry(country);

        var remote = _wait.Until(webDriver => webDriver.FindElement(By.XPath("//label[contains(.,'Remote')]")));
        remote.Click();
        _wait.Until(webDriver => webDriver.FindElement(By.CssSelector("[data-testid='search-input']")))
            .SendKeys(programLanguage);
        _indexPage.WaitForDisplayed(By.Name("submit_search_box_button")).Click();
        var link = _indexPage.WaitForDisplayed(By.XPath("(//a[@data-testid='job-card-link'])[last()]"));
        link.Click();
        var apply = _wait.Until(d => d.FindElements(By.TagName("button"))
            .FirstOrDefault(b =>
                b.Text.Contains("apply", StringComparison.OrdinalIgnoreCase) &&
                b is { Displayed: true, Enabled: true }));
        apply.Click();
        bool IsOnthePage = _wait.Until(d => d.FindElement(By.TagName("body"))
            .Text.Contains(programLanguage, StringComparison.OrdinalIgnoreCase));
        Assert.That(IsOnthePage, Is.True);
    }

    [TearDown]
    public void TearDown()
    {
        _driver?.Dispose();
    }


    private void SelectCountry(string country)
    {
        var countryDropdown = _indexPage.WaitForDisplayed(By.CssSelector("[data-testid='country-dropdown']"));
        var control = countryDropdown.FindElement(By.ClassName("dropdown__control"));
        control.Click();
        var input = _wait.Until(webDriver =>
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
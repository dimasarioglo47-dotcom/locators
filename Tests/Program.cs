using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace JobSearchAutomation.Tests;

[TestFixture]
public class RemoteJobSearchTests
{
    private IWebDriver _driver = null!;
    private IndexPage _indexPage = null!;


    [SetUp]
    public void SetUp()
    {
        _driver = new ChromeDriver();
        _indexPage = new IndexPage(_driver);

        _indexPage.Open();
    }

    [TestCase("C#", "All Locations")]
    [TestCase("Python", "Ukraine")]
    public void RemoteJobSearch_ByCountryAndLanguage_LeadsToApplyForm(string programLanguage, string country)
    {
        _indexPage.CloseCookieBanner();
        CareersPage careersPage = _indexPage.NavigateToCareers();
        JobsPage jobsPage = careersPage.NavigateToJobs();
        jobsPage.CloseCookieBanner();
        jobsPage.SelectCountry(country);
        jobsPage.ClickRemoteCheckbox();
        jobsPage.InputProgramLanguage(programLanguage);
        jobsPage.ClickSubmit();
        jobsPage.SelectLastJob();
        ApplicationPage applicationPage = jobsPage.ClickApply();
        Assert.That(applicationPage.IsApplicationFormDisplayed(), Is.True);
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Dispose();
    }
}
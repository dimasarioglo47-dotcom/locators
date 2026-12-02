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

    // [TestCase("C#", "All Locations")]
    // [TestCase("Python", "Ukraine")]
    /*public void RemoteJobSearch_ByCountryAndLanguage_LeadsToApplyForm(string programLanguage, string country)*/
    // {
    //     _indexPage.CloseCookieBanner<IndexPage>();
    //     JobsPage jobsPage = _indexPage.NavigateToCareers()
    //         .NavigateToJobs()
    //         .CloseCookieBanner<JobsPage>()
    //         .SelectCountry(country)
    //         .ClickRemoteCheckbox()
    //         .InputProgramLanguage(programLanguage)
    //         .ClickSubmit()
    //         .SelectLastJob();
    //     ApplicationPage applicationPage = jobsPage.ClickApply();
    //     Assert.That(applicationPage.IsApplicationFormDisplayed(), Is.True);
    // }

    [Test]
    public void Test2()
    {
        _indexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct();
    }

    [TearDown]
    public void TearDown()
    {
        Thread.Sleep(5000);
        _driver.Dispose();
    }
}
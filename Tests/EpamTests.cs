using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using selenium.Core;
using selenium.Core.WebDriver;
using selenium.Data;
using selenium.PageObjects;

namespace selenium.Tests;

[TestFixture]
public class EpamTests
{
    private WebDriverWrapper WebDriverWrapper {get;set;}
    private IndexPage _indexPage = null!;

    private static IEnumerable<TestCaseData>? JobSearchData() =>
        TestData.Load()?.JobSearch.Select(x => new TestCaseData(x.ProgramLanguage, x.Country));
    [SetUp]
    public void SetUp()
    {
    Directory.CreateDirectory(Config.DowloadDir);
    WebDriverWrapper = new WebDriverWrapper(BrowserType.Edge);
    WebDriverWrapper.StartBrowser();
    WebDriverWrapper.NavigateTo(Config.BaseUrl);
    _indexPage = new IndexPage(WebDriverWrapper);
    
        
        
    }

     [TestCaseSource(nameof(JobSearchData))]
    public void RemoteJobSearch_ByCountryAndLanguage_LeadsToApplyForm(string programLanguage, string country)
     {
       
        _indexPage.CloseCookieBanner();
        JobsPage jobsPage = _indexPage
            .NavigateToCareers()
            .NavigateToJobs();
        jobsPage.CloseCookieBanner();
        jobsPage
            .SelectCountry(country)
            .ClickRemoteCheckbox()
            .InputProgramLanguage(programLanguage)
            .ClickSubmit()
            .SelectLastJob();
        ApplicationPage applicationPage = jobsPage.ClickApply();
         Assert.That(applicationPage.IsApplicationFormDisplayed(), Is.True);
    }
    
    [TestCase("Code_of_Ethical_Conduct.pdf")]
    public void ValidateFile(string filename)
    {
        
       bool result=_indexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct().IsFileDownloaded(filename);
       Assert.That(result,Is.True);
    }
    [TestCase(2)]
    public void ValidateTitle(int count)
    {
        InsightsPage insightsPage =_indexPage
            .SelectInsights().SwipeCarousel(count).SaveSlideData(out var saveLinkValue, out var slideText)
            .ClickOnTheReadMore();
        bool urlResult = insightsPage.IsCurrentUrl(saveLinkValue);
        bool titleResult = insightsPage.IsTheTitle(slideText);
        Assert.Multiple(() =>
        {
            Assert.That(urlResult, Is.True);
            Assert.That(titleResult, Is.True);
        });
    }

    [TearDown]
    public void TearDown()
    {
        WebDriverWrapper.ScreenShoot();
        WebDriverWrapper.Close();
    }
}
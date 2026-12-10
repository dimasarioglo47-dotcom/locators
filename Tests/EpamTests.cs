using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using selenium.Core;
using selenium.Core.WebDriver;
using selenium.PageObjects;

namespace selenium.Tests;

[TestFixture]
public class EpamTests
{
    private IWebDriver? _driver;
    private IndexPage _indexPage = null!;
    private string _dir = null!;
    
    [SetUp]
    public void SetUp()
    {
        
        _driver = WebDriverFactory.CreateWebDriver(BrowserType.Edge);
        _dir = WebDriverFactory.DownloadDir;
        _indexPage = new IndexPage(_driver);
        _indexPage.Open();
    }

     [TestCase("C#", "All Locations")]
     [TestCase("Python", "Ukraine")]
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
        
       bool result=_indexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct().IsFileDownloaded(filename,_dir);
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
        try
        {
            _driver?.Dispose();
            
        }
        finally
        {
            if (Directory.Exists(_dir))
            {
                Directory.Delete(_dir, recursive: true);
            }
            
        }
    }
}
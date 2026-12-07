using JobSearchAutomation.Tests;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace selenium.Tests;

[TestFixture]
public class EpamTests
{
    //const
    private const string Filename = "Code_of_Ethical_Conduct.pdf";
    
    private IWebDriver _driver = null!;
    private IndexPage _indexPage = null!;
    private string _downloadDir = null!;
    
    
    [SetUp]
    public void SetUp()
    {
        _downloadDir = Path.Combine(Path.GetTempPath(), "downloads",Guid.NewGuid().ToString());
        var option = new ChromeOptions();
        Directory.CreateDirectory(_downloadDir);
        option.AddUserProfilePreference("download.default_directory", _downloadDir);
        option.AddUserProfilePreference("download.prompt_for_download", false);
        option.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
        _driver = new ChromeDriver(option);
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
        
       bool result=_indexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct().IsFileDownloaded(filename,_downloadDir);
       Assert.That(result,Is.True);
    }
    [Test] 
    public void ValidateTitle()
    {
        InsightsPage insightsPage =_indexPage
            .SelectInsights().SwipeCarousel(5).NoteString(out var saveLinkValue, out var slideText)
            .ClickOnTheReadMore();
        bool urlresult = insightsPage.IsCurrentUrl(saveLinkValue);
        bool titleresult = insightsPage.IsTheTitle(slideText);
        Assert.Multiple(() =>
        {
            Assert.That(urlresult, Is.True);
            Assert.That(titleresult, Is.True);
        });
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Dispose();
    }
}
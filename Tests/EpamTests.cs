using FluentAssertions.Execution;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using selenium.Core;
using selenium.Core.WebDriver;
using selenium.Data;
using selenium.PageObjects;
using selenium.Validation;

namespace selenium.Tests;

[TestFixture]
public class EpamTests
{
    private WebDriverWrapper WebDriverWrapper {get;set;}
    private IndexPage _indexPage = null!;

    private static IEnumerable<TestCaseData>? JobSearchData() =>
        TestData.Load()?.JobSearch.Select(x => new TestCaseData(x.ProgramLanguage, x.Country));
    private static IEnumerable<TestCaseData> FileName()
    {
        yield return  new TestCaseData(TestData.Load().FileName);
    }

    private static IEnumerable<TestCaseData> SliderCount()
    {
        yield return new TestCaseData(TestData.Load().SliderCount);
    }
    
    [SetUp]
    public void SetUp()
    {
    Directory.CreateDirectory(Config.DowloadDir);
    WebDriverWrapper = new WebDriverWrapper(Config.BrowserType);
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
    
    [TestCaseSource(nameof(FileName))]
    public void ValidateFile(string filename)
    {
        
       bool actual=_indexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct().IsFileDownloaded(filename);
       FileValidation.ValidateFileDownloaded(actual,true);
    }
    [TestCaseSource(nameof(SliderCount))]
    public void ValidateTitle(int count)
    {
        InsightsPage insightsPage =_indexPage
            .SelectInsights().SwipeCarousel(count).SaveSlideData(out var saveLinkValue, out var slideText)
            .ClickOnTheReadMore();
        bool urlResult = insightsPage.IsCurrentUrl(saveLinkValue);
        bool titleResult = insightsPage.IsTheTitle(slideText);
        SaveSlide actual = new SaveSlide()
        {
            UrlResult = urlResult,
            TitleResult = titleResult
        };
        SaveSlide expected = new SaveSlide()
        {
            UrlResult = true,
            TitleResult = true
        };
        SaveSlideValidation.ValidateResult(actual, expected);
    }

    [TearDown]
    public void TearDown()
    {
        if(TestContext.CurrentContext.Result.Outcome.Status==TestStatus.Failed)
        {
           try
           {
               WebDriverWrapper.ScreenShoot();
           }
           finally{WebDriverWrapper.Close();}
        }
        WebDriverWrapper.Close();
    }
}
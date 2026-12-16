using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using selenium.Core;
using selenium.Core.WebDriver;
using selenium.Data;
using selenium.PageObjects;
using selenium.Utilities;

namespace selenium.Tests;

public abstract class BaseTest
{
    private WebDriverWrapper WebDriverWrapper {get;set;} = null!;
    protected IndexPage IndexPage = null!;

    protected static IEnumerable<TestCaseData> JobSearchData() =>
        TestData.Load().JobSearch.Select(x => new TestCaseData(x.ProgramLanguage, x.Country));
    protected static IEnumerable<TestCaseData> FileName()
    {
        yield return  new TestCaseData(TestData.Load().FileName);
    }

    protected static IEnumerable<TestCaseData> SliderCount()
    {
        yield return new TestCaseData(TestData.Load().SliderCount);
    }

    [OneTimeSetUp]
    public void OneSetUp()
    {
        if(Directory.Exists(Config.DowloadDir)) Directory.Delete(Config.DowloadDir,true);
        ExtentTestManager.CreateMainTest(GetType().Name);
    }
    [SetUp]
    public void SetUp()
    {
        ExtentTestManager.CreateSubTest(TestContext.CurrentContext.Test.Name);
        WebDriverWrapper = new WebDriverWrapper(Config.BrowserType);
        WebDriverWrapper.StartBrowser();
        WebDriverWrapper.NavigateTo(Config.BaseUrl);
        IndexPage = new IndexPage(WebDriverWrapper);
        Directory.CreateDirectory(Config.DowloadDir);
    }
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        try
        {
            ExtentService.GetExtent().Flush();
        }
        catch (Exception ex)
        {
            throw new Exception("Exception during teardown: " + ex.Message);
        }
    }
    [TearDown]
    public void TearDown()
    {
        var status = TestContext.CurrentContext.Result.Outcome.Status;
        try
        {
            var screenShootPath = WebDriverWrapper.ScreenShoot();
            var media = MediaEntityBuilder.CreateScreenCaptureFromPath(screenShootPath).Build();
            switch (status)
            {
                case TestStatus.Failed:
                    ReportLog.Fail("Test FAILED",media);
                    break;
                case TestStatus.Passed:
                   
                    ReportLog.Pass("Test PASSED",media);
                    break;
                case TestStatus.Skipped:
                    ReportLog.Skip("Test SKIPPED");
                    break;
                default:
                    ReportLog.Info($"Test was finished with {status}");
                    break;
                
            }
           
        }
        finally
        {
            WebDriverWrapper.Close();
        }
        
    }
}
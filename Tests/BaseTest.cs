using NUnit.Framework;
using NUnit.Framework.Interfaces;
using selenium.Core;
using selenium.Core.WebDriver;
using selenium.Data;
using selenium.PageObjects;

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
    
    [SetUp]
    public void SetUp()
    {
        Directory.CreateDirectory(Config.DowloadDir);
        WebDriverWrapper = new WebDriverWrapper(Config.BrowserType);
        WebDriverWrapper.StartBrowser();
        WebDriverWrapper.NavigateTo(Config.BaseUrl);
        IndexPage = new IndexPage(WebDriverWrapper);
    }
    [TearDown]
    public void TearDown()
    {
        try
        { 
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                WebDriverWrapper.ScreenShoot();
            }
        }
        finally
        {
            WebDriverWrapper.Close();
        }
        
    }
}
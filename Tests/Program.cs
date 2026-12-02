using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace JobSearchAutomation.Tests;

[TestFixture]
public class RemoteJobSearchTests
{
    private IWebDriver _driver = null!;
    private IndexPage _indexPage = null!;
    private string downloadDir = null!;


    [SetUp]
    public void SetUp()
    {
        downloadDir = Path.Combine(Path.GetTempPath(), "downloads");
        DirectoryInfo download=Directory.CreateDirectory(downloadDir);
        var option = new ChromeOptions();
        option.AddUserProfilePreference("download.default_directory", downloadDir);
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
        _indexPage.CloseCookieBanner<IndexPage>();
        JobsPage jobsPage = _indexPage.NavigateToCareers()
            .NavigateToJobs()
            .CloseCookieBanner<JobsPage>()
             .SelectCountry(country)
             .ClickRemoteCheckbox()
            .InputProgramLanguage(programLanguage)
            .ClickSubmit()
            .SelectLastJob();
        ApplicationPage applicationPage = jobsPage.ClickApply();
         Assert.That(applicationPage.IsApplicationFormDisplayed(), Is.True);
    }

    [Test]
    public void Test2()
    {
       bool result=_indexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct().IsFileDownloaded("Code_of_Ethical_Conduct.pdf",downloadDir);
       Assert.That(result,Is.True);
    }

    [TearDown]
    public void TearDown()
    {
        Thread.Sleep(5000);
        _driver.Dispose();
    }
}
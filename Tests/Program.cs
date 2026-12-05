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
        downloadDir = Path.Combine(Path.GetTempPath(), "downloads",Guid.NewGuid().ToString());
        var option = new ChromeOptions();
        Directory.CreateDirectory(downloadDir);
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

    [Test] 
    public void ValidateFile()
    {
        const string file = "Code_of_Ethical_Conduct.pdf";
       bool result=_indexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct().IsFileDownloaded(file,downloadDir);
       Assert.That(result,Is.True);
    }
    [Test] 
    public void ValidateTitle()
    {
        bool result = _indexPage
            .SelectInsights().Carusel().NoteString(out var saveString).ClickOnTheReadMore().IsMatchesNames(saveString);
        Assert.That(result,Is.True);
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Dispose();
    }
}
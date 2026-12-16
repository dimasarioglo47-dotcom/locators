using NUnit.Framework;
using selenium.Validation;

namespace selenium.Tests;

[TestFixture]
public class EpamTests : BaseTest
{
    [TestCaseSource(nameof(JobSearchData))]
    public void RemoteJobSearch_ByCountryAndLanguage_LeadsToApplyForm(string programLanguage, string country)
    {
        IndexPage.CloseCookieBanner();
        var jobsPage = IndexPage
            .NavigateToCareers()
            .NavigateToJobs();
        jobsPage.CloseCookieBanner();
        var result =
            jobsPage
                .SelectCountry(country)
                .ClickRemoteCheckbox()
                .InputProgramLanguage(programLanguage)
                .ClickSubmit()
                .SelectLastJob()
                .ClickApply()
                .IsApplicationFormDisplayed();
        RemoteJobSearch.ValidateJobSearch(result, true);
    }

    [TestCaseSource(nameof(FileName))]
    public void ValidateFile(string filename)
    {
        var actual = IndexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct().IsFileDownloaded(filename);
        FileValidation.ValidateFileDownloaded(actual, true);
    }

    [TestCaseSource(nameof(SliderCount))]
    public void ValidateTitle(int count)
    {
        var insightsPage = IndexPage
            .SelectInsights().SwipeCarousel(count).SaveSlideData(out var saveLinkValue, out var slideText)
            .ClickOnTheReadMore();
        var urlResult = insightsPage.IsCurrentUrl(saveLinkValue);
        var titleResult = insightsPage.IsTheTitle(slideText);
        var actual = new SaveSlide
        {
            UrlResult = urlResult,
            TitleResult = titleResult
        };
        var expected = new SaveSlide
        {
            UrlResult = true,
            TitleResult = true
        };
        SaveSlideValidation.ValidateResult(actual, expected);
    }
}
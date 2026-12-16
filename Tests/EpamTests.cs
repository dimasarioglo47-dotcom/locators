using NUnit.Framework;
using selenium.PageObjects;
using selenium.Validation;

namespace selenium.Tests;

[TestFixture]
public class EpamTests:BaseTest
{
 

     [TestCaseSource(nameof(JobSearchData))]
    public void RemoteJobSearch_ByCountryAndLanguage_LeadsToApplyForm(string programLanguage, string country)
     {
       
        IndexPage.CloseCookieBanner();
        JobsPage jobsPage = IndexPage
            .NavigateToCareers()
            .NavigateToJobs();
        jobsPage.CloseCookieBanner();
        bool result=
            jobsPage
            .SelectCountry(country)
            .ClickRemoteCheckbox()
            .InputProgramLanguage(programLanguage)
            .ClickSubmit()
            .SelectLastJob()
            .ClickApply()
            .IsApplicationFormDisplayed();
        RemoteJobSearch.ValidateJobSearch(result,true);
     }
    
    [TestCaseSource(nameof(FileName))]
    public void ValidateFile(string filename)
    {
        
       bool actual=IndexPage.MoveToFooter().ClickToLinkTextCodeOfEthicalConduct().IsFileDownloaded(filename);
       FileValidation.ValidateFileDownloaded(actual,true);
    }
    [TestCaseSource(nameof(SliderCount))]
    public void ValidateTitle(int count)
    {
        InsightsPage insightsPage =IndexPage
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

 
        
    }

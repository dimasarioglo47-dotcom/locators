using NLog.LayoutRenderers.Wrappers;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using selenium.Core.WebDriver;

namespace selenium.PageObjects;

public sealed class InsightsPage:BasePage
{
   
    
    //locators
    private static readonly By Slide = By.ClassName("owl-stage-outer");
    private static readonly By SlideText = By.XPath("//div[contains(@class,'owl-item') and contains(@class,'active')]//span");
    private static readonly By ReadMoreText = By.CssSelector("div.owl-item.active a");
    private static readonly By H1PageTitle = By.XPath("//h1//span/span");
    private static readonly By TextTitle = By.CssSelector(".single-section-full-width__content-container .text");
    private IWebElement ActiveSlide => WebDriverWrapper.WaitForElementToBePresent(SlideText);

    public InsightsPage(WebDriverWrapper webDriverWrapper) : base(webDriverWrapper)
    {
    }
    
    public InsightsPage SwipeCarousel(int swipesCount = 5)
    {
        
        for(int j =0;j<swipesCount;j++)
        {
            var before = ActiveSlide.Text;
            WebDriverWrapper.LeftSwipeOnce(Slide,5);
            WebDriverWrapper.WaitForValueToChange<string>(()=>ActiveSlide.Text,before);
        }

        return this;
        }

    public InsightsPage SaveSlideData(out string saveLinkValue,out string saveSlideText)
    {
       saveLinkValue = WebDriverWrapper.WaitForElementToBePresent(ReadMoreText).GetDomAttribute("href") ?? throw new InvalidOperationException();
       saveSlideText = WebDriverWrapper.WaitForElementToBePresent(SlideText).Text;

        return this;

    }

    public InsightsPage ClickOnTheReadMore()
    {
        WebDriverWrapper.Click(ReadMoreText);
        Logger.Info("Click on the ReadMore");
        return this;
    }

    public bool IsCurrentUrl(string expected)
    {
        try
        {
            var url = new Uri(expected);
            var result = WebDriverWrapper.GetUrl().Equals(url.AbsolutePath,StringComparison.OrdinalIgnoreCase);
            return result;

        }
        catch(WebDriverTimeoutException)
        {
            return false;
        }
    }
    public bool IsTheTitle(string saveSlideText)
    {
        try
        {
            string titleText = GetTitleH1();
            return titleText.Contains(saveSlideText,StringComparison.OrdinalIgnoreCase);

        }
        catch(WebDriverTimeoutException)
        {
            return false;
        }
    }

   
    private string GetTitleH1()=> WebDriverWrapper.WaitForElementToBePresent(H1PageTitle).Text;
    



}
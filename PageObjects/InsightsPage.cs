using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace JobSearchAutomation.Tests;

public sealed class InsightsPage:BasePage
{
    //const
    private const int SwipeSteps = 5;
    
    //locators
    private static readonly By Slide = By.ClassName("owl-stage-outer");
    private static readonly By SlideText = By.XPath("//div[contains(@class,'owl-item') and contains(@class,'active')]//span");
    private static readonly By ReadMoreText = By.CssSelector("div.owl-item.active a");
    private static readonly By H1PageTitle = By.XPath("//h1//span/span");
    private static readonly By TextTitle = By.CssSelector(".single-section-full-width__content-container .text");
    private IWebElement ActiveSlide => WaitForDisplayedAndEnabled(SlideText);

    public InsightsPage(IWebDriver driver) : base(driver)
    {
    }
    
    public InsightsPage SwipeCarousel(int maxSwipes = 6)
    {
        
        for(int j =0;j<maxSwipes;j++)
        {
            var before = ActiveSlide.Text;
            SwipeOnce();
            Wait.Until(_ => before != ActiveSlide.Text);
            if (before.Equals(ActiveSlide.Text, StringComparison.OrdinalIgnoreCase)) return this;
        }

        return this;
    }

    private void SwipeOnce()
    {
        IWebElement stage = WaitForDisplayedAndEnabled(Slide);
        int move = -(stage.Size.Width / 2);
        int step = move / SwipeSteps;
        var actions = new Actions(Driver).ClickAndHold(stage);
        for (int i = 0; i < SwipeSteps; i++)
        {
            actions.MoveByOffset(step, 0);

        }
        actions.Release().Perform();
    }
    public InsightsPage NoteString(out string saveLinkValue,out string saveSlideText)
    {
       saveLinkValue = WaitForDisplayedAndEnabled(ReadMoreText).GetDomAttribute("href") ?? throw new InvalidOperationException();
       saveSlideText = WaitForDisplayedAndEnabled(SlideText).Text;

        return this;

    }

    public InsightsPage ClickOnTheReadMore()
    {
        WaitAndClick(ReadMoreText);
        return this;
    }

    public bool IsCurrentUrl(string expected)
    {
        try
        {
            var url = new Uri(expected);
            return Wait.Until(d => new Uri(d.Url).AbsolutePath.Equals(url.AbsolutePath,StringComparison.OrdinalIgnoreCase));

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
            string titleText = GetTitle();
            return titleText.Contains(saveSlideText,StringComparison.OrdinalIgnoreCase);

        }
        catch(WebDriverTimeoutException)
        {
            return false;
        }
    }

    private string GetTitle()
    {
        IWebElement? h1 =Driver.FindElements(H1PageTitle).FirstOrDefault(e => e.Displayed);
        return h1 is not null ? h1.Text.Trim() : WaitForDisplayedAndEnabled(TextTitle).Text.Trim();
    }
    



}
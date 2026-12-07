using System.Runtime.InteropServices.ComTypes;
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
    private static readonly By ReadMoreText = By.PartialLinkText("Read");
    private static readonly By PageTitle = By.ClassName("text");
    private IWebElement ActiveSlide => WaitForDisplayedAndEnabled(SlideText);



    public InsightsPage(IWebDriver driver) : base(driver)
    {
    }
    
    public InsightsPage SwipeCarousel(int counter)
    {
        for(int j =0;j<counter;j++)
        {
            var a = ActiveSlide.Text;
            IWebElement element = WaitForDisplayedAndEnabled(Slide);
            int move = -(element.Size.Width / 2);
            int step = move / SwipeSteps;
            var actions = new Actions(Driver).ClickAndHold(element);
            for (int i = 0; i < SwipeSteps; i++)
            {
                actions.MoveByOffset(step, 0);

            }
            actions.Release().Perform();;

            Wait.Until(_ => a != ActiveSlide.Text);
            
        }

        return this;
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
        catch(TimeoutException)
        {
            return false;
        }
    }
    public bool IsTheTitle(string SlideText)
    {
        try
        {
            string titleText = WaitForDisplayedAndEnabled(PageTitle).Text;
            return titleText.Equals(SlideText,StringComparison.OrdinalIgnoreCase) || titleText.Contains(SlideText,StringComparison.OrdinalIgnoreCase);

        }
        catch(TimeoutException)
        {
            return false;
        }
    }
}
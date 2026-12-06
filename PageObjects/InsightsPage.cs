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
    private static readonly By Title = By.ClassName("text");
    public string ActiveSlide => WaitForDisplayedAndEnabled(SlideText).Text;

    public InsightsPage(IWebDriver driver) : base(driver)
    {
    }
    
    public InsightsPage SwipeCarousel(int counter)
    {
        for(int j =0;j<counter;j++)
        {
            var a = ActiveSlide;
            IWebElement element = WaitForDisplayedAndEnabled(Slide);
            int move = -(element.Size.Width / 2);
            int step = move / SwipeSteps;
            var actions = new Actions(Driver).ClickAndHold(element);
            for (int i = 0; i < SwipeSteps; i++)
            {
                actions.MoveByOffset(step, 0);

            }
            actions.Release();
            Wait.Until(_ => a != ActiveSlide);
            actions.Perform();
        }

        return this;
    }
    public InsightsPage NoteString(out string saveString)
    {
        saveString = WaitForDisplayedAndEnabled(SlideText).Text;
        Console.WriteLine(saveString);
        return this;

    }

    public InsightsPage ClickOnTheReadMore()
    {
        WaitAndClick(ReadMoreText);
        return this;
    }

    public bool IsMatchesNames(string saveString)
    {
        string text = WaitForDisplayedAndEnabled(Title).Text;
        if ( text.Contains(saveString,StringComparison.OrdinalIgnoreCase)) return true;
        return false;


    }
}
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace JobSearchAutomation.Tests;

public class InsightsPage:BasePage
{
    //
    private static string SaveString { get; set; }
    //locators
    private static readonly By Slide = By.ClassName("owl-stage-outer");
    private static readonly By SlideText = By.XPath("//div[contains(@class,'owl-item') and contains(@class,'active')]//span");
    private static readonly By ReadMoreText = By.PartialLinkText("Read");
    private static readonly By Title = By.TagName("h1");
    
    public InsightsPage(IWebDriver driver) : base(driver)
    {
    }
    public InsightsPage Carusel()
    {

        IWebElement webElement = WaitForDisplayedAndEnabled(Slide);
        int move  = -(webElement.Size.Width / 2);
        const int steps = 2;
        int step = move / steps;
        var action = new Actions(Driver).ClickAndHold(webElement);
        for (int i = 0; i < steps; i++)
        {
            action.MoveByOffset(step, 0);
        }
        action.Release().Pause(TimeSpan.FromSeconds(3)).Perform();
        



        return this;
    }
    public InsightsPage NoteString(out string SaveString)
    {
        SaveString = WaitForDisplayedAndEnabled(SlideText).Text;
        Console.WriteLine(SaveString);
        return this;

    }

    public InsightsPage ClickOnTheReadMore()
    {
        WaitAndClick(ReadMoreText);
        return this;
    }

    public bool IsMatchesNames(string SaveString)
    {
        bool result = WaitForDisplayedAndEnabled(Title).Text == SaveString;
        if (result) return true;
        return false;


    }
}
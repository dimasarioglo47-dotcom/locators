using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace selenium.Core.WebDriver;

public partial class WebDriverWrapper
{
    private const int MaxAttempt = 5;

    private static readonly string[] PartialDownloadExtension = new[]
    {
        ".crdownload",
        ".part",
        ".partial",
        ".tmp",
        ".download"
    };

    public IWebElement WaitForElementToBePresent(By by)
    {
        var displayedElement = WebDriverWait
            .Until(d => d.FindElements(by)
                .FirstOrDefault(e => e is { Displayed: true, Enabled: true }));
        return displayedElement;
    }

    public void WaitForElementToDisappear(By by)
    {
        WebDriverWait.Until(d => !d.FindElements(by).Any(e => e.Displayed));
    }

    public void Click(Func<By, IWebElement> waitForElement, By by)
    {
        var el = waitForElement(by);
        Exception? lastError = null;
        for (var i = 1; i <= MaxAttempt; i++)
            try
            {
                el.Click();
                return;
            }
            catch (StaleElementReferenceException ex)
            {
                lastError = ex;
                el = waitForElement(by);
            }
            catch (ElementClickInterceptedException ex)
            {
                lastError = ex;
            }

        throw new WebDriverException($"Can't click {MaxAttempt}", lastError);
    }

    public void Click(By by)
    {
        Click(WaitForElementToBePresent, by);
    }

    public void EnterText(Func<By, IWebElement> waitForElement, By by, string text, bool pressEnter)
    {
        var el = waitForElement(by);
        el.Clear();
        el.SendKeys(text);
        if (pressEnter) el.SendKeys(Keys.Enter);
    }


    public IWebElement FindByChild(Func<By, IWebElement> waitForElement, By by, string childName)
    {
        var elementParent = waitForElement(by);
        return elementParent.FindElement(By.Name(childName));
    }

    public void EnterText(By by, string text)
    {
        EnterText(WaitForElementToBePresent, by, text, false);
    }

    public void EnterTextAndSubmit(By by, string text)
    {
        EnterText(WaitForElementToBePresent, by, text, true);
    }

    public void ScrollToElement(Func<By, IWebElement> waitForElement, By by)
    {
        var element = waitForElement(by);
        var currentY = 0;
        var previousY = -1;
        while (currentY != previousY)
        {
            previousY = currentY;
            new Actions(_driver).ScrollToElement(element).Perform();
            currentY = element.Location.Y;
        }
    }

    public void ScrollToElement(By by)
    {
        ScrollToElement(WaitForElementToBePresent, by);
    }

    public void WaitDownload(string filename)
    {
        var filepath = Path.Combine(Config.DowloadDir, filename);

        WebDriverWait.Until(_ => File.Exists(filepath) &&
                                 new FileInfo(filepath).Length > 0 &&
                                 !PartialDownloadExtension.Any(ext => File.Exists(filepath + ext))
            ? filepath
            : null);
    }

    public void LeftSwipeOnce(By by, int swipeSteps)
    {
        var element = WaitForElementToBePresent(by);
        var move = -(element.Size.Width / 2);
        var step = move / swipeSteps;
        var actions = new Actions(_driver).ClickAndHold(element);
        for (var i = 0; i < swipeSteps; i++) actions.MoveByOffset(step, 0);
        actions.Release().Perform();
    }

    public void WaitForValueToChange<T>(Func<T> getValue, T oldValue)
    {
        WebDriverWait.Until(_ => !EqualityComparer<T>.Default.Equals(getValue(), oldValue));
    }
}
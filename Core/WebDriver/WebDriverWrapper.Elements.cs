using OpenQA.Selenium;

namespace selenium.Core.WebDriver;

public partial class WebDriverWrapper
{
    private const int MaxAttempt = 5;
    public IWebElement WaitForElementToBePresent(By by)
    {
        IWebElement displayedElement = WebDriverWait
            .Until(d => d.FindElements(by)
                .FirstOrDefault(e => e is { Displayed: true, Enabled: true }));
        return displayedElement;

    }

    public void WaitForElementToDisappear(By by)
    {
        WebDriverWait.Until(d => !d.FindElements(by).Any(e => e.Displayed));
    }

    public void Click(Func<By,IWebElement> waitForElement, By by)
    {
        var el = waitForElement(by);
        Exception? lastError = null;
        for(int i=1;i<=MaxAttempt;i++)
        {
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
        }
    }

    public void EnterText(By by,string text)
    {
        var el = WaitForElementToBePresent(by);
        el.Clear();
        el.SendKeys(text);

    }

    public IWebElement FindByChild(Func<By,IWebElement> waitForElement,By by,string childName)
    {
        
        var elementParent = waitForElement(by);
        return elementParent.FindElement(By.Name(childName));

    }
    
  
}
using System.Security.Policy;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace selenium.Core.WebDriver;

public partial class WebDriverWrapper
{
    protected readonly IWebDriver _driver;
    public WebDriverWait WebDriverWait { get;  }
    
    public   WebDriverWrapper(BrowserType browserType)
    {
        _driver = WebDriverFactory.CreateWebDriver(browserType);
        WebDriverWait = new WebDriverWait(_driver,TimeSpan.FromSeconds(Config.WaitSeconds));
        WebDriverWait.IgnoreExceptionTypes(
            typeof(ElementNotInteractableException),
            typeof(StaleElementReferenceException));
    }

 

    public void StartBrowser() =>_driver.Manage().Window.Maximize();

        
    
  

    public void Close()
    {
        _driver.Quit();
        _driver.Dispose();
    }

    public void NavigateTo(string url)
    {
        _driver.Navigate().GoToUrl(url);
    }

    public string GetTitle()=>_driver.Title;
    public string GetUrl()
    {
        return new Uri(_driver.Url).AbsolutePath;
    }

    public string ScreenShoot()
    {
        var dir = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "screenshoot");
        Directory.CreateDirectory(dir);
        var name = $"sreenshoot_{Guid.NewGuid().ToString()}.png";
        var fullpath = Path.GetFullPath(Path.Combine(dir,name));
        if (_driver is ITakesScreenshot takesScreenshot)
        { 
            takesScreenshot.GetScreenshot().SaveAsFile(fullpath);
        }

        return $"screenshoot/{name}";
    }
    
}
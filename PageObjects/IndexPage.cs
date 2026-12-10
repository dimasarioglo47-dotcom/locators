using JobSearchAutomation.Tests;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using selenium.Core.WebDriver;

namespace selenium.PageObjects;

public sealed class IndexPage : BasePage
{
    //locators
    private static readonly By LinkTextCareers = By.LinkText("Careers");
    private static readonly By Footer = By.TagName("footer");
    private static readonly By LinkTextCodeOfEthicalConduct = By.XPath("//a[contains(.,'Code of Ethical Conduct (PDF)')]");
    private static readonly By LinkTextInsights = By.LinkText("Insights");
    //const 
    private const string PartialDownloadExtension = ".crdownload";

    private BrowserType BrowserType { get; set; }

    public IndexPage(BrowserType  browserType) : base(browserType)
    {
        BrowserType = browserType;
    }

   

    public CareersPage NavigateToCareers()
    {
        WaitAndClick(LinkTextCareers);
        return new CareersPage(BrowserType);
    }

    public IndexPage MoveToFooter()
    {
        IWebElement footer = WaitForDisplayedAndEnabled(Footer);
        int currentY = 0;
        int previousY = -1;
        while (currentY != previousY)
        {
            previousY = currentY;
            new Actions(_driver).ScrollToElement(footer).Perform();
            currentY = footer.Location.Y;
        }

        return this;
    }

    public IndexPage ClickToLinkTextCodeOfEthicalConduct()
    {
        WaitAndClick(LinkTextCodeOfEthicalConduct);
        return this;
    }

    private string[] WaitDownload(string download)
    {
       
        return Wait.Until(_ =>
        {  var files = Directory.GetFiles(download);
            return files.Length >= 1 && !files.Any(f => f.EndsWith(PartialDownloadExtension)) ? files :null ;
        }
            );
        
    }
    public bool IsFileDownloaded(string fileName,string dir)
    {
        Console.WriteLine(dir);
        return (WaitDownload(dir).Any(f => Path.GetFileName(f).Equals(fileName, StringComparison.OrdinalIgnoreCase)));
    }

    public InsightsPage SelectInsights()
    {
     WaitAndClick(LinkTextInsights);
     return new InsightsPage(BrowserType);
    }
}
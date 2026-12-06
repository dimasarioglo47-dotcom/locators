using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V157.Debugger;
using OpenQA.Selenium.Interactions;

namespace JobSearchAutomation.Tests;

public sealed class IndexPage : BasePage
{
    //locators
    private static readonly By LinkTextCareers = By.LinkText("Careers");
    private static readonly By Footer = By.TagName("footer");
    private static readonly By LinkTextCodeOfEthicalConduct = By.XPath("//a[contains(.,'Code of Ethical Conduct (PDF)')]");
    private static readonly By LinkTextInsights = By.LinkText("Insights");
    //const 
    private const string PartialDownloadExtension = ".crdownload";
 


    public IndexPage(IWebDriver driver) : base(driver)
    {
    }

    public void Open() => Driver.Navigate().GoToUrl(BaseUrl);

    public CareersPage NavigateToCareers()
    {
        WaitAndClick(LinkTextCareers);
        return new CareersPage(Driver);
    }

    public IndexPage MoveToFooter()
    {
        IWebElement footer = WaitForDisplayedAndEnabled(Footer);
        int currentY = 0;
        int previousY = -1;
        while (currentY != previousY)
        {
            previousY = currentY;
            new Actions(Driver).ScrollToElement(footer).Perform();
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
    public bool IsFileDownloaded(string fileName,string downloadDir)=>(WaitDownload(downloadDir).Any(f => Path.GetFileName(f) == fileName));

    public InsightsPage SelectInsights()
    {
     WaitAndClick(LinkTextInsights);
     return new InsightsPage(Driver);
    }
}
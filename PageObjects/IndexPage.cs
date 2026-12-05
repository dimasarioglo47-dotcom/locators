using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace JobSearchAutomation.Tests;

public sealed class IndexPage : BasePage
{
    //locators
    private static readonly By LinkTextCareers = By.LinkText("Careers");
    private static readonly By Footer = By.TagName("footer");
    private static readonly By LinkTextCodeOfEthicalConduct = By.XPath("//a[contains(.,'Code of Ethical Conduct (PDF)')]");
    private static readonly By LinkTextInsights = By.LinkText("Insights");
    private static readonly By Slide = By.ClassName("owl-stage-outer");
    private static readonly By SlideText = By.XPath("//div[contains(@class,'owl-item') and contains(@class,'active')]//span");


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

    public string[] WaitDownload(string download)
    {
       
        return Wait.Until(_ =>
        {  var files = Directory.GetFiles(download);
            return files.Length >= 1 && !files.Any(f => f.EndsWith(".crdownload")) ? files :null ;
        }
            );
        
    }
    public bool IsFileDownloaded(string fileName,string downloadDir)=>(WaitDownload(downloadDir).Any(f => Path.GetFileName(f) == fileName));

    public IndexPage SelectInsights()
    {
     WaitAndClick(LinkTextInsights);
     return this;
    }
    public IndexPage Carusel()
    {
       
        for (int i = 0; i < 3; i++)
        {
            IWebElement webElement = WaitForDisplayedAndEnabled(Slide);
            int move  = -(webElement.Size.Width / 2);
            new Actions(Driver)
                .ClickAndHold(webElement)
                .MoveByOffset(move, 0)
                .Release()
                .Perform();

        }
    

        return this;
    }

    public IndexPage NoteString()
    {
        string savestring = WaitForDisplayedAndEnabled(SlideText).Text;
        Console.WriteLine(savestring);
        return this;

    }


    
    
}
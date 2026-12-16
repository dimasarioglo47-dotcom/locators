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
    



    public IndexPage(WebDriverWrapper webDriverWrapper) : base(webDriverWrapper)
    {
       
    }

   

    public CareersPage NavigateToCareers()
    {
        WebDriverWrapper.Click(LinkTextCareers);
        return new CareersPage(WebDriverWrapper);
    }

    public IndexPage MoveToFooter()
    { 
        WebDriverWrapper.ScrollToElement(Footer);
        Logger.Info("Move to Footer");
       return this;
    }

    public IndexPage ClickToLinkTextCodeOfEthicalConduct()
    {
        WebDriverWrapper.Click(LinkTextCodeOfEthicalConduct);
        return this;
    }


    public bool IsFileDownloaded(string fileName)
    {
        
        try
        {
            WebDriverWrapper.WaitDownload(fileName);
            Logger.Info("File Download");
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
      
    }
   

    public InsightsPage SelectInsights()
    {
        WebDriverWrapper.Click(LinkTextInsights);
        Logger.Info("Invoke SelectInsights");
        return new InsightsPage(WebDriverWrapper);
    }
}
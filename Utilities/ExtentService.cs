using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;


namespace selenium.PageObjects;

public class ExtentService
{
    public static ExtentReports? Extent;
    

    public static ExtentReports GetExtent()
    {
        if (Extent is null) 
        {
            Extent = new ExtentReports(); 
            string reportDir = Path.Combine(AppContext.BaseDirectory, "Reports"); 
            if (!Directory.Exists(reportDir))Directory.CreateDirectory(reportDir); 
            string path = Path.Combine(reportDir, "Report.html"); 
            var reporter = new ExtentSparkReporter(path); 
            reporter.Config.ReportName = "Test Automation Report"; 
            Extent.AttachReporter(reporter);

        }
        return Extent;
    }


}
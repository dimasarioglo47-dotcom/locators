using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace selenium.PageObjects;

public class ExtentService
{
    public static ExtentReports extent;
    

    public static ExtentReports GetExtent()
    {
        if (extent is null) 
        {
            extent = new ExtentReports(); 
            string reportDir = Path.Combine(AppContext.BaseDirectory, "Reports"); 
            if (!Directory.Exists(reportDir))Directory.CreateDirectory(reportDir); 
            string path = Path.Combine(reportDir, "Report.html"); 
            var reporter = new ExtentSparkReporter(path); 
            reporter.Config.ReportName = "Test Automation Report"; 
            extent.AttachReporter(reporter);

        }
        return extent;
    }


}
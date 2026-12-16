using AventStack.ExtentReports.Model;
using selenium.PageObjects;

namespace selenium.Utilities;

public class ReportLog
{
    public static void Pass(string msg, Media? media = null)
    {
        ExtentTestManager.GetTest()?.Pass(msg, media);
    }


    public static void Fail(string msg, Media? media = null)
    {
        ExtentTestManager.GetTest()?.Fail(msg, media);
    }

    public static void Skip(string msg)
    {
        ExtentTestManager.GetTest()?.Skip(msg);
    }

    public static void Info(string msg)
    {
        ExtentTestManager.GetTest()?.Info(msg);
    }
}
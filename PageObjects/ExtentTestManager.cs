using System.Runtime.CompilerServices;
using AventStack.ExtentReports;
using selenium.Utilities;

namespace selenium.PageObjects;

public class ExtentTestManager
{
    [ThreadStatic]
    private static ExtentTest mainTest;
 
    [ThreadStatic]
    private static ExtentTest subTest;

    public static ExtentTest CreateMainTest(string testName, string? description = null)
    {
        description ??= string.Empty;
        mainTest = ExtentService.GetExtent().CreateTest(testName,description);
        return mainTest;
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public static ExtentTest CreateSubTest(string testName, string? description = null)
    {
        description ??= string.Empty;
        subTest = mainTest.CreateNode(testName, description);
        return subTest;
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public static ExtentTest GetTest()
    {
        return subTest;
    }
}
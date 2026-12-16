using System.Runtime.CompilerServices;
using AventStack.ExtentReports;
using selenium.Utilities;

namespace selenium.PageObjects;

public class ExtentTestManager
{
    [ThreadStatic] private static ExtentTest? _mainTest;

    [ThreadStatic] private static ExtentTest? _subTest;

    public static ExtentTest CreateMainTest(string testName, string? description = null)
    {
        description ??= string.Empty;
        _mainTest = ExtentService.GetExtent().CreateTest(testName, description);
        return _mainTest;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public static ExtentTest? CreateSubTest(string testName, string? description = null)
    {
        description ??= string.Empty;
        _subTest = _mainTest?.CreateNode(testName, description);
        return _subTest;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public static ExtentTest? GetTest()
    {
        return _subTest;
    }
}
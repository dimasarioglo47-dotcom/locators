using Microsoft.Extensions.Configuration;
using selenium.Core.WebDriver;

namespace selenium.Core;

public class Config
{
    //const
    private const string BaseUrlKey = "BaseUrl";
    private const string WaitSecondsKey = "Seconds";

    private const string TestDataPathKey = "TestData";
    private const string BrowserKey = "Browser";
    private const string DownloaDirKey = "DownloadDir";

    static Config()
    {
        Init();
    }

    public static string AppSettingsFileName => "appsettings.json";

    public static string BaseUrl { get; private set; } = null!;
    public static BrowserType BrowserType { get; private set; }
    public static int WaitSeconds { get; private set; }
    public static string TestDataPath { get; private set; } = null!;
    public static string DowloadDir { get; private set; } = null!;

    private static void Init()
    {
        var config = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(AppSettingsFileName, false)
            .Build();

        BaseUrl = config[BaseUrlKey] ?? throw new InvalidOperationException("BaseUrl is not set");
        BrowserType =
            Enum.Parse<BrowserType>(config[BrowserKey] ??
                                    throw new InvalidOperationException("BrowserType is not set"));
        WaitSeconds =
            int.Parse(config[WaitSecondsKey] ?? throw new InvalidOperationException("WaitSeconds is not set"));
        TestDataPath = Path.Combine(AppContext.BaseDirectory,
            config[TestDataPathKey] ?? throw new InvalidOperationException("DataPath is not set"));
        DowloadDir = Path.Combine(AppContext.BaseDirectory,
            config[DownloaDirKey] ?? throw new InvalidOperationException("DowloadDir is not set")
        );
    }
}
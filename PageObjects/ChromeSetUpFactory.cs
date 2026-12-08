using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace selenium.PageObjects;

public static class ChromeSetUpFactory
{
    public static string DownloadDir { get; } = Path.Combine(Path.GetTempPath(), "downloads", Guid.NewGuid().ToString());
    
    public static IWebDriver Create()
    {
        var option = new ChromeOptions();
       
        Directory.CreateDirectory(DownloadDir);
        option.AddUserProfilePreference("download.default_directory", DownloadDir);
        option.AddUserProfilePreference("download.prompt_for_download", false);
        option.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
        return new ChromeDriver(option);
    }
}
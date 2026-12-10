using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Safari;
using OpenQA.Selenium.Support.UI;

namespace selenium.Core.WebDriver;

public static class WebDriverFactory
{
    public static string DownloadDir { get; } =
        Path.Combine(Path.GetTempPath(), "downloads", Guid.NewGuid().ToString());

    public static IWebDriver CreateWebDriver(BrowserType browserType)
    {
        switch (browserType)
        {
            case BrowserType.Chrome:
            {
                var options = new ChromeOptions();

                Directory.CreateDirectory(DownloadDir);
                options.AddUserProfilePreference("download.default_directory", DownloadDir);
                options.AddUserProfilePreference("download.prompt_for_download", false);
                options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
                return new ChromeDriver(options);
            }
            case BrowserType.Firefox:
            {
                var options = new FirefoxOptions();
                options.SetPreference("browser.download.folderList", 2);
                options.SetPreference("browser.download.dir", DownloadDir);
                options.SetPreference("browser.download.useDownloadDir", true);
                options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "application/pdf");
                options.SetPreference("pdfjs.disabled", true);
                return new FirefoxDriver(options);
            }
            case BrowserType.Edge:
            {
                var options = new EdgeOptions();
                options.AddUserProfilePreference("download.default_directory", DownloadDir);
                options.AddUserProfilePreference("download.prompt_for_download", false);
                options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
                return new EdgeDriver(options);
            }

            default: throw new WebDriverException();

        }
    }



}
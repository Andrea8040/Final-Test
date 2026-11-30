using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace FinalTestEpam.Support;

public static class BrowserFactory
{
    public static IWebDriver CreateChromeDriver()
    {
        var options = new ChromeOptions();
        options.PageLoadStrategy = PageLoadStrategy.Eager;
        options.AddArgument("--window-size=1920,1080");

        var headlessSetting = Environment.GetEnvironmentVariable("SAUCEDEMO_HEADLESS");
        if (!string.Equals(headlessSetting, "false", StringComparison.OrdinalIgnoreCase))
        {
            options.AddArgument("--headless=new");
        }

        TestLogger.Log("Starting a new Chrome WebDriver session.");
        return new ChromeDriver(options);
    }
}

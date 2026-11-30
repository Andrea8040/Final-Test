using FinalTestEpam.Pages;
using FinalTestEpam.Support;
using OpenQA.Selenium;

namespace FinalTestEpam.Tests;

public abstract class SauceDemoTestBase
{
    protected const string SiteUrl = "https://www.saucedemo.com/";
    protected IWebDriver Driver { get; private set; } = null!;

    [SetUp]
    public void SetUp()
    {
        Driver = BrowserFactory.CreateChromeDriver();
        Driver.Navigate().GoToUrl(SiteUrl);
        TestLogger.Log($"Navigated to {SiteUrl}");
    }

    [TearDown]
    public void TearDown()
    {
        if (Driver is null)
        {
            return;
        }

        TestLogger.Log("Closing the WebDriver session.");
        try
        {
            Driver.Quit();
        }
        finally
        {
            Driver.Dispose();
        }
    }

    protected void LoginAs(string username, string password)
    {
        var loginPage = new LoginPage(Driver);
        loginPage.EnterUsername(username);
        loginPage.EnterPassword(password);
        loginPage.Submit();
    }
}

using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FinalTestEpam.Pages;

public abstract class PageObject
{
    protected PageObject(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    protected IWebDriver Driver { get; }
    protected WebDriverWait Wait { get; }

    protected IWebElement WaitUntilVisible(By locator)
    {
        var element = Wait.Until(driver =>
            driver.FindElements(locator).FirstOrDefault(candidate => candidate.Displayed));

        return element ?? throw new WebDriverTimeoutException(
            $"Element '{locator}' did not become visible within the timeout.");
    }

    protected bool IsVisible(By locator) =>
        Driver.FindElements(locator).Any(element => element.Displayed);
}

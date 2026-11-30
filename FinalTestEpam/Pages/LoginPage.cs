using OpenQA.Selenium;
using FinalTestEpam.Support;

namespace FinalTestEpam.Pages;

public sealed class LoginPage : PageObject
{
    private static readonly By UsernameInput = By.CssSelector("[data-test='username']");
    private static readonly By PasswordInput = By.CssSelector("[data-test='password']");
    private static readonly By LoginButton = By.CssSelector("[data-test='login-button']");
    private static readonly By ErrorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public void EnterUsername(string username)
    {
        var input = WaitUntilVisible(UsernameInput);
        input.Clear();
        input.SendKeys(username);
        TestLogger.Log("Entered the username.");
    }

    public void EnterPassword(string password)
    {
        var input = WaitUntilVisible(PasswordInput);
        input.Clear();
        input.SendKeys(password);
        TestLogger.Log("Entered the password.");
    }

    public void ClearPassword()
    {
        var input = WaitUntilVisible(PasswordInput);
        input.Click();
        input.SendKeys(Keys.Control + "a");
        input.SendKeys(Keys.Backspace);
        TestLogger.Log("Cleared the password field.");
    }

    public void Submit()
    {
        WaitUntilVisible(LoginButton).Click();
        TestLogger.Log("Clicked the Login button.");
    }

    public string WaitForErrorMessage() => WaitUntilVisible(ErrorMessage).Text;
}

using FinalTestEpam.Pages;
using NUnit.Framework;

namespace FinalTestEpam.Tests;

[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Parallelizable(ParallelScope.All)]
public sealed class LoginTests : SauceDemoTestBase
{
    private static IEnumerable<TestCaseData> MissingPasswordCases()
    {
        yield return new TestCaseData("standard_user", "secret_sauce")
            .SetName("UC1_ShowsPasswordRequiredWhenPasswordIsCleared");
    }

    private static IEnumerable<TestCaseData> StandardUserCases()
    {
        var username = Environment.GetEnvironmentVariable("SAUCEDEMO_USERNAME") ?? "standard_user";
        var password = Environment.GetEnvironmentVariable("SAUCEDEMO_PASSWORD") ?? "secret_sauce";

        yield return new TestCaseData(username, password)
            .SetName("UC2_StandardUserCanSeeInventory");
    }

    [TestCaseSource(nameof(MissingPasswordCases))]
    public void UC1_ShowsPasswordRequiredWhenPasswordIsCleared(string username, string password)
    {
        var loginPage = new LoginPage(Driver);
        loginPage.EnterUsername(username);
        loginPage.EnterPassword(password);
        loginPage.ClearPassword();
        loginPage.Submit();

        var errorMessage = loginPage.WaitForErrorMessage();
        Assert.That(errorMessage, Does.Contain("Password is required"));
    }

    [TestCaseSource(nameof(StandardUserCases))]
    public void UC2_StandardUserSeesMainPage(string username, string password)
    {
        LoginAs(username, password);
        var inventoryPage = new InventoryPage(Driver);
        inventoryPage.WaitUntilLoaded();

        Assert.Multiple(() =>
        {
            Assert.That(inventoryPage.HasBurgerMenu, Is.True, "Burger menu button should be displayed.");
            Assert.That(inventoryPage.HasBrandLabel, Is.True, "The 'Swag Labs' label should be displayed.");
            Assert.That(inventoryPage.HasShoppingCart, Is.True, "Shopping cart icon should be displayed.");
            Assert.That(inventoryPage.HasSortDropdown, Is.True, "Sorting dropdown should be displayed.");
            Assert.That(inventoryPage.HasInventoryItems, Is.True, "Inventory items should be displayed.");
        });
    }
}

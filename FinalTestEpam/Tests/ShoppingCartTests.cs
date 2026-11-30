using FinalTestEpam.Pages;
using NUnit.Framework;

namespace FinalTestEpam.Tests;

[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Parallelizable(ParallelScope.All)]
public sealed class ShoppingCartTests : SauceDemoTestBase
{
    private static IEnumerable<TestCaseData> ProductCases()
    {
        yield return new TestCaseData("Sauce Labs Backpack", "sauce-labs-backpack")
            .SetName("UC3_AddsBackpackAndUpdatesCartCount");
        yield return new TestCaseData("Sauce Labs Bike Light", "sauce-labs-bike-light")
            .SetName("UC3_AddsBikeLightAndUpdatesCartCount");
    }

    [TestCaseSource(nameof(ProductCases))]
    public void UC3_AddingProductUpdatesShoppingCartCount(string productName, string productSlug)
    {
        var username = Environment.GetEnvironmentVariable("SAUCEDEMO_USERNAME") ?? "standard_user";
        var password = Environment.GetEnvironmentVariable("SAUCEDEMO_PASSWORD") ?? "secret_sauce";
        LoginAs(username, password);

        var inventoryPage = new InventoryPage(Driver);
        inventoryPage.WaitUntilLoaded();
        inventoryPage.OpenProduct(productName);

        var productDetailsPage = new ProductDetailsPage(Driver);
        Assert.That(productDetailsPage.WaitForProductName(), Is.EqualTo(productName));
        productDetailsPage.AddToCart(productSlug);

        Assert.That(productDetailsPage.WaitForCartCount(), Is.EqualTo("1"));
    }
}

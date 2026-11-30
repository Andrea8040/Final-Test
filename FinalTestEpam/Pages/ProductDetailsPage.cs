using OpenQA.Selenium;
using FinalTestEpam.Support;

namespace FinalTestEpam.Pages;

public sealed class ProductDetailsPage : PageObject
{
    private static readonly By ProductName = By.CssSelector("[data-test='inventory-item-name']");
    private static readonly By ShoppingCartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public ProductDetailsPage(IWebDriver driver) : base(driver)
    {
    }

    public string WaitForProductName() => WaitUntilVisible(ProductName).Text;

    public void AddToCart(string productSlug)
    {
        var addButton = By.CssSelector("[data-test='add-to-cart']");
        WaitUntilVisible(addButton).Click();
        TestLogger.Log($"Added product '{productSlug}' to the cart.");
    }

    public string WaitForCartCount() => WaitUntilVisible(ShoppingCartBadge).Text;
}

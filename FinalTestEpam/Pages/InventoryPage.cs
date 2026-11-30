using OpenQA.Selenium;
using FinalTestEpam.Support;

namespace FinalTestEpam.Pages;

public sealed class InventoryPage : PageObject
{
    private static readonly By InventoryList = By.CssSelector("[data-test='inventory-list']");
    private static readonly By BurgerMenuButton = By.Id("react-burger-menu-btn");
    private static readonly By BrandLabel = By.ClassName("app_logo");
    private static readonly By ShoppingCart = By.ClassName("shopping_cart_link");
    private static readonly By SortDropdown = By.CssSelector("[data-test='product-sort-container']");
    private static readonly By ProductNames = By.CssSelector("[data-test='inventory-item-name']");

    public InventoryPage(IWebDriver driver) : base(driver)
    {
    }

    public void WaitUntilLoaded()
    {
        WaitUntilVisible(InventoryList);
        TestLogger.Log("Inventory page is loaded.");
    }

    public bool HasBurgerMenu => IsVisible(BurgerMenuButton);
    public bool HasBrandLabel => IsVisible(BrandLabel) &&
                                 Driver.FindElement(BrandLabel).Text == "Swag Labs";
    public bool HasShoppingCart => IsVisible(ShoppingCart);
    public bool HasSortDropdown => IsVisible(SortDropdown);
    public bool HasInventoryItems => Driver.FindElements(ProductNames).Count > 0;

    public void OpenProduct(string productName)
    {
        var product = Wait.Until(driver => driver
            .FindElements(ProductNames)
            .FirstOrDefault(element => element.Displayed && element.Text == productName));

        if (product is null)
        {
            throw new WebDriverTimeoutException(
                $"Product '{productName}' was not found on the inventory page.");
        }

        product.Click();
        TestLogger.Log($"Opened product details for '{productName}'.");
    }
}

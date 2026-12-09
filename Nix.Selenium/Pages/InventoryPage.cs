using Nix.Selenium.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Globalization;

namespace Nix.Selenium.Pages;

internal class InventoryPage(IWebDriver webDriver) : BasePage(webDriver)
{
    private static By PageTitle => By.XPath("//span[normalize-space(text())='Products']");
    private static By SortSelect => By.XPath("//select[@aria-label='Sort products']");
    private static By ProductPrices => By.XPath("//div[@class='inventory_item_price']");
    private static By CartLink => By.CssSelector("[data-test='shopping-cart-link']");
    private static By CartBadge => By.CssSelector("[data-test='shopping-cart-badge']");

    private static By AddToCartButton(string productName) => By.XPath($"{ProductTileXPath(productName)}//button[normalize-space(text())='Add to cart']");
    private static By RemoveButton(string productName) => By.XPath($"{ProductTileXPath(productName)}//button[normalize-space(text())='Remove']");
    private static By ProductPrice(string productName) => By.XPath($"{ProductTileXPath(productName)}//div[@class='inventory_item_price']");

    private static string ProductTileXPath(string productName) => $"//div[@class='inventory_item'][.//div[normalize-space(text())='{productName}']]";

    public bool IsInventoryPageDisplayed()
    {
        return IsDisplayed(PageTitle);
    }

    public InventoryPage AddProductToCart(string productName)
    {
        Click(AddToCartButton(productName));
        return this;
    }

    public InventoryPage RemoveProductFromCart(string productName)
    {
        Click(RemoveButton(productName));
        return this;
    }

    public bool IsProductInCart(string productName)
    {
        return IsDisplayed(RemoveButton(productName), ShortTimeout) && IsHidden(AddToCartButton(productName));
    }

    public InventoryPage SortBy(string optionText)
    {
        new SelectElement(WaitForVisible(SortSelect)).SelectByText(optionText);
        return this;
    }

    public List<decimal> GetDisplayedPrices()
    {
        return [.. GetTexts(ProductPrices).Select(text => text.ToPrice())];
    }

    public decimal GetProductPrice(string productName)
    {
        return GetText(ProductPrice(productName)).ToPrice();
    }

    public int GetCartItemCount()
    {
        return IsDisplayed(CartBadge, ShortTimeout) ? int.Parse(GetText(CartBadge), CultureInfo.InvariantCulture) : 0;
    }

    public CartPage GoToCart()
    {
        Click(CartLink);
        return new CartPage(Driver);
    }
}

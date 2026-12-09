using Nix.Selenium.Helpers;
using OpenQA.Selenium;
using System.Globalization;

namespace Nix.Selenium.Pages;

internal class CartPage(IWebDriver webDriver) : BasePage(webDriver)
{
    private static By CheckoutButton => By.XPath("//button[normalize-space(text())='Checkout']");
    private static By ContinueShoppingButton => By.XPath("//button[normalize-space(text())='Continue Shopping']");
    private static By CartBadge => By.CssSelector("[data-test='shopping-cart-badge']");

    private static By CartItem(string productName) => By.XPath(CartItemXPath(productName));
    private static By ProductPrice(string productName) => By.XPath($"{CartItemXPath(productName)}//div[@class='inventory_item_price']");
    private static By RemoveButton(string productName) => By.XPath($"{CartItemXPath(productName)}//button[normalize-space(text())='Remove']");

    private static string CartItemXPath(string productName) => $"//div[@class='cart_item'][.//div[normalize-space(text())='{productName}']]";

    public bool IsProductListed(string productName)
    {
        return IsDisplayed(CartItem(productName));
    }

    public bool IsProductNotListed(string productName)
    {
        return IsHidden(CartItem(productName));
    }

    public decimal GetProductPrice(string productName)
    {
        return GetText(ProductPrice(productName)).ToPrice();
    }

    public CheckoutStepOnePage ClickCheckout()
    {
        Click(CheckoutButton);
        return new CheckoutStepOnePage(Driver);
    }

    public CartPage RemoveProduct(string productName)
    {
        Click(RemoveButton(productName));
        return this;
    }

    public int GetCartItemCount()
    {
        return IsDisplayed(CartBadge, ShortTimeout) ? int.Parse(GetText(CartBadge), CultureInfo.InvariantCulture) : 0;
    }

    public InventoryPage ClickContinueShopping()
    {
        Click(ContinueShoppingButton);
        return new InventoryPage(Driver);
    }
}

using OpenQA.Selenium;

namespace Nix.Selenium.Helpers;

internal static class WebDriverExtensions
{
    public static IWebElement? FindInteractable(this IWebDriver driver, By locator)
    {
        var element = driver.FindElement(locator);
        return element.Displayed && element.Enabled ? element : null;
    }
}
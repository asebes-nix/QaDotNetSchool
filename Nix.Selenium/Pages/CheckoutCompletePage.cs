using OpenQA.Selenium;

namespace Nix.Selenium.Pages;

internal class CheckoutCompletePage(IWebDriver webDriver) : BasePage(webDriver)
{
    private static By PonyExpressImage => By.XPath("//img[@alt='Pony Express']");

    public bool IsPonyExpressImageDisplayed()
    {
        return IsDisplayed(PonyExpressImage);
    }
}

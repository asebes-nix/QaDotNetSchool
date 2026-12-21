using Nix.Selenium.Helpers;
using OpenQA.Selenium;

namespace Nix.Selenium.Pages;

internal class CheckoutStepTwoPage(IWebDriver webDriver) : BasePage(webDriver)
{
    private static By ItemTotalLabel => By.XPath("//div[starts-with(normalize-space(text()),'Item total')]");
    private static By FinishButton => By.XPath("//button[normalize-space(text())='Finish']");

    public double GetItemTotal()
    {
        return GetText(ItemTotalLabel).Replace("Item total:", "").ToPrice();
    }

    public CheckoutCompletePage ClickFinish()
    {
        Click(FinishButton);
        return new CheckoutCompletePage(Driver);
    }
}

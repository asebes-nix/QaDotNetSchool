using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Nix.Selenium.Pages;

internal abstract class BasePage(IWebDriver webDriver)
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

    // For elements that are allowed to be missing (e.g. the cart badge when the cart is empty).
    protected static readonly TimeSpan ShortTimeout = TimeSpan.FromSeconds(2);

    protected IWebDriver Driver { get; } = webDriver;

    protected void Click(By locator)
    {
        CreateWait().Until(driver =>
        {
            var element = FindInteractable(driver, locator);
            if (element is null)
            {
                return false;
            }

            element.Click();
            return true;
        });
    }

    protected void EnterText(By locator, string text)
    {
        var element = WaitForInteractable(locator);
        element.Clear();
        element.SendKeys(text);
    }

    protected string GetText(By locator)
    {
        return WaitForVisible(locator).Text;
    }

    protected List<string> GetTexts(By locator)
    {
        return CreateWait().Until(driver =>
        {
            var texts = driver.FindElements(locator).Select(element => element.Text).ToList();
            return texts.Count > 0 ? texts : null;
        })!;
    }

    // Waits for the element to appear. Returns false instead of throwing when it never does.
    protected bool IsDisplayed(By locator, TimeSpan? timeout = null)
    {
        try
        {
            WaitForVisible(locator, timeout);
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    // Returns as soon as the element is absent from the DOM or not visible.
    protected bool IsHidden(By locator, TimeSpan? timeout = null)
    {
        try
        {
            return CreateWait(timeout).Until(driver => driver.FindElements(locator).All(element => !element.Displayed));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    protected IWebElement WaitForVisible(By locator, TimeSpan? timeout = null)
    {
        return CreateWait(timeout).Until(driver =>
        {
            var element = driver.FindElement(locator);
            return element.Displayed ? element : null;
        })!;
    }

    protected IWebElement WaitForInteractable(By locator, TimeSpan? timeout = null)
    {
        return CreateWait(timeout).Until(driver => FindInteractable(driver, locator))!;
    }

    private static IWebElement? FindInteractable(IWebDriver driver, By locator)
    {
        var element = driver.FindElement(locator);
        return element.Displayed && element.Enabled ? element : null;
    }

    private WebDriverWait CreateWait(TimeSpan? timeout = null)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout);
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(ElementClickInterceptedException));
        return wait;
    }
}

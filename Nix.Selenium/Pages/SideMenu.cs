using OpenQA.Selenium;

namespace Nix.Selenium.Pages;

internal class SideMenu(IWebDriver webDriver) : BasePage(webDriver)
{
    private static By MenuButton => By.XPath("//button[normalize-space(text())='Open Menu']");
    private static By ResetAppStateLink => By.XPath("//a[normalize-space(text())='Reset App State']");

    public SideMenu ResetAppState()
    {
        Click(MenuButton);
        Click(ResetAppStateLink);
        return this;
    }
}

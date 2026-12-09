using OpenQA.Selenium;

namespace Nix.Selenium.Pages;

internal class LoginPage(IWebDriver webDriver) : BasePage(webDriver)
{
    private static By LoginLogo => By.XPath("//div[normalize-space(text())='Swag Labs']");
    private static By UsernameInput => By.XPath("//input[@placeholder='Username']");
    private static By PasswordInput => By.XPath("//input[@placeholder='Password']");
    private static By LoginButton => By.XPath("//input[@value='Login']");
    private static By ErrorMessage => By.CssSelector("[data-test='error']");
    private static By ErrorCloseButton => By.CssSelector("[data-test='error-button']");

    public LoginPage EnterUsername(string username)
    {
        EnterText(UsernameInput, username);
        return this;
    }

    public LoginPage EnterPassword(string password)
    {
        EnterText(PasswordInput, password);
        return this;
    }

    public LoginPage ClickLoginButton()
    {
        Click(LoginButton);
        return this;
    }

    public bool IsLoginLogoDisplayed()
    {
        return IsDisplayed(LoginLogo);
    }

    public string GetErrorMessage()
    {
        return GetText(ErrorMessage);
    }

    public LoginPage CloseErrorMessage()
    {
        Click(ErrorCloseButton);
        return this;
    }
}

using OpenQA.Selenium;

namespace Nix.Selenium.Pages;

internal class CheckoutStepOnePage(IWebDriver webDriver) : BasePage(webDriver)
{
    private static By FirstNameInput => By.XPath("//input[@placeholder='First Name']");
    private static By LastNameInput => By.XPath("//input[@placeholder='Last Name']");
    private static By PostalCodeInput => By.XPath("//input[@placeholder='Zip/Postal Code']");
    private static By ContinueButton => By.XPath("//input[@value='Continue']");

    public CheckoutStepOnePage EnterFirstName(string firstName)
    {
        EnterText(FirstNameInput, firstName);
        return this;
    }

    public CheckoutStepOnePage EnterLastName(string lastName)
    {
        EnterText(LastNameInput, lastName);
        return this;
    }

    public CheckoutStepOnePage EnterPostalCode(string postalCode)
    {
        EnterText(PostalCodeInput, postalCode);
        return this;
    }

    public CheckoutStepTwoPage ClickContinue()
    {
        Click(ContinueButton);
        return new CheckoutStepTwoPage(Driver);
    }
}

using System.Globalization;

namespace Nix.Selenium.Helpers;

internal static class StringExtensions
{
    // Parses texts like "$29.99" or "Item total: $29.99" independent of the machine's culture.
    public static decimal ToPrice(this string text)
    {
        string number = text[(text.LastIndexOf('$') + 1)..];
        return decimal.Parse(number, CultureInfo.InvariantCulture);
    }
}

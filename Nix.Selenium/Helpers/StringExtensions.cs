using System.Globalization;

namespace Nix.Selenium.Helpers;

internal static class StringExtensions
{
    private static readonly CultureInfo PriceCulture = new("en-US");

    // Parses texts like "$29.99" independent of the machine's culture.
    public static double ToPrice(this string text)
    {
        return double.Parse(text, NumberStyles.Currency, PriceCulture);
    }
}

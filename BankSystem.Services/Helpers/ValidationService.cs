using System.Globalization;
using System.Text.RegularExpressions;

namespace BankSystem.Services.Helpers
{
    public static class ValidatorService
    {
        public static bool IsCurrencyValid(this string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                return false;
            }

            string upperCurrencyCode = currencyCode.ToUpperInvariant();

            foreach (var culture in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
            {
                try
                {
                    var region = new RegionInfo(culture.Name);

                    if (region.ISOCurrencySymbol.Equals(upperCurrencyCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                catch (ArgumentException)
                {
                    System.Diagnostics.Debug.WriteLine($"Warning: Could not create RegionInfo for culture '{culture.Name}'.");
                }
            }

            return false;
        }

        public static bool IsEmailValid(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailRegex);
        }
    }
}

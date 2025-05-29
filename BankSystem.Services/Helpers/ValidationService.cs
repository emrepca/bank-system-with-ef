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

            try
            {
                var regionInfo = new RegionInfo(currencyCode.ToUpperInvariant());
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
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

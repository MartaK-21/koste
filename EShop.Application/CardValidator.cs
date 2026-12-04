
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace EShop.Application
{
    public class CardValidator
    {
        public bool ValidateCard(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return false;

            cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

            if (cardNumber.Length < 13 || cardNumber.Length > 19)
                return false;

            if (!cardNumber.All(char.IsDigit))
                return false;

            int sum = 0;
            bool alternate = false;

            for (int i = cardNumber.Length - 1; i >= 0; i--)
            {
                int digit = cardNumber[i] - '0';

                if (alternate)
                {
                    digit *= 2;

                    if (digit > 9)
                        digit -= 9;
                }

                sum += digit;
                alternate = !alternate;
            }

            return (sum % 10 == 0);
        }

        public string GetCardType(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return "Unknown";

            cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

            if (!cardNumber.All(char.IsDigit))
                return "Unknown";

            // Visa
            if (Regex.IsMatch(cardNumber, @"^4(\d{12}|\d{15}|\d{18})$"))
                return "Visa";

            // MasterCard
            if (Regex.IsMatch(cardNumber,
                @"^(5[1-5]\d{14}|(222[1-9]|22[3-9]\d|2[3-6]\d{2}|27(0\d|1\d|20))\d{12})$"))
                return "MasterCard";

            // American Express
            if (Regex.IsMatch(cardNumber, @"^3[47]\d{13}$"))
                return "American Express";

            // Discover
            if (Regex.IsMatch(cardNumber,
                @"^(6011\d{12}|65\d{14}|64[4-9]\d{13})$"))
                return "Discover";

            // JCB
            if (Regex.IsMatch(cardNumber, @"^(352[89]|35[3-8]\d)\d{12}$"))
                return "JCB";

            // Diners Club
            if (Regex.IsMatch(cardNumber, @"^3(0[0-5]|[68])\d{11}$"))
                return "Diners Club";

            // Maestro
            if (Regex.IsMatch(cardNumber, @"^(50|5[6-9]|6\d)\d{10,17}$"))
                return "Maestro";

            return "Unknown";
        }
    }
}

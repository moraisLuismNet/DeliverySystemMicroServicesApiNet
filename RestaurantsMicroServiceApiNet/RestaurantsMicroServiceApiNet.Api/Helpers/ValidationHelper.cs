using System.Text.RegularExpressions;

namespace RestaurantsMicroServiceApiNet.Helpers
{
    public class ValidationHelper
    {
        /// <summary>
        /// Validates if the email is in a correct format
        /// </summary>
        /// <param name="email">The email to validate</param>
        /// <returns>True if the email is valid, false otherwise</returns>
        public bool BeAValidEmailService(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Validates if the password meets security requirements
        /// </summary>
        /// <param name="password">The password to validate</param>
        /// <returns>True if the password is strong, false otherwise</returns>
        public bool BeAStrongPasswordService(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            // At least 8 characters, 1 uppercase, 1 lowercase, 1 number, 1 special character
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
            return Regex.IsMatch(password, pattern);
        }

        /// <summary>
        /// Validates if a name contains only valid characters
        /// </summary>
        /// <param name="name">The name to validate</param>
        /// <returns>True if the name is valid, false otherwise</returns>
        public bool BeAValidNameService(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // Allow letters, spaces, hyphens, and apostrophes
            string pattern = @"^[a-zA-Z\s\-']{2,50}$";
            return Regex.IsMatch(name, pattern);
        }

        /// <summary>
        /// Validates if the price is a positive decimal value
        /// </summary>
        /// <param name="price">The price to validate</param>
        /// <returns>True if the price is valid, false otherwise</returns>
        public bool BeAValidPriceService(decimal price)
        {
            return price > 0 && price <= 999999.99m;
        }

        /// <summary>
        /// Validates if the year is within a reasonable range
        /// </summary>
        /// <param name="year">The year to validate</param>
        /// <returns>True if the year is valid, false otherwise</returns>
        public bool BeAValidYearService(int year)
        {
            return year >= 1900 && year <= DateTime.Now.Year + 10;
        }

        /// <summary>
        /// Validates if a phone number is in a correct format
        /// </summary>
        /// <param name="phoneNumber">The phone number to validate</param>
        /// <returns>True if the phone number is valid, false otherwise</returns>
        public bool BeAValidPhoneNumberService(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            // Accept formats: (123) 456-7890, 123-456-7890, 1234567890, +1234567890
            string pattern = @"^[\+]?[(]?[0-9]{1,3}[)]?[-\s\.]?[(]?[0-9]{1,4}[)]?[-\s\.]?[0-9]{1,4}[-\s\.]?[0-9]{1,9}$";
            return Regex.IsMatch(phoneNumber, pattern);
        }

        /// <summary>
        /// Validates if the stock quantity is valid
        /// </summary>
        /// <param name="stock">The stock quantity to validate</param>
        /// <returns>True if the stock is valid, false otherwise</returns>
        public bool BeAValidStockService(int stock)
        {
            return stock >= 0 && stock <= 999999;
        }

        /// <summary>
        /// Validates if a URL is in a correct format
        /// </summary>
        /// <param name="url">The URL to validate</param>
        /// <returns>True if the URL is valid, false otherwise</returns>
        public bool BeAValidUrlService(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult) 
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}

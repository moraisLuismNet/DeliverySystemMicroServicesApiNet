using System.Text.RegularExpressions;

namespace UsersManagementMicroServiceApiNet.Helpers
{
    public class ValidationHelper
    {
        public bool BeAValidEmailService(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        public bool BeAStrongPasswordService(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
            return Regex.IsMatch(password, pattern);
        }

        public bool BeAValidNameService(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            string pattern = @"^[a-zA-Z\s\-']{2,50}$";
            return Regex.IsMatch(name, pattern);
        }
    }
}

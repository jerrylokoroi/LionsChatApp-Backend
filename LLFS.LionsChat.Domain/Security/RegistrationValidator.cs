using System.Text.RegularExpressions;

namespace LLFS.LionsChat.Domain.Validation;

public static class RegistrationValidator
{
    public static bool IsValidUserName(string userName)
    {
        return !string.IsNullOrWhiteSpace(userName) &&
               userName.Length >= 3 && userName.Length <= 40;
    }

    public static bool IsValidPassword(string password)
    {
        return password.Length >= 8 &&
               Regex.IsMatch(password, @"\d") &&            
               Regex.IsMatch(password, @"[A-Z]") &&         
               Regex.IsMatch(password, @"[!@#$%^&*(),.?\:{ }|<>]"); 
    }
}

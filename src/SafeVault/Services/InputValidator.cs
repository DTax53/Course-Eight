using System.Text.RegularExpressions;

namespace SafeVault.Services;

public static class InputValidator
{
    public static string SanitizeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");

        var cleaned = Regex.Replace(username, @"[^a-zA-Z0-9_-]", "");

        if (cleaned.Length == 0)
            throw new ArgumentException("Username contains no valid characters.");

        return cleaned;
    }

    public static string ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.");

        if (!Regex.IsMatch(email, @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"))
            throw new ArgumentException("Invalid email.");

        return email;
    }
}

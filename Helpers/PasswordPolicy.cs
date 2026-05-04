using System.Text.RegularExpressions;

namespace OgrenciDersYonetim.Helpers;

public static class PasswordPolicy
{
    public const int MinimumLength = 12;
    public const int MaximumLength = 100;
    public const string StrongPasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\w\s])[^\s]{12,100}$";
    public const string ValidationMessage = "Şifre en az 12 karakter olmalı; büyük harf, küçük harf, rakam ve özel karakter içermelidir. Boşluk kullanılamaz.";

    private static readonly Regex StrongPasswordRegex = new(
        StrongPasswordPattern,
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool TryValidate(string? password, out string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            errorMessage = "Şifre zorunludur.";
            return false;
        }

        if (password.Length < MinimumLength)
        {
            errorMessage = $"Şifre en az {MinimumLength} karakter olmalıdır.";
            return false;
        }

        if (password.Length > MaximumLength)
        {
            errorMessage = $"Şifre en fazla {MaximumLength} karakter olabilir.";
            return false;
        }

        if (password.Any(char.IsWhiteSpace))
        {
            errorMessage = "Şifre içinde boşluk kullanılamaz.";
            return false;
        }

        if (!password.Any(char.IsUpper))
        {
            errorMessage = "Şifre en az bir büyük harf içermelidir.";
            return false;
        }

        if (!password.Any(char.IsLower))
        {
            errorMessage = "Şifre en az bir küçük harf içermelidir.";
            return false;
        }

        if (!password.Any(char.IsDigit))
        {
            errorMessage = "Şifre en az bir rakam içermelidir.";
            return false;
        }

        if (!password.Any(ch => char.IsPunctuation(ch) || char.IsSymbol(ch)))
        {
            errorMessage = "Şifre en az bir özel karakter içermelidir.";
            return false;
        }

        if (!StrongPasswordRegex.IsMatch(password))
        {
            errorMessage = ValidationMessage;
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}

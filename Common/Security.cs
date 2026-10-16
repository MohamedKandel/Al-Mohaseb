using System;
using Encryptor;

namespace Al_Mohaseb_API.Common;

public class Security
{
    private const int MinLength = 8;

    private static Security? _instance;

    private Security(){}

    public static Security GetSecurity()
    {
        if(_instance == null)
        {
            _instance = new Security();
        }
        return _instance;
    }

    private void SetupCipher(out Encryption cipher)
    {
        var key = Environment.GetEnvironmentVariable("APP_ENC_KEY")
          ?? throw new InvalidOperationException("APP_ENC_KEY is not set.");

        cipher = Encryption.FromBase64Key(key);
    }

    public string Encrypt(string plainText, string purpose)
    {
        SetupCipher(out var cipher);

        return cipher.Encrypt(plainText, purpose);
    }

    public string Decrypt(string encryptedText, string purpose)
    {
        SetupCipher(out var cipher);

        return cipher.Decrypt(encryptedText, purpose);
    }

    public bool PasswordValidation(string password)
    {
        return Validate(password).Count == 0;
    }

    public IReadOnlyList<string> Validate(string? password)
    {
        var errors = new List<string>();

        if (string.IsNullOrEmpty(password))
        {
            errors.Add("Password is required.");
            return errors;
        }

        if (password.Length < MinLength)
            errors.Add($"Password must be at least {MinLength} characters long.");

        if (!password.Any(char.IsUpper))
            errors.Add("Password must contain at least one uppercase letter.");

        if (!password.Any(char.IsLower))
            errors.Add("Password must contain at least one lowercase letter.");

        if (!password.Any(char.IsDigit))
            errors.Add("Password must contain at least one number.");

        if (!password.Any(IsSpecialCharacter))
            errors.Add("Password must contain at least one special character (e.g. @, #, $).");

        return errors;
    }

    private bool IsSpecialCharacter(char c) =>
        !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c);
}
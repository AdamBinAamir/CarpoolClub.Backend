using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace CarpoolClub.Application.Common.Security;

/// <summary>
/// Hashes passwords with ASP.NET Core's PBKDF2 hasher. Accounts created before hashing was added
/// still hold plain-text passwords, so Verify accepts an exact plain-text match for them and
/// reports that a rehash is needed. The caller stores the new hash on the next successful login.
/// </summary>
public static class PasswordHelper
{
    private static readonly PasswordHasher<object> Hasher = new();

    public static string Hash(string password) => Hasher.HashPassword(null!, password);

    public static bool Verify(string stored, string password, out bool needsRehash)
    {
        needsRehash = false;
        if (string.IsNullOrEmpty(stored) || string.IsNullOrEmpty(password)) return false;

        PasswordVerificationResult result;
        try
        {
            result = Hasher.VerifyHashedPassword(null!, stored, password);
        }
        catch (FormatException)
        {
            // Not a hash this hasher wrote (a legacy plain-text value), so fall through to the plain-text check.
            result = PasswordVerificationResult.Failed;
        }

        switch (result)
        {
            case PasswordVerificationResult.Success:
                return true;
            case PasswordVerificationResult.SuccessRehashNeeded:
                needsRehash = true;
                return true;
        }

        // Legacy plain-text password: accept an exact match and mark it for rehash.
        var storedBytes = Encoding.UTF8.GetBytes(stored);
        var givenBytes = Encoding.UTF8.GetBytes(password);
        if (storedBytes.Length == givenBytes.Length && CryptographicOperations.FixedTimeEquals(storedBytes, givenBytes))
        {
            needsRehash = true;
            return true;
        }
        return false;
    }
}

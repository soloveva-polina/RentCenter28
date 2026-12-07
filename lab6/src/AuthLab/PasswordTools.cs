using System.Security.Cryptography;
namespace AuthLab;
public static class PasswordTools
{
    public static string Hash(string value)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(value, salt, 600000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }
    public static bool Verify(string value, string stored)
    {
        var p = stored.Split(':');
        if (p.Length != 2) return false;
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(value, Convert.FromBase64String(p[0]), 600000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(p[1]));
    }
}

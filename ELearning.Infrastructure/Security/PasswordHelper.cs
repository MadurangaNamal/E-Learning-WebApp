using BCrypt.Net;

namespace ELearning.Infrastructure.Security;

public static class PasswordHelper
{
    private const int WorkFactor = 12; // Cost factor for hashing

    public static string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public static bool Verify(string password, string storedHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, storedHash);
        }
        catch (SaltParseException)
        {
            return false;
        }
    }
}

namespace UrlService.Helpers;

public static class ShortCodeGenerator
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private static readonly Random Random = new();

    /// <summary>
    /// Generate a random short code
    /// </summary>
    public static string Generate(int length = 6)
    {
        var code = new char[length];
        lock (Random)
        {
            for (int i = 0; i < length; i++)
            {
                code[i] = Alphabet[Random.Next(Alphabet.Length)];
            }
        }
        return new string(code);
    }

    /// <summary>
    /// Validate custom alias format
    /// </summary>
    public static bool IsValidCustomAlias(string alias)
    {
        if (string.IsNullOrWhiteSpace(alias))
            return false;

        if (alias.Length < 3 || alias.Length > 20)
            return false;

        return alias.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_');
    }
}

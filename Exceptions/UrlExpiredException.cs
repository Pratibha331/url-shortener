namespace URLShortener.Exceptions;

/// <summary>
/// Exception thrown when a short URL has expired
/// </summary>
public class UrlExpiredException : Exception
{
    public UrlExpiredException(string shortCode) 
        : base($"Short URL with code '{shortCode}' has expired.")
    {
    }
}

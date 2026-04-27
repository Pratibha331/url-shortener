namespace URLShortener.Exceptions;

/// <summary>
/// Exception thrown when a short URL is not found
/// </summary>
public class UrlNotFoundException : Exception
{
    public UrlNotFoundException(string shortCode) 
        : base($"Short URL with code '{shortCode}' not found.")
    {
    }
}

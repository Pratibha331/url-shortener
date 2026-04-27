namespace URLShortener.Exceptions;

/// <summary>
/// Exception thrown when the provided URL is invalid
/// </summary>
public class InvalidUrlException : Exception
{
    public InvalidUrlException(string url) 
        : base($"The provided URL '{url}' is invalid.")
    {
    }
}

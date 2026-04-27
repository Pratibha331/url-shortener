namespace URLShortener.Exceptions;

/// <summary>
/// Exception thrown when a short code is already in use
/// </summary>
public class DuplicateShortCodeException : Exception
{
    public DuplicateShortCodeException(string shortCode) 
        : base($"Short code '{shortCode}' is already in use. Please choose a different one.")
    {
    }
}

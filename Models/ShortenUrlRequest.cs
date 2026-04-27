namespace URLShortener.Models;

/// <summary>
/// Request model for shortening a URL
/// </summary>
public class ShortenUrlRequest
{
    /// <summary>
    /// The long URL to be shortened
    /// </summary>
    public required string LongUrl { get; set; }

    /// <summary>
    /// Optional custom short code (6-8 characters). If not provided, a random one will be generated
    /// </summary>
    public string? CustomCode { get; set; }

    /// <summary>
    /// Optional expiration time in minutes. If not provided, the link won't expire
    /// </summary>
    public int? ExpirationMinutes { get; set; }
}

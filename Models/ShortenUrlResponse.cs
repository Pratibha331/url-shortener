namespace URLShortener.Models;

/// <summary>
/// Response model after shortening a URL
/// </summary>
public class ShortenUrlResponse
{
    /// <summary>
    /// The short code that was generated or provided
    /// </summary>
    public required string ShortCode { get; set; }

    /// <summary>
    /// The shortened URL (full URL)
    /// </summary>
    public required string ShortenedUrl { get; set; }

    /// <summary>
    /// The original long URL
    /// </summary>
    public required string OriginalUrl { get; set; }

    /// <summary>
    /// The date and time when the short URL was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// The expiration date if any (null if no expiration)
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}

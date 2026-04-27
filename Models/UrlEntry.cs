namespace URLShortener.Models;

/// <summary>
/// Internal model representing a stored URL mapping
/// </summary>
public class UrlEntry
{
    /// <summary>
    /// The short code identifier
    /// </summary>
    public required string ShortCode { get; set; }

    /// <summary>
    /// The original long URL
    /// </summary>
    public required string OriginalUrl { get; set; }

    /// <summary>
    /// Total number of times this short URL has been accessed
    /// </summary>
    public int ClickCount { get; set; }

    /// <summary>
    /// The date and time when the short URL was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// The last time this short URL was accessed (null if never accessed)
    /// </summary>
    public DateTime? LastAccessedAt { get; set; }

    /// <summary>
    /// The expiration date if any (null if no expiration)
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Indicates whether the link has expired
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
}

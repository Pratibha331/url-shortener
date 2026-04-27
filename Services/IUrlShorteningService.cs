using URLShortener.Models;

namespace URLShortener.Services;

/// <summary>
/// Interface for URL shortening service
/// </summary>
public interface IUrlShorteningService
{
    /// <summary>
    /// Shortens a long URL and returns a response with the short code
    /// </summary>
    /// <param name="request">The request containing the long URL and optional custom code</param>
    /// <returns>Response with shortened URL details</returns>
    Task<ShortenUrlResponse> ShortenUrlAsync(ShortenUrlRequest request);

    /// <summary>
    /// Gets the original URL for a given short code and increments the click count
    /// </summary>
    /// <param name="shortCode">The short code</param>
    /// <returns>The original URL</returns>
    Task<string> GetOriginalUrlAsync(string shortCode);

    /// <summary>
    /// Gets statistics for a given short code
    /// </summary>
    /// <param name="shortCode">The short code</param>
    /// <returns>Statistics including click count and metadata</returns>
    Task<UrlStatistics> GetStatisticsAsync(string shortCode);

    /// <summary>
    /// Checks if a short code exists
    /// </summary>
    /// <param name="shortCode">The short code to check</param>
    /// <returns>True if the short code exists and is not expired, false otherwise</returns>
    Task<bool> ExistsAsync(string shortCode);
}

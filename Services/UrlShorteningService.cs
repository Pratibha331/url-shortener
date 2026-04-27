using URLShortener.Exceptions;
using URLShortener.Models;

namespace URLShortener.Services;

/// <summary>
/// Implementation of URL shortening service using in-memory storage
/// </summary>
public class UrlShorteningService : IUrlShorteningService
{
    // In-memory storage of short code -> URL mapping
    private readonly Dictionary<string, UrlEntry> _urlStore = new();

    // Lock object for thread-safe operations
    private readonly object _lockObject = new object();

    // Configuration
    private const string AllowedCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int DefaultShortCodeLength = 6;

    public Task<ShortenUrlResponse> ShortenUrlAsync(ShortenUrlRequest request)
    {
        ValidateUrl(request.LongUrl);

        lock (_lockObject)
        {
            string shortCode;

            // Use custom code if provided, otherwise generate a new one
            if (!string.IsNullOrWhiteSpace(request.CustomCode))
            {
                shortCode = request.CustomCode.Trim();

                // Validate custom code format
                if (!IsValidShortCode(shortCode))
                {
                    throw new InvalidOperationException("Custom code must be 3-8 characters long and contain only alphanumeric characters.");
                }

                // Check if custom code already exists
                if (_urlStore.ContainsKey(shortCode))
                {
                    throw new DuplicateShortCodeException(shortCode);
                }
            }
            else
            {
                // Generate a unique short code
                shortCode = GenerateUniqueShortCode();
            }

            // Calculate expiration if specified
            DateTime? expiresAt = null;
            if (request.ExpirationMinutes.HasValue && request.ExpirationMinutes.Value > 0)
            {
                expiresAt = DateTime.UtcNow.AddMinutes(request.ExpirationMinutes.Value);
            }

            // Create the URL entry
            var entry = new UrlEntry
            {
                ShortCode = shortCode,
                OriginalUrl = request.LongUrl,
                ClickCount = 0,
                CreatedAt = DateTime.UtcNow,
                LastAccessedAt = null,
                ExpiresAt = expiresAt
            };

            // Store the entry
            _urlStore[shortCode] = entry;

            // Build the shortened URL (assuming running on localhost)
            var shortenedUrl = $"http://localhost:5000/{shortCode}";

            return Task.FromResult(new ShortenUrlResponse
            {
                ShortCode = shortCode,
                ShortenedUrl = shortenedUrl,
                OriginalUrl = request.LongUrl,
                CreatedAt = entry.CreatedAt,
                ExpiresAt = expiresAt
            });
        }
    }

    public Task<string> GetOriginalUrlAsync(string shortCode)
    {
        if (string.IsNullOrWhiteSpace(shortCode))
        {
            throw new UrlNotFoundException(shortCode);
        }

        lock (_lockObject)
        {
            if (!_urlStore.TryGetValue(shortCode, out var entry))
            {
                throw new UrlNotFoundException(shortCode);
            }

            // Check if the URL has expired
            if (entry.IsExpired)
            {
                throw new UrlExpiredException(shortCode);
            }

            // Update access statistics
            entry.ClickCount++;
            entry.LastAccessedAt = DateTime.UtcNow;

            return Task.FromResult(entry.OriginalUrl);
        }
    }

    public Task<UrlStatistics> GetStatisticsAsync(string shortCode)
    {
        if (string.IsNullOrWhiteSpace(shortCode))
        {
            throw new UrlNotFoundException(shortCode);
        }

        lock (_lockObject)
        {
            if (!_urlStore.TryGetValue(shortCode, out var entry))
            {
                throw new UrlNotFoundException(shortCode);
            }

            return Task.FromResult(new UrlStatistics
            {
                ShortCode = entry.ShortCode,
                OriginalUrl = entry.OriginalUrl,
                ClickCount = entry.ClickCount,
                CreatedAt = entry.CreatedAt,
                LastAccessedAt = entry.LastAccessedAt,
                ExpiresAt = entry.ExpiresAt
            });
        }
    }

    public Task<bool> ExistsAsync(string shortCode)
    {
        if (string.IsNullOrWhiteSpace(shortCode))
        {
            return Task.FromResult(false);
        }

        lock (_lockObject)
        {
            var exists = _urlStore.TryGetValue(shortCode, out var entry) && !entry.IsExpired;
            return Task.FromResult(exists);
        }
    }

    /// <summary>
    /// Generates a unique short code
    /// </summary>
    private string GenerateUniqueShortCode()
    {
        var random = new Random();
        while (true)
        {
            var code = new string(Enumerable
                .Range(0, DefaultShortCodeLength)
                .Select(_ => AllowedCharacters[random.Next(AllowedCharacters.Length)])
                .ToArray());

            if (!_urlStore.ContainsKey(code))
            {
                return code;
            }
        }
    }

    /// <summary>
    /// Validates if the provided short code format is correct
    /// </summary>
    private static bool IsValidShortCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length < 3 || code.Length > 8)
        {
            return false;
        }

        return code.All(c => char.IsLetterOrDigit(c));
    }

    /// <summary>
    /// Validates if the provided URL is valid
    /// </summary>
    private static void ValidateUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new InvalidUrlException(url ?? "null");
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uriResult) ||
            (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidUrlException(url);
        }
    }
}

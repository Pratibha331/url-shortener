using Microsoft.AspNetCore.Mvc;
using URLShortener.Exceptions;
using URLShortener.Models;
using URLShortener.Services;

namespace URLShortener.Controllers;

/// <summary>
/// API controller for URL shortening operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UrlsController : ControllerBase
{
    private readonly IUrlShorteningService _urlShorteningService;

    public UrlsController(IUrlShorteningService urlShorteningService)
    {
        _urlShorteningService = urlShorteningService ?? throw new ArgumentNullException(nameof(urlShorteningService));
    }

    /// <summary>
    /// Shortens a long URL
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/urls/shorten
    ///     {
    ///         "longUrl": "https://www.example.com/very/long/url/path",
    ///         "customCode": "mycode",  // optional
    ///         "expirationMinutes": 1440  // optional (24 hours)
    ///     }
    /// </remarks>
    /// <param name="request">The URL shortening request</param>
    /// <returns>The shortened URL response</returns>
    /// <response code="200">Returns the shortened URL details</response>
    /// <response code="400">If the URL is invalid or custom code is already in use</response>
    [HttpPost("shorten")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ShortenUrlResponse>> ShortenUrl([FromBody] ShortenUrlRequest request)
    {
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.LongUrl))
            {
                return BadRequest(new { error = "Long URL is required." });
            }

            var response = await _urlShorteningService.ShortenUrlAsync(request);
            return Ok(response);
        }
        catch (InvalidUrlException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (DuplicateShortCodeException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Redirects to the original URL using a short code
    /// </summary>
    /// <remarks>
    /// This endpoint will redirect the user to the original long URL if the short code exists.
    /// It also increments the click counter for tracking purposes.
    /// </remarks>
    /// <param name="shortCode">The short code to look up</param>
    /// <returns>Redirect to the original URL</returns>
    /// <response code="301">Redirects to the original URL</response>
    /// <response code="404">If the short code is not found or has expired</response>
    [HttpGet("{shortCode}")]
    [ProducesResponseType(StatusCodes.Status301MovedPermanently)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FollowLink(string shortCode)
    {
        try
        {
            var originalUrl = await _urlShorteningService.GetOriginalUrlAsync(shortCode);
            return RedirectPermanent(originalUrl);
        }
        catch (UrlNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (UrlExpiredException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Gets statistics for a shortened URL
    /// </summary>
    /// <remarks>
    /// Returns click count, creation date, last access date, and expiration information.
    /// </remarks>
    /// <param name="shortCode">The short code to get statistics for</param>
    /// <returns>URL statistics</returns>
    /// <response code="200">Returns the URL statistics</response>
    /// <response code="404">If the short code is not found</response>
    [HttpGet("stats/{shortCode}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UrlStatistics>> GetStatistics(string shortCode)
    {
        try
        {
            var statistics = await _urlShorteningService.GetStatisticsAsync(shortCode);
            return Ok(statistics);
        }
        catch (UrlNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Checks if a short code exists
    /// </summary>
    /// <param name="shortCode">The short code to check</param>
    /// <returns>Boolean indicating existence</returns>
    /// <response code="200">Returns whether the short code exists</response>
    [HttpGet("exists/{shortCode}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<object>> CheckExists(string shortCode)
    {
        var exists = await _urlShorteningService.ExistsAsync(shortCode);
        return Ok(new { shortCode, exists });
    }
}

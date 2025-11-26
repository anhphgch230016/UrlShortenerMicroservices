using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UrlService.DTOs;
using UrlService.Services;

namespace UrlService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UrlsController : ControllerBase
{
    private readonly IUrlService _urlService;
    private readonly ILogger<UrlsController> _logger;

    public UrlsController(IUrlService urlService, ILogger<UrlsController> logger)
    {
        _urlService = urlService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new short URL (Authenticated)
    /// </summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(UrlDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateShortUrl([FromBody] CreateUrlDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await _urlService.CreateShortUrlAsync(dto, userId, baseUrl);

            return CreatedAtAction(nameof(GetUrlInfo), new { shortCode = result.ShortCode }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating short URL");
            return StatusCode(500, new { error = "An error occurred while creating short URL" });
        }
    }

    /// <summary>
    /// Redirect to original URL (Public)
    /// </summary>
    [AllowAnonymous]
    [HttpGet("/{shortCode}")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RedirectToOriginal(string shortCode)
    {
        try
        {
            var originalUrl = await _urlService.GetOriginalUrlAsync(shortCode);

            if (originalUrl == null)
            {
                return NotFound(new { error = "Short URL not found or expired" });
            }

            return Redirect(originalUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error redirecting short code: {ShortCode}", shortCode);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    /// <summary>
    /// Get URL information by short code (Public)
    /// </summary>
    [AllowAnonymous]
    [HttpGet("info/{shortCode}")]
    [ProducesResponseType(typeof(UrlDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUrlInfo(string shortCode)
    {
        try
        {
            var url = await _urlService.GetUrlByShortCodeAsync(shortCode);

            if (url == null)
            {
                return NotFound(new { error = "Short URL not found" });
            }

            return Ok(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting URL info: {ShortCode}", shortCode);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    /// <summary>
    /// Get all URLs for authenticated user
    /// </summary>
    [Authorize]
    [HttpGet("my-urls")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyUrls([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var urls = await _urlService.GetUserUrlsAsync(userId, page, pageSize);
            var totalCount = await _urlService.GetUserUrlCountAsync(userId);

            var response = new
            {
                data = urls,
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user URLs");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    /// <summary>
    /// Get URL by ID (Authenticated)
    /// </summary>
    [Authorize]
    [HttpGet("details/{id}")]
    [ProducesResponseType(typeof(UrlDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var url = await _urlService.GetUrlByIdAsync(id, userId);

            if (url == null)
            {
                return NotFound(new { error = "URL not found" });
            }

            return Ok(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting URL by ID: {UrlId}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    /// <summary>
    /// Update URL (Authenticated)
    /// </summary>
    [Authorize]
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UrlDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUrl(int id, [FromBody] UpdateUrlDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _urlService.UpdateUrlAsync(id, userId, dto);

            if (result == null)
            {
                return NotFound(new { error = "URL not found" });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating URL: {UrlId}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    /// <summary>
    /// Delete URL (Authenticated)
    /// </summary>
    [Authorize]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUrl(int id)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var deleted = await _urlService.DeleteUrlAsync(id, userId);

            if (!deleted)
            {
                return NotFound(new { error = "URL not found" });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting URL: {UrlId}", id);
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    /// <summary>
    /// Get user statistics (Authenticated)
    /// </summary>
    [Authorize]
    [HttpGet("stats")]
    [ProducesResponseType(typeof(UrlStatsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var stats = await _urlService.GetUserStatsAsync(userId);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting statistics");
            return StatusCode(500, new { error = "An error occurred" });
        }
    }

    /// <summary>
    /// Health check endpoint (Public)
    /// </summary>
    [AllowAnonymous]
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            service = "UrlService",
            timestamp = DateTime.UtcNow
        });
    }
}
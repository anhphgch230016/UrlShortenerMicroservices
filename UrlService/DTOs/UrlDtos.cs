using System.ComponentModel.DataAnnotations;

namespace UrlService.DTOs;

/// <summary>
/// DTO for creating a new short URL
/// </summary>
public class CreateUrlDto
{
    [Required(ErrorMessage = "Original URL is required")]
    [Url(ErrorMessage = "Invalid URL format")]
    public string OriginalUrl { get; set; } = string.Empty;

    [MinLength(3, ErrorMessage = "Custom alias must be at least 3 characters")]
    [MaxLength(20, ErrorMessage = "Custom alias must not exceed 20 characters")]
    [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Custom alias can only contain letters, numbers, hyphens, and underscores")]
    public string? CustomAlias { get; set; }

    [MaxLength(200, ErrorMessage = "Title must not exceed 200 characters")]
    public string? Title { get; set; }

    public DateTime? ExpiresAt { get; set; }
}

/// <summary>
/// DTO for updating an existing URL
/// </summary>
public class UpdateUrlDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? ExpiresAt { get; set; }
}

/// <summary>
/// DTO for URL response
/// </summary>
public class UrlDto
{
    public int Id { get; set; }
    public string OriginalUrl { get; set; } = string.Empty;
    public string ShortCode { get; set; } = string.Empty;
    public string ShortUrl { get; set; } = string.Empty;
    public string? CustomAlias { get; set; }
    public string? Title { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public int ClickCount { get; set; }
    public DateTime? LastAccessedAt { get; set; }
}

/// <summary>
/// DTO for URL statistics
/// </summary>
public class UrlStatsDto
{
    public int TotalUrls { get; set; }
    public int ActiveUrls { get; set; }
    public int TotalClicks { get; set; }
    public int UrlsCreatedToday { get; set; }
}
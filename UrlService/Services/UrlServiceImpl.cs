using Microsoft.EntityFrameworkCore;
using UrlService.Data;
using UrlService.DTOs;
using UrlService.Helpers;
using UrlService.Models;

namespace UrlService.Services;

public class UrlServiceImpl : IUrlService
{
    private readonly UrlDbContext _context;
    private readonly ILogger<UrlServiceImpl> _logger;

    public UrlServiceImpl(UrlDbContext context, ILogger<UrlServiceImpl> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<UrlDto> CreateShortUrlAsync(CreateUrlDto dto, string userId, string baseUrl)
    {
        _logger.LogInformation("Creating short URL for user {UserId}", userId);

        // Validate URL format
        if (!Uri.TryCreate(dto.OriginalUrl, UriKind.Absolute, out var uri))
        {
            throw new ArgumentException("Invalid URL format");
        }

        string shortCode;

        // Check if custom alias is provided
        if (!string.IsNullOrWhiteSpace(dto.CustomAlias))
        {
            if (!ShortCodeGenerator.IsValidCustomAlias(dto.CustomAlias))
            {
                throw new ArgumentException("Invalid custom alias format");
            }

            // Check if custom alias already exists
            if (await _context.ShortenedUrls.AnyAsync(u => u.CustomAlias == dto.CustomAlias))
            {
                throw new InvalidOperationException($"Custom alias '{dto.CustomAlias}' is already taken");
            }

            shortCode = dto.CustomAlias;
        }
        else
        {
            // Generate unique short code
            do
            {
                shortCode = ShortCodeGenerator.Generate(6);
            } while (await _context.ShortenedUrls.AnyAsync(u => u.ShortCode == shortCode));
        }

        var shortenedUrl = new ShortenedUrl
        {
            OriginalUrl = dto.OriginalUrl,
            ShortCode = shortCode,
            CustomAlias = dto.CustomAlias,
            Title = dto.Title,
            ExpiresAt = dto.ExpiresAt,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.ShortenedUrls.Add(shortenedUrl);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Short URL created with code: {ShortCode}", shortCode);

        return MapToDto(shortenedUrl, baseUrl);
    }

    public async Task<string?> GetOriginalUrlAsync(string shortCode)
    {
        _logger.LogInformation("Getting original URL for code: {ShortCode}", shortCode);

        var url = await _context.ShortenedUrls
            .FirstOrDefaultAsync(u => (u.ShortCode == shortCode || u.CustomAlias == shortCode)
                                     && u.IsActive);

        if (url == null)
        {
            _logger.LogWarning("Short code not found: {ShortCode}", shortCode);
            return null;
        }

        // Check if expired
        if (url.ExpiresAt.HasValue && url.ExpiresAt.Value < DateTime.UtcNow)
        {
            _logger.LogWarning("Short URL expired: {ShortCode}", shortCode);
            return null;
        }

        // Increment click count
        url.ClickCount++;
        url.LastAccessedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return url.OriginalUrl;
    }

    public async Task<UrlDto?> GetUrlByShortCodeAsync(string shortCode)
    {
        var url = await _context.ShortenedUrls
            .FirstOrDefaultAsync(u => u.ShortCode == shortCode || u.CustomAlias == shortCode);

        return url == null ? null : MapToDto(url, string.Empty);
    }

    public async Task<UrlDto?> GetUrlByIdAsync(int id, string userId)
    {
        var url = await _context.ShortenedUrls
            .FirstOrDefaultAsync(u => u.Id == id && u.UserId == userId);

        return url == null ? null : MapToDto(url, string.Empty);
    }

    public async Task<IEnumerable<UrlDto>> GetUserUrlsAsync(string userId, int page = 1, int pageSize = 10)
    {
        _logger.LogInformation("Getting URLs for user {UserId}, page {Page}", userId, page);

        var urls = await _context.ShortenedUrls
            .Where(u => u.UserId == userId)
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return urls.Select(u => MapToDto(u, string.Empty));
    }

    public async Task<UrlDto?> UpdateUrlAsync(int id, string userId, UpdateUrlDto dto)
    {
        _logger.LogInformation("Updating URL {UrlId} for user {UserId}", id, userId);

        var url = await _context.ShortenedUrls
            .FirstOrDefaultAsync(u => u.Id == id && u.UserId == userId);

        if (url == null)
        {
            _logger.LogWarning("URL not found: {UrlId}", id);
            return null;
        }

        // Update only provided fields
        if (dto.Title != null)
            url.Title = dto.Title;

        if (dto.IsActive.HasValue)
            url.IsActive = dto.IsActive.Value;

        if (dto.ExpiresAt.HasValue)
            url.ExpiresAt = dto.ExpiresAt.Value;

        await _context.SaveChangesAsync();

        _logger.LogInformation("URL updated: {UrlId}", id);

        return MapToDto(url, string.Empty);
    }

    public async Task<bool> DeleteUrlAsync(int id, string userId)
    {
        _logger.LogInformation("Deleting URL {UrlId} for user {UserId}", id, userId);

        var url = await _context.ShortenedUrls
            .FirstOrDefaultAsync(u => u.Id == id && u.UserId == userId);

        if (url == null)
        {
            _logger.LogWarning("URL not found for deletion: {UrlId}", id);
            return false;
        }

        _context.ShortenedUrls.Remove(url);
        await _context.SaveChangesAsync();

        _logger.LogInformation("URL deleted: {UrlId}", id);

        return true;
    }

    public async Task<UrlStatsDto> GetUserStatsAsync(string userId)
    {
        _logger.LogInformation("Getting statistics for user {UserId}", userId);

        var totalUrls = await _context.ShortenedUrls
            .CountAsync(u => u.UserId == userId);

        var activeUrls = await _context.ShortenedUrls
            .CountAsync(u => u.UserId == userId && u.IsActive);

        var totalClicks = await _context.ShortenedUrls
            .Where(u => u.UserId == userId)
            .SumAsync(u => u.ClickCount);

        var today = DateTime.UtcNow.Date;
        var urlsCreatedToday = await _context.ShortenedUrls
            .CountAsync(u => u.UserId == userId && u.CreatedAt >= today);

        return new UrlStatsDto
        {
            TotalUrls = totalUrls,
            ActiveUrls = activeUrls,
            TotalClicks = totalClicks,
            UrlsCreatedToday = urlsCreatedToday
        };
    }

    public async Task<int> GetUserUrlCountAsync(string userId)
    {
        return await _context.ShortenedUrls.CountAsync(u => u.UserId == userId);
    }

    private UrlDto MapToDto(ShortenedUrl url, string baseUrl)
    {
        var shortUrl = string.IsNullOrEmpty(baseUrl)
            ? url.ShortCode
            : $"{baseUrl}/{url.ShortCode}";

        return new UrlDto
        {
            Id = url.Id,
            OriginalUrl = url.OriginalUrl,
            ShortCode = url.ShortCode,
            ShortUrl = shortUrl,
            CustomAlias = url.CustomAlias,
            Title = url.Title,
            CreatedAt = url.CreatedAt,
            ExpiresAt = url.ExpiresAt,
            IsActive = url.IsActive,
            ClickCount = url.ClickCount,
            LastAccessedAt = url.LastAccessedAt
        };
    }
}
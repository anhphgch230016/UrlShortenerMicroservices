using UrlService.DTOs;

namespace UrlService.Services;

public interface IUrlService
{
    Task<UrlDto> CreateShortUrlAsync(CreateUrlDto dto, string userId, string baseUrl);
    Task<string?> GetOriginalUrlAsync(string shortCode);
    Task<UrlDto?> GetUrlByShortCodeAsync(string shortCode);
    Task<UrlDto?> GetUrlByIdAsync(int id, string userId);
    Task<IEnumerable<UrlDto>> GetUserUrlsAsync(string userId, int page = 1, int pageSize = 10);
    Task<UrlDto?> UpdateUrlAsync(int id, string userId, UpdateUrlDto dto);
    Task<bool> DeleteUrlAsync(int id, string userId);
    Task<UrlStatsDto> GetUserStatsAsync(string userId);
    Task<int> GetUserUrlCountAsync(string userId);
}

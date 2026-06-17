using Microsoft.EntityFrameworkCore;
using WeatherApp.Api.Data;
using WeatherApp.Api.Entities;

namespace WeatherApp.Api.Repositories;

public sealed class SearchHistoryRepository : ISearchHistoryRepository
{
    private readonly ApplicationDbContext _context;

    public SearchHistoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task AddAsync(SearchHistory entry, CancellationToken cancellationToken = default)
    {
        await _context.SearchHistories.AddAsync(entry, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<SearchHistory>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        return await _context.SearchHistories
            .OrderByDescending(s => s.SearchedAt)
            .Take(count)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}

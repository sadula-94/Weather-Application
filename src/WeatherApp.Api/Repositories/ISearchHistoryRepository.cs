using WeatherApp.Api.Entities;

namespace WeatherApp.Api.Repositories;

public interface ISearchHistoryRepository
{
    Task AddAsync(SearchHistory entry, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SearchHistory>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default);
}

using WeatherApp.Api.Entities;

namespace WeatherApp.Api.Repositories;

public interface ISearchHistoryRepository
{
    /// <summary>
    /// Persists a new search history entry to the data store.
    /// </summary>
    /// <param name="entry">The <see cref="SearchHistory"/> record to save.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous operation.</param>
    Task AddAsync(SearchHistory entry, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the most recent search history entries, ordered newest first.
    /// </summary>
    /// <param name="count">Maximum number of entries to return. Defaults to 10.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous operation.</param>
    /// <returns>
    /// A read-only list of <see cref="SearchHistory"/> records, limited to
    /// <paramref name="count"/> items and sorted by descending search time.
    /// </returns>
    Task<IReadOnlyList<SearchHistory>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default);
}

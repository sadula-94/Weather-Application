namespace WeatherApp.Api.Entities;

public sealed class SearchHistory
{
    public int Id { get; set; }
    public string City { get; set; } = string.Empty;
    public DateTime SearchedAt { get; set; }
    public bool IsSuccessful { get; set; }
}

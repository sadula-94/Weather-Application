import { useState } from 'react';
import { useForecast } from '../hooks/useForecast';
import CitySelector from '../components/CitySelector';
import ForecastChart from '../components/ForecastChart';

const DAY_OPTIONS = [3, 5, 7, 10];

export default function ForecastPage() {
  const [selectedDays, setSelectedDays] = useState(7);
  const { city, forecast, loading, error, fetchForecast } = useForecast('London', 7);

  const handleSearch = (newCity) => fetchForecast(newCity, selectedDays);

  const handleDaysChange = (e) => {
    const d = Number(e.target.value);
    setSelectedDays(d);
    if (city) fetchForecast(city, d);
  };

  return (
    <main className="container page-section">
      <hgroup>
        <h1>Weather Forecast</h1>
        <p>Temperature, humidity, and rain charts for any city.</p>
      </hgroup>

      <div className="forecast-controls">
        <CitySelector currentCity={city} onSearch={handleSearch} loading={loading} />
        <label className="days-select-label">
          Days
          <select
            value={selectedDays}
            onChange={handleDaysChange}
            disabled={loading}
            className="days-select"
          >
            {DAY_OPTIONS.map((d) => (
              <option key={d} value={d}>
                {d} days
              </option>
            ))}
          </select>
        </label>
      </div>

      {error && (
        <div role="alert">
          <p>
            <strong>Error:</strong> {error}
          </p>
        </div>
      )}

      {loading && !forecast && (
        <article aria-busy="true" style={{ minHeight: '200px' }}>
          <span>Fetching forecast data...</span>
        </article>
      )}

      {forecast && !loading && (
        <>
          <hgroup style={{ marginBottom: '1rem' }}>
            <h2>
              {forecast.city}, {forecast.country}
            </h2>
            <p>
              <small>{forecast.days.length}-day forecast</small>
            </p>
          </hgroup>

          <ForecastChart forecast={forecast} />

          <div className="forecast-table-wrapper">
            <table className="forecast-table">
              <thead>
                <tr>
                  <th>Date</th>
                  <th>Condition</th>
                  <th>Min</th>
                  <th>Avg</th>
                  <th>Max</th>
                  <th>Humidity</th>
                  <th>Rain %</th>
                </tr>
              </thead>
              <tbody>
                {forecast.days.map((day) => (
                  <tr key={day.date}>
                    <td>{new Date(day.date).toLocaleDateString(undefined, { weekday: 'short', month: 'short', day: 'numeric' })}</td>
                    <td className="condition-cell">
                      <img src={day.condition.iconUrl} alt={day.condition.text} width={32} height={32} />
                      <span>{day.condition.text}</span>
                    </td>
                    <td>{day.minTempC}°C</td>
                    <td>{day.avgTempC}°C</td>
                    <td>{day.maxTempC}°C</td>
                    <td>{day.avgHumidity}%</td>
                    <td>{day.chanceOfRain}%</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </main>
  );
}

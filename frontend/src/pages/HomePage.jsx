import { useWeather } from '../hooks/useWeather';
import CitySelector from '../components/CitySelector';
import WeatherCard from '../components/WeatherCard';

export default function HomePage() {
  const { city, weather, loading, error, fetchWeather } = useWeather();

  return (
    <main className="container page-section">
      <hgroup>
        <h1>Current Weather</h1>
        <p>Search any city to see live weather conditions.</p>
      </hgroup>

      <CitySelector currentCity={city} onSearch={fetchWeather} loading={loading} />

      {error && (
        <div role="alert">
          <p>
            <strong>Error:</strong> {error}
          </p>
        </div>
      )}

      {loading && !weather && (
        <article aria-busy="true" style={{ minHeight: '200px' }}>
          <span>Fetching weather data…</span>
        </article>
      )}

      {weather && !loading && <WeatherCard weather={weather} />}
    </main>
  );
}

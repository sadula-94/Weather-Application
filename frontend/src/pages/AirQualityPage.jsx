import { useAirQuality } from '../hooks/useAirQuality';
import CitySelector from '../components/CitySelector';
import AQICard from '../components/AQICard';

export default function AirQualityPage() {
  const { city, airQuality, loading, error, fetchAirQuality } = useAirQuality();

  return (
    <main className="container page-section">
      <hgroup>
        <h1>Air Quality</h1>
        <p>AQI, PM2.5, PM10, CO, NO&#x2082;, and O&#x2083; for any city.</p>
      </hgroup>

      <CitySelector currentCity={city} onSearch={fetchAirQuality} loading={loading} />

      {error && (
        <div role="alert">
          <p>
            <strong>Error:</strong> {error}
          </p>
        </div>
      )}

      {loading && !airQuality && (
        <article aria-busy="true" style={{ minHeight: '200px' }}>
          <span>Fetching air quality data...</span>
        </article>
      )}

      {airQuality && !loading && <AQICard airQuality={airQuality} />}
    </main>
  );
}

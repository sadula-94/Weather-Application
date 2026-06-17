export default function WeatherCard({ weather }) {
  if (!weather) return null;

  const { city, country, tempC, tempF, feelsLikeC, humidity, windKph, condition, lastUpdated } =
    weather;

  return (
    <article className="weather-card">
      <header>
        <hgroup>
          <h2>
            {city}, {country}
          </h2>
          <p>
            <small>Updated: {lastUpdated}</small>
          </p>
        </hgroup>
      </header>

      <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
        <img
          className="condition-icon"
          src={condition.iconUrl}
          alt={condition.text}
          width={64}
          height={64}
        />
        <div>
          <div className="temp-display">{tempC}°C</div>
          <div>{condition.text}</div>
        </div>
      </div>

      <div className="meta-grid">
        <div className="meta-item">
          <span className="meta-label">Feels like</span>
          <span className="meta-value">{feelsLikeC}°C</span>
        </div>
        <div className="meta-item">
          <span className="meta-label">Humidity</span>
          <span className="meta-value">{humidity}%</span>
        </div>
        <div className="meta-item">
          <span className="meta-label">Wind</span>
          <span className="meta-value">{windKph} km/h</span>
        </div>
        <div className="meta-item">
          <span className="meta-label">Temp (°F)</span>
          <span className="meta-value">{tempF}°F</span>
        </div>
      </div>
    </article>
  );
}

// Maps US EPA AQI index (1–6) to a colour token and label
const AQI_META = {
  1: { label: 'Good',                        color: '#22c55e' },
  2: { label: 'Moderate',                    color: '#eab308' },
  3: { label: 'Unhealthy for Sensitive',     color: '#f97316' },
  4: { label: 'Unhealthy',                   color: '#ef4444' },
  5: { label: 'Very Unhealthy',              color: '#a855f7' },
  6: { label: 'Hazardous',                   color: '#7f1d1d' },
};

function PollutantRow({ label, value, unit }) {
  return (
    <div className="pollutant-row">
      <span className="pollutant-label">{label}</span>
      <span className="pollutant-value">
        {typeof value === 'number' ? value.toFixed(2) : value}
        <span className="pollutant-unit"> {unit}</span>
      </span>
    </div>
  );
}

export default function AQICard({ airQuality }) {
  if (!airQuality) return null;

  const { city, country, usEpaIndex, category, pm25, pm10, co, no2, o3 } = airQuality;
  const meta = AQI_META[usEpaIndex] ?? { label: category, color: '#6b7280' };

  return (
    <article className="aqi-card">
      <header>
        <hgroup>
          <h2>
            {city}, {country}
          </h2>
          <p>
            <small>Air Quality Index — US EPA standard</small>
          </p>
        </hgroup>
      </header>

      {/* AQI badge */}
      <div className="aqi-badge-row">
        <div
          className="aqi-badge"
          style={{ '--aqi-color': meta.color }}
          aria-label={`AQI level ${usEpaIndex}: ${meta.label}`}
        >
          <span className="aqi-index">{usEpaIndex}</span>
          <span className="aqi-label">{meta.label}</span>
        </div>
        <p className="aqi-description">{getAqiDescription(usEpaIndex)}</p>
      </div>

      {/* Pollutant breakdown */}
      <section>
        <h3>Pollutant Breakdown</h3>
        <div className="pollutant-grid">
          <PollutantRow label="PM2.5"    value={pm25} unit="μg/m³" />
          <PollutantRow label="PM10"     value={pm10} unit="μg/m³" />
          <PollutantRow label="CO"       value={co}   unit="μg/m³" />
          <PollutantRow label="NO₂"      value={no2}  unit="μg/m³" />
          <PollutantRow label="O₃"       value={o3}   unit="μg/m³" />
        </div>
      </section>
    </article>
  );
}

function getAqiDescription(index) {
  switch (index) {
    case 1: return 'Air quality is satisfactory and poses little or no risk.';
    case 2: return 'Air quality is acceptable. Sensitive individuals may experience minor symptoms.';
    case 3: return 'Members of sensitive groups may experience health effects. The general public is less likely to be affected.';
    case 4: return 'Everyone may begin to experience health effects. Sensitive groups may experience more serious effects.';
    case 5: return 'Health alert: everyone may experience serious health effects.';
    case 6: return 'Health warning of emergency conditions. The entire population is likely to be affected.';
    default: return 'Air quality data is available for this location.';
  }
}

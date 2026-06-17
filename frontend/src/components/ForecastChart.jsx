import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  BarElement,
  Title,
  Tooltip,
  Legend,
  Filler,
} from 'chart.js';
import { Line, Bar } from 'react-chartjs-2';

ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  BarElement,
  Title,
  Tooltip,
  Legend,
  Filler
);

const CHART_OPTIONS_BASE = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: { position: 'top' },
  },
  scales: {
    x: { grid: { display: false } },
    y: { beginAtZero: false },
  },
};

function formatDate(dateStr) {
  return new Date(dateStr).toLocaleDateString(undefined, {
    weekday: 'short',
    month: 'short',
    day: 'numeric',
  });
}

export default function ForecastChart({ forecast }) {
  if (!forecast?.days?.length) return null;

  const labels = forecast.days.map((d) => formatDate(d.date));

  // ── Temperature chart data ──────────────────────────────────────────────────
  const tempData = {
    labels,
    datasets: [
      {
        label: 'Max °C',
        data: forecast.days.map((d) => d.maxTempC),
        borderColor: '#ef4444',
        backgroundColor: 'rgba(239,68,68,0.12)',
        fill: false,
        tension: 0.35,
        pointRadius: 5,
        pointHoverRadius: 7,
      },
      {
        label: 'Avg °C',
        data: forecast.days.map((d) => d.avgTempC),
        borderColor: '#f97316',
        backgroundColor: 'rgba(249,115,22,0.08)',
        fill: false,
        tension: 0.35,
        pointRadius: 5,
        pointHoverRadius: 7,
        borderDash: [4, 3],
      },
      {
        label: 'Min °C',
        data: forecast.days.map((d) => d.minTempC),
        borderColor: '#3b82f6',
        backgroundColor: 'rgba(59,130,246,0.12)',
        fill: false,
        tension: 0.35,
        pointRadius: 5,
        pointHoverRadius: 7,
      },
    ],
  };

  // ── Humidity chart data ─────────────────────────────────────────────────────
  const humidityData = {
    labels,
    datasets: [
      {
        label: 'Avg Humidity (%)',
        data: forecast.days.map((d) => d.avgHumidity),
        borderColor: '#06b6d4',
        backgroundColor: 'rgba(6,182,212,0.15)',
        fill: true,
        tension: 0.35,
        pointRadius: 5,
        pointHoverRadius: 7,
      },
    ],
  };

  // ── Chance of rain chart data ───────────────────────────────────────────────
  const rainData = {
    labels,
    datasets: [
      {
        label: 'Chance of Rain (%)',
        data: forecast.days.map((d) => d.chanceOfRain),
        backgroundColor: forecast.days.map((d) =>
          d.chanceOfRain >= 70
            ? 'rgba(59,130,246,0.75)'
            : d.chanceOfRain >= 40
            ? 'rgba(99,179,237,0.65)'
            : 'rgba(186,230,253,0.65)'
        ),
        borderColor: 'rgba(59,130,246,0.9)',
        borderWidth: 1,
        borderRadius: 4,
      },
    ],
  };

  const humidityOptions = {
    ...CHART_OPTIONS_BASE,
    plugins: { ...CHART_OPTIONS_BASE.plugins, title: { display: false } },
    scales: {
      ...CHART_OPTIONS_BASE.scales,
      y: { min: 0, max: 100, ticks: { callback: (v) => `${v}%` } },
    },
  };

  const rainOptions = {
    ...CHART_OPTIONS_BASE,
    plugins: { ...CHART_OPTIONS_BASE.plugins, title: { display: false } },
    scales: {
      ...CHART_OPTIONS_BASE.scales,
      y: { min: 0, max: 100, ticks: { callback: (v) => `${v}%` } },
    },
  };

  const tempOptions = {
    ...CHART_OPTIONS_BASE,
    plugins: { ...CHART_OPTIONS_BASE.plugins, title: { display: false } },
    scales: {
      ...CHART_OPTIONS_BASE.scales,
      y: { ticks: { callback: (v) => `${v}°C` } },
    },
  };

  return (
    <div className="forecast-charts">
      <div className="chart-card">
        <h3>Temperature Trend</h3>
        <div className="chart-wrapper">
          <Line data={tempData} options={tempOptions} />
        </div>
      </div>

      <div className="chart-card">
        <h3>Humidity Trend</h3>
        <div className="chart-wrapper">
          <Line data={humidityData} options={humidityOptions} />
        </div>
      </div>

      <div className="chart-card">
        <h3>Chance of Rain</h3>
        <div className="chart-wrapper">
          <Bar data={rainData} options={rainOptions} />
        </div>
      </div>
    </div>
  );
}

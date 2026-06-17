import { Routes, Route, Navigate } from 'react-router-dom';
import HomePage from '../pages/HomePage';
import ForecastPage from '../pages/ForecastPage';
import AirQualityPage from '../pages/AirQualityPage';

export default function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/home" replace />} />
      <Route path="/home" element={<HomePage />} />
      <Route path="/forecast" element={<ForecastPage />} />
      <Route path="/air-quality" element={<AirQualityPage />} />
      <Route path="*" element={<Navigate to="/home" replace />} />
    </Routes>
  );
}

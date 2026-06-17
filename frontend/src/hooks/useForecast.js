import { useState, useEffect, useCallback } from 'react';
import { getForecast } from '../services/weatherApi';

const DEFAULT_CITY = 'London';
const DEFAULT_DAYS = 7;

export function useForecast(initialCity = DEFAULT_CITY, initialDays = DEFAULT_DAYS) {
  const [city, setCity] = useState(initialCity);
  const [days, setDays] = useState(initialDays);
  const [forecast, setForecast] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchForecast = useCallback(async (targetCity, targetDays = DEFAULT_DAYS) => {
    if (!targetCity?.trim()) return;
    setLoading(true);
    setError(null);
    try {
      const data = await getForecast(targetCity.trim(), targetDays);
      setForecast(data);
      setCity(targetCity.trim());
      setDays(targetDays);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, []);

  // Fetch on mount
  useEffect(() => {
    fetchForecast(city, days);
  }, []); // eslint-disable-line react-hooks/exhaustive-deps

  return { city, days, forecast, loading, error, fetchForecast };
}

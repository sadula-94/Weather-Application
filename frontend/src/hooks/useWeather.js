import { useState, useEffect, useCallback } from 'react';
import { getCurrentWeather } from '../services/weatherApi';

const DEFAULT_CITY = 'London';

export function useWeather(initialCity = DEFAULT_CITY) {
  const [city, setCity] = useState(initialCity);
  const [weather, setWeather] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchWeather = useCallback(async (targetCity) => {
    if (!targetCity?.trim()) return;
    setLoading(true);
    setError(null);
    try {
      const data = await getCurrentWeather(targetCity.trim());
      setWeather(data);
      setCity(targetCity.trim());
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, []);

  // Fetch on mount
  useEffect(() => {
    fetchWeather(city);
  }, []); // eslint-disable-line react-hooks/exhaustive-deps

  return { city, weather, loading, error, fetchWeather };
}

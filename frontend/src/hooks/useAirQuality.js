import { useState, useEffect, useCallback } from 'react';
import { getAirQuality } from '../services/weatherApi';

const DEFAULT_CITY = 'London';

export function useAirQuality(initialCity = DEFAULT_CITY) {
  const [city, setCity] = useState(initialCity);
  const [airQuality, setAirQuality] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchAirQuality = useCallback(async (targetCity) => {
    if (!targetCity?.trim()) return;
    setLoading(true);
    setError(null);
    try {
      const data = await getAirQuality(targetCity.trim());
      setAirQuality(data);
      setCity(targetCity.trim());
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }, []);

  // Fetch on mount
  useEffect(() => {
    fetchAirQuality(city);
  }, []); // eslint-disable-line react-hooks/exhaustive-deps

  return { city, airQuality, loading, error, fetchAirQuality };
}
